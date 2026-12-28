# 3. Background Jobs

## The daily lucky-colour notification

Every day at **06:00 Asia/Bangkok**, each member who chose LINE delivery receives their lucky and
unlucky colours for the day, in their own language.

Members who chose in-app delivery get a **local notification** that the Tauri app schedules on the
device at 06:00. It needs no server push.

## Why Quartz.NET

See [ADR 0009](adr/0009-quartz-for-scheduled-jobs.md). In short, it offers cron with time zones,
misfire handling, a persistent job store and clustering, all free under the Apache 2.0 licence.

## Design

### One trigger, not one per user

Every member is notified at the same time, so **one job runs once a day**. It never creates a
trigger per user, which would mean thousands of triggers to manage.

### Send to groups, not to individuals

The message depends only on **birth weekday (7) × language (2)**, so there are at most
**14 different messages a day**.

1. Load the members who are due today
2. Group them by birth weekday and language
3. Calculate each group's colours once, in the Domain layer
4. Send each group with **LINE multicast**, at most 500 recipients per request
5. Bulk-insert the `NotificationLog` rows

This makes far fewer API calls. LINE still counts its message quota per recipient.

### Idempotency

The `notification_log` table has a unique key on `(user_id, date, type)`.
If the job is retried, misfires or runs on two workers at once, nobody gets a second message.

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
| Who is due | Dapper query (Infrastructure, behind an Application port) |
| Which colour | `LuckyColor` algorithm (Domain) |
| How to deliver | `INotificationSender` → LINE (Infrastructure) |
| Orchestration | `SendDailyLuckyColorHandler` (Application) |

## Packages

- `Quartz.Extensions.Hosting`
- `Quartz.Serialization.SystemTextJson`
- `Npgsql`

Quartz's own tables are created from the official PostgreSQL script and added as an EF Core migration.

## Testing

- **Unit:** handler with a fake `INotificationSender` and a `FakeTimeProvider`. Checks the grouping,
  the 500-recipient batching and that already-logged users are skipped.
- **Integration:** Testcontainers PostgreSQL, run the job twice, and assert that each user has exactly one log row.

## Hosting note

The worker must run on a machine that is **always on**. Free tiers that sleep when idle (such as
Render's free plan) would stop the scheduler. See [Cost & hosting](05-cost-and-hosting.md).
