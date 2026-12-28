# ADR 0009 — Quartz.NET for scheduled jobs

**Status:** Accepted · 2026-12 (revised 2026-12-28)

## Context
Members get a lucky-colour notification every day at 06:00 Asia/Bangkok. The job must survive
restarts, must not send twice, and must be able to run on more than one worker.

## Decision
Use **Quartz.NET** in a separate `Fortune.Worker` host, with a PostgreSQL job store and clustering.
Quartz alone does not stop a message being sent twice: the job reserves a notification log row
before sending, and resends with the same LINE retry key.
Design details: [Background jobs](../03-background-jobs.md).

## Consequences

**Positive**

- Cron schedules with time zones, misfire handling (`FireAndProceed`), persistence and clustering
- Apache 2.0 licence, free
- The worker is separate from the API, so a slow job cannot affect API response times

**Negative**

- No built-in dashboard
- The worker needs an always-on host, so free tiers that sleep are ruled out

## Alternatives considered
- **Hangfire:** easier fire-and-forget jobs and a built-in dashboard, but weaker for exact
  calendar scheduling, and advanced features are in the paid Pro edition
- **`BackgroundService` + `PeriodicTimer`:** no persistence, misfire handling or clustering
