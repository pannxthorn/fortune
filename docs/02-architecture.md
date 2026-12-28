# 2. Architecture

## System overview

```mermaid
flowchart LR
    subgraph Device["User device (Windows · macOS · Android)"]
        UI["Angular UI"]
        Shell["Tauri 2 shell (Rust)<br/>local notifications · secure token storage"]
        UI <--> Shell
    end

    subgraph Server["Oracle Cloud Always Free VM · Docker Compose"]
        Proxy["Caddy<br/>HTTPS reverse proxy"]
        Api["Fortune.Api<br/>.NET 10"]
        Worker["Fortune.Worker<br/>Quartz.NET"]
        Db[("PostgreSQL")]
        Proxy --> Api
        Api --> Db
        Worker --> Db
    end

    UI -- "HTTPS / JSON" --> Proxy
    Api <-- "Checkout + webhooks" --> Stripe["Stripe<br/>(test mode)"]
    Worker -- "Messaging API" --> Line["LINE Official Account"]
    Line -. "daily message" .-> Device
    Line -- "webhook (link code)" --> Proxy
```

## Tech stack

| Layer | Choice | Decision |
|---|---|---|
| Runtime | .NET 10 (LTS) | [ADR 0001](adr/0001-use-dotnet-10.md) |
| API style | ASP.NET Core Minimal APIs, grouped by module | — |
| Architecture | Modular monolith + Clean Architecture | [ADR 0002](adr/0002-modular-monolith.md) |
| Mediator / CQRS | Mediator (source-generated, MIT) | [ADR 0006](adr/0006-mediator-instead-of-mediatr.md) |
| Writes | EF Core 10 | [ADR 0005](adr/0005-dbcontext-instead-of-generic-repository.md) |
| Reads | Dapper | [ADR 0005](adr/0005-dbcontext-instead-of-generic-repository.md) |
| Mapping | Mapperly (source-generated) | [ADR 0007](adr/0007-mapperly-instead-of-automapper.md) |
| Database | PostgreSQL | [ADR 0004](adr/0004-postgresql.md) |
| Identifiers | UUID v7 | [ADR 0008](adr/0008-uuid-v7-instead-of-hashids.md) |
| Auth | ASP.NET Core Identity + JWT access/refresh tokens | [ADR 0010](adr/0010-aspnet-identity.md) |
| Validation | Built-in .NET 10 validation (FluentValidation for complex rules if needed) | — |
| Scheduled jobs | Quartz.NET | [ADR 0009](adr/0009-quartz-for-scheduled-jobs.md) |
| Payments | Stripe, test mode | [ADR 0011](adr/0011-stripe-test-mode-subscriptions.md) |
| Messaging | LINE Messaging API (account linking by one-time code, no LINE sign-in) | [ADR 0010](adr/0010-aspnet-identity.md) |
| Logging / tracing | Serilog + OpenTelemetry | — |
| API docs | Microsoft.AspNetCore.OpenApi + Scalar | — |
| Frontend | Angular (standalone components, signals), Transloco for th/en | [ADR 0003](adr/0003-tauri-for-desktop-and-mobile.md) |
| UI components | Angular Material (MIT), one dark theme, bundled fonts | [ADR 0014](adr/0014-app-theme-and-bundled-assets.md) |
| App shell | Tauri 2 (desktop + mobile) | [ADR 0003](adr/0003-tauri-for-desktop-and-mobile.md) |
| Tests | xUnit, Shouldly, Testcontainers | — |
| CI/CD | GitHub Actions | — |

## Backend structure

Modular monolith: clearly separated modules, deployed as one API and one worker.
The Clean Architecture dependency rule applies inside the solution.

```
backend/
├─ src/
│  ├─ Fortune.Domain/            Entities, value objects, divination algorithms (pure, no I/O)
│  │  ├─ Divination/             Tarot, Omikuji, LuckyColor, Mahathaksa, Saju
│  │  ├─ Membership/             User profile, BirthData
│  │  └─ Billing/                Subscription, Plan
│  ├─ Fortune.Application/       Use cases (commands, queries, handlers), ports (interfaces)
│  │  ├─ Divination/
│  │  ├─ Membership/
│  │  ├─ Billing/
│  │  └─ Notifications/
│  ├─ Fortune.Infrastructure/    EF Core, Dapper, Stripe, LINE, Quartz jobs, TimeProvider
│  ├─ Fortune.Api/               Minimal API endpoints, Identity, OpenAPI, ProblemDetails
│  └─ Fortune.Worker/            Generic host that runs Quartz.NET
└─ tests/
   ├─ Fortune.Domain.Tests/          Unit tests for the divination algorithms
   ├─ Fortune.Application.Tests/     Handler tests
   ├─ Fortune.ArchitectureTests/     Module boundary rules
   └─ Fortune.Api.IntegrationTests/  WebApplicationFactory + Testcontainers (PostgreSQL)
```

**Dependency rule:** `Domain ← Application ← Infrastructure ← Api / Worker`.
Domain references nothing. Application defines interfaces (`IAppDbContext`, `INotificationSender`,
`IPaymentGateway`), and Infrastructure implements them.

