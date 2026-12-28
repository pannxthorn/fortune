# 3. Background Jobs

## The daily lucky-colour notification

Every day at **06:00 Asia/Bangkok**, each member who chose LINE delivery and has linked their LINE
account receives today's lucky colour and the colour they should avoid, in their own language.
The colour rules are in [Product concept](01-product-concept.md#lucky-colour-of-the-day).

LINE accounts are linked with a one-time code that the member types into the LINE chat
(see [Architecture](02-architecture.md#line-account-linking)). Members without a link get no LINE message.

Members who chose in-app delivery get a **local notification**. It needs no server push:

- **Mobile:** the app loads the next 7 days of messages from the API and schedules them on the device
  at 06:00 each day.
- **Desktop:** the Tauri notification plugin shows a notification straight away and cannot schedule
  one, so the day's message is shown while the app is open.

## Why Quartz.NET

See [ADR 0009](adr/0009-quartz-for-scheduled-jobs.md). In short, it offers cron with time zones,
misfire handling, a persistent job store and clustering, all free under the Apache 2.0 licence.

## Design

### One trigger, not one per user

Every member is notified at the same time, so **one job runs once a day**. It never creates a
trigger per user, which would mean thousands of triggers to manage.

### Send to groups, not to individuals

The lucky colour is the same for everyone on a given day, and the colour to avoid depends on the
birth weekday. So the message depends only on **birth weekday (8) × language (2)**, and there are at
most **16 different messages a day**. The eight birth-weekday types are Sunday to Saturday plus
Wednesday night (Rahu, 18:00 to before 06:00 the next day); a birth before 06:00 counts as the previous day.

1. Load the members who are due today, through the Membership and Billing contracts
2. Group them by birth weekday and language
3. Calculate each group's colours once, in the Domain layer
4. Split each group into batches of at most 500 recipients, and give each batch a new retry key
5. **Reserve** in **one transaction**: insert a `NotificationLog` row (status `Pending`) for each member,
   carrying its batch's retry key. A row that already exists is skipped. A batch is the set of rows that
   share a retry key, so it holds only the members whose row this transaction created, and no `Pending`
   row ever exists without a key.
6. Send each batch with **LINE multicast**, passing the retry key in the `X-Line-Retry-Key` header
7. Mark the rows `Sent`, or `Failed` if LINE rejected the request

This makes far fewer API calls. LINE still counts its message quota per recipient.

### Idempotency

The `notification_log` table has a unique key on `(user_id, date, type, channel)`.

- **Reserve before sending.** The row is written before the LINE call, so a second run or a second
  worker cannot reserve the same member again and sends nothing to them.
- **Resend with the same retry key.** If the worker stops after reserving but before marking rows
  `Sent`, the next run finds the `Pending` rows, groups them by their stored retry key, and sends each
  batch again with the **same** recipients, message and retry key. If LINE already accepted the first request, it answers `409 Conflict` and sends
  nothing, so the job marks the rows `Sent`.
- A LINE retry key is valid for 24 hours, so a resend must happen the same day
  ([LINE: Retry failed API requests](https://developers.line.biz/en/docs/messaging-api/retrying-api-request/)).

### Misfire handling

If the worker is down at 06:00 and comes back at 06:20, `FireAndProceed` runs the job once,
straight away. Together with the idempotency key, this is safe. `DoNothing` would skip the whole day.

### Time zone

"Today" is always calculated in `Asia/Bangkok` through `TimeProvider`. A server running in UTC would
otherwise think it is still yesterday until 07:00 Thai time.

## Configuration

```csharp
// Fortune.Worker/Program.cs
builder.Services.AddQuartz(q =>
{
    var jobKey = new JobKey("daily-lucky-color");

    q.AddJob<DailyLuckyColorJob>(o => o.WithIdentity(jobKey));
    q.AddTrigger(t => t
        .ForJob(jobKey)
        .WithIdentity("daily-lucky-color-trigger")
        .WithCronSchedule("0 0 6 * * ?", x => x            // sec min hour day month weekday
            .InTimeZone(TimeZoneInfo.FindSystemTimeZoneById("Asia/Bangkok"))
            .WithMisfireHandlingInstructionFireAndProceed()));

    q.UsePersistentStore(s =>
    {
        s.UsePostgres(builder.Configuration.GetConnectionString("Default")!);
        s.UseSystemTextJsonSerializer();
        s.UseClustering();
    });
});

builder.Services.AddQuartzHostedService(o => o.WaitForJobsToComplete = true);
```

> Quartz cron expressions have a **seconds** field first, unlike Linux cron.

## Job

The job stays thin. It only starts the use case.

```csharp
// Fortune.Infrastructure/Jobs/DailyLuckyColorJob.cs
[DisallowConcurrentExecution]
public sealed class DailyLuckyColorJob(IMediator mediator) : IJob
{
    public Task Execute(IJobExecutionContext context) =>
        mediator.Send(new SendDailyLuckyColorCommand(), context.CancellationToken);
}
```

| Responsibility | Layer |
|---|---|
| When to run | Quartz trigger (Worker) |
| Who is due | Membership and Billing contracts (Application), implemented with Dapper on each module's own schema |
| Which colour | `LuckyColor` algorithm (Domain) |
| How to deliver | `INotificationSender` → LINE (Infrastructure) |
| Orchestration | `SendDailyLuckyColorHandler` (Application) |

## Packages

- `Quartz.Extensions.Hosting`
- `Quartz.Serialization.SystemTextJson`
- `Npgsql`

Quartz's own tables are created from the official PostgreSQL script and added as an EF Core migration.

## Testing

- **Unit:** handler with a fake `INotificationSender` and a `FakeTimeProvider`. Checks the grouping
  into at most 16 messages, the 500-recipient batching and that already-reserved users are skipped.
- **Integration:** Testcontainers PostgreSQL, run the job twice, and assert that each user has exactly one log row.
- **Integration:** stop after reserving, run again, and assert that the batch is resent with the same retry key.

## Hosting note

The worker must run on a machine that is **always on**. Free tiers that sleep when idle (such as
Render's free plan) would stop the scheduler. See [Cost & hosting](05-cost-and-hosting.md).