### Modules

| Module | Responsibility |
|---|---|
| **Divination** | Runs readings. Draw systems are public. Birth-data systems need an active subscription. |
| **Membership** | Profile, birth data, language, notification preferences, LINE account link |
| **Billing** | Plans, Stripe Checkout sessions, webhook handling, subscription state |
| **Notifications** | Daily lucky-colour job, LINE delivery, notification log |

Modules talk to each other only through Application-level contracts, never through each other's tables.
If a module ever needs to become its own service, it can be split along these boundaries.

How the boundaries are kept with one `IAppDbContext` ([ADR 0002](adr/0002-modular-monolith.md),
[ADR 0005](adr/0005-dbcontext-instead-of-generic-repository.md)):

- There is **one** `IAppDbContext`, but each module's tables live in **their own PostgreSQL schema**
  (`divination`, `membership`, `billing`, `notifications`).
- A type belongs to a module when one of its namespace segments is the module name, for example
  `Fortune.Domain.Billing.Subscription`. An entity is put into its module's schema by convention,
  so schema names are not typed in entity configurations.
- An **architecture test** fails the build if code in one module uses another module's entities or schema.
  It reads the compiled code, so it also finds another module's schema named in Dapper SQL strings.
- When a module needs another module's data, it calls a **contract** (an Application-level interface)
  that the owning module implements. Contracts live in a `Contracts` namespace inside the owning module,
  for example `Fortune.Application.Membership.Contracts`, and are the only types of another module that
  code may use. For example, the daily job asks Membership for due members and
  Billing for active subscriptions; it never queries their tables itself.

## CQRS

| | Commands (writes) | Queries (reads) |
|---|---|---|
| Tool | EF Core through `IAppDbContext` | Dapper through `IReadDbConnection` |
| Why | Change tracking, transactions, domain rules | Fast SQL with projections straight into DTOs |
| Example | `StartSubscriptionCommand` | `GetReadingHistoryQuery` |

Pipeline behaviours: validation, logging, and a transaction wrapper for commands.

## Data

- **PostgreSQL**. C# names stay PascalCase. Database names become `snake_case` through a naming convention, so names are never typed by hand.
- **Primary keys:** UUID v7 (`Guid.CreateVersion7()`). They sort by time, so indexes stay efficient.
- **Soft delete:** `IsDeleted` combined with an EF Core **global query filter**, so every query filters automatically.
- **Audit fields** (`CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`): filled in by a `SaveChanges` **interceptor**.
- **Local development:** `compose.dev.yaml` at the repository root runs PostgreSQL in Docker with a
  development-only password, bound to `127.0.0.1`. Integration tests start their own PostgreSQL container
  with Testcontainers. Setup steps are in [backend/README.md](../backend/README.md).
- **Content:** reading texts sit in tables with `text_th` and `text_en` columns, seeded from versioned JSON files.
- **Time:** all timestamps are stored in UTC. "Today" for divination is calculated in `Asia/Bangkok` through `TimeProvider`.
- **Birth data:** birth date, birth time when known, and the **time zone of the birth place** (needed by Saju).
  The day boundary depends on the system: 06:00 for the Thai systems, 00:00 for Saju
  (see [Product concept](01-product-concept.md#system-rules-mvp)).

## Authentication

- ASP.NET Core Identity for users, password hashing and lockout
- Short-lived **JWT access token** plus a rotating **refresh token**
- Tokens are kept in the OS secure storage on the Rust side of Tauri, never in `localStorage`
- Authorisation policies: `Member` requires an active subscription. Data access always checks
  that the record belongs to the caller.
- A signed-up user without an active subscription has the same access as a free user, but can still
  read their own profile and past reading history.
- No email confirmation or password reset in the MVP, because the free stack has no email service.

### LINE account linking

There is no LINE sign-in in the MVP. LINE is linked only so that the worker knows where to send.

1. The member asks for a link code in the app. The API creates a short-lived, single-use code.
2. The member adds the Fortune LINE Official Account and types the code in the chat.
3. LINE calls the API webhook. The API verifies the signature, matches the code, and stores the
   member's LINE user ID.

## Subscriptions

```mermaid
stateDiagram-v2
    [*] --> Pending: Checkout started
    Pending --> Active: checkout.session.completed
    Active --> Active: invoice.paid (renewal)
    Pending --> Expired: checkout.session.expired
    Active --> PastDue: invoice.payment_failed
    PastDue --> Active: invoice.paid
    Active --> Canceled: user cancels (active until period end)
    Canceled --> Expired: period ends
    PastDue --> Expired: 7-day grace period ends
    Expired --> [*]
```

- Plans: **THB 59 a month** or **THB 590 a year** (test mode).
- The app opens **Stripe Checkout** in the system browser and returns through a deep link.
- A checkout that is never completed moves from `Pending` to `Expired`.
- A failed renewal keeps member access for a **7-day grace period** (`PastDue`), then expires.
- The **webhook** is the only source of truth for subscription state. Webhook signatures are
  verified, and events are processed **idempotently** (each Stripe event ID is stored).

## API conventions

- Minimal API endpoint groups per module: `/api/divination`, `/api/membership`, `/api/billing`
- Errors use **ProblemDetails** (RFC 9457). Handlers return a `Result`, which the endpoint maps to an HTTP status.
- `Accept-Language` (`th` / `en`) selects the reading language
- Built-in **rate limiting** (stricter on auth endpoints), plus **health checks** at `/health`.
  Free draws have no daily limit; rate limiting is the only protection.
- OpenAPI document with a **Scalar** UI in development

## Frontend

```
frontend/fortune-app/
├─ src/app/
│  ├─ core/          auth, http interceptors, i18n setup
│  ├─ shared/        presentational components, pipes
│  └─ features/
│     ├─ tarot/
│     ├─ omikuji/
│     ├─ lucky-color/
│     ├─ mahathaksa/
│     ├─ saju/
│     ├─ membership/
│     └─ billing/
├─ src/styles/       the theme (colours, fonts, type roles), font faces, breakpoints
├─ src/assets/
│  ├─ i18n/          th.json, en.json
│  ├─ fonts/         bundled .woff2 files with each font's OFL licence
│  └─ illustrations/ SVG drawings made for this project
└─ src-tauri/        Rust (Tauri 2 shell): window, capabilities, and later the notification,
                     secure storage and deep link plugins
```

- Standalone components, **signals** and `OnPush` change detection, TypeScript `strict`
- Container components fetch data. Presentational components only render.
- **Transloco** switches language at runtime without a rebuild
- **Angular Material** for UI components
- **Theme:** colours, fonts and shapes are defined only in `src/styles/_theme.scss`. Components use the
  `--mat-sys-*` and `--app-*` variables and never a colour code, which `npm run check:colors` checks
  in CI. One dark look, no light/dark switch. Tokens and mockups: [docs/design/](design/README.md),
  reasons: [ADR 0014](adr/0014-app-theme-and-bundled-assets.md).
- **Fonts** (Prompt, IBM Plex Sans Thai Looped) are bundled, so no request goes to a font CDN.
  Headings use line height 1.5 and body text 1.8, so Thai vowels and tone marks are not clipped.
- **Menu:** shows only pages that exist. Each new page adds its own menu item in its own PR.
- **Illustrations** are SVG files drawn for this project, one per picture, so colour codes stay out of
  the page templates and stylesheets.
- Static assets (tarot card art, omikuji slips) are bundled with the app, so no blob storage is needed.
  Tarot art comes from scans of the public-domain 1909 deck, with the source credited
  (see [ADR 0012](adr/0012-readings-from-traditional-texts.md)).
- **Local notifications:** on mobile, the app loads the next 7 days of messages and schedules them on
  the device. The desktop notification plugin cannot schedule, so on desktop the day's message is
  shown while the app is open.
- **Desktop shell:** Tauri 2 loads the built Angular files (`dist/fortune-app/browser`) in the
  operating system's webview (WebView2 on Windows). `npm run tauri dev` uses the Angular dev server
  instead. Each plugin, and the permission it needs in `src-tauri/capabilities/`, is added by the PR
  that first uses it.
- **Content security policy:** set in `src-tauri/tauri.conf.json`. Scripts, styles, images and fonts
  may come only from the app itself. `style-src` also allows inline styles, because Angular adds
  component styles at runtime, so Tauri is told not to add hashes to that directive (a hash would
  switch inline styles off). `connect-src` gets the API's address in the PR that first calls the API.

## Testing strategy

| Level | Scope | Tools |
|---|---|---|
| Unit | Divination algorithms, domain rules. They have no I/O, so they run fast. Saju pillars are compared with a reliable manseryeok (만세력) calendar. | xUnit, Shouldly, `FakeTimeProvider` |
| Architecture | No module uses another module's entities or schema | xUnit, Mono.Cecil |
| Application | Handlers with fake ports | xUnit |
| Integration | API + real PostgreSQL + Quartz job | WebApplicationFactory, Testcontainers |
| Frontend | Components and services | Angular testing tools |

## CI/CD

GitHub Actions on every push and pull request:

1. `dotnet format --verify-no-changes`, then build with warnings treated as errors.
   A line-count script checks the file size limits ([Coding standards §14](04-coding-standards.md#14-file-and-function-size)).
2. Unit and integration tests (Testcontainers runs on the GitHub runner)
3. `ng lint`, `ng test`, then on a Windows runner `cargo fmt --check`, `cargo clippy` and a release
   build of the desktop app, uploaded as a workflow artifact for 7 days
4. On tag: build the Docker images, and build Tauri installers for Windows, macOS and Android into
   GitHub Releases. The macOS installer is built on GitHub Actions and has not been tested on a real machine.

## Deployment

One Oracle Cloud Always Free VM runs Docker Compose with these services:
`caddy` (HTTPS, with a free DuckDNS subdomain), `api`, `worker`, `postgres`.
The worker must run on a machine that is always on, so free tiers that sleep when idle are not
suitable (see [Cost & hosting](05-cost-and-hosting.md)).
