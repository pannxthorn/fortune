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
| Validation | Built-in .NET DataAnnotations attributes and `IValidatableObject`, checked by a Mediator pipeline behaviour (FluentValidation for complex rules if needed) | — |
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
│  │  ├─ Common/                 Result, Error, Language (shared by every module)
│  │  ├─ Divination/             Tarot, Omikuji, LuckyColor, Mahathaksa, Saju
│  │  ├─ Membership/             User profile, BirthData
│  │  └─ Billing/                Subscription, Plan
│  ├─ Fortune.Application/       Use cases (commands, queries, handlers), ports (interfaces)
│  │  ├─ Common/Behaviors/       Mediator pipeline behaviours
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

Every command and query returns `Result` or `Result<T>`; an architecture test fails the build otherwise,
because the behaviours below skip any other response type without an error. The Mediator pipeline runs these behaviours
in order before the handler:

1. **Logging:** logs the message name, how long it took, and the error code when it failed.
   The message content is never logged, because it can hold personal data such as a birth date.
2. **Validation:** checks the DataAnnotations attributes and `IValidatableObject` rules of the message.
   An invalid message never reaches its handler; it returns a validation error instead.
   Validation runs in the pipeline rather than at the endpoint, so commands sent by the worker are checked too.

A transaction wrapper for commands is added with the first command that writes several rows
(audit fields and soft delete arrive in the same pull request).

## Data

- **PostgreSQL**. C# names stay PascalCase. Database names become `snake_case` through a naming convention, so names are never typed by hand.
- **Primary keys:** UUID v7 (`Guid.CreateVersion7()`). They sort by time, so indexes stay efficient.
- **Soft delete:** `IsDeleted` combined with an EF Core **global query filter**, so every query filters automatically.
- **Audit fields** (`CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`): filled in by a `SaveChanges` **interceptor**.
- **Local development:** `compose.dev.yaml` at the repository root runs PostgreSQL in Docker with a
  development-only password, bound to `127.0.0.1`. Integration tests start their own PostgreSQL container
  with Testcontainers. Setup steps are in [backend/README.md](../backend/README.md).
- **Content:** reading texts sit in tables with `text_th` and `text_en` columns, seeded from versioned JSON files.
  - Each text row names its `source`. Tarot texts are in `divination.tarot_card_meanings`, one row per
    card code (`TarotCard.Code`, such as `the_fool`) and orientation, with a unique index on the two.
  - The JSON files live next to the code that reads them, such as
    `Fortune.Infrastructure/Divination/Tarot/Content/major-arcana.json`, and are embedded in the
    assembly, so the API and worker need no file path. Each tarot card also keeps Waite's original
    words under `waite`, for reviewers only; that field is not stored.
  - EF Core seeding (`UseSeeding` and `UseAsyncSeeding`) runs the seeders after
    `dotnet ef database update` and `Database.Migrate()`. A seeder makes the table match the files:
    it adds missing rows, updates changed texts and removes rows that are no longer in the files, so
    running it again changes nothing. Seeding is skipped while a migration is still pending, such as
    after `dotnet ef database update <OlderMigration>`, because the content tables may not exist yet.
  - Before anything is written, the files are checked: every text needs both `th` and `en`, every card
    code must exist, no card may appear twice, every file names its source, and an unknown JSON
    property is an error. A problem stops the seeding with a list of what is wrong.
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
- Endpoints send a command or query through Mediator and turn its `Result` into a response with
  `ToHttpResult()`: `200` with the value, `204` for a `Result` without a value, or an error.
- JSON property names are camelCase. Enum values are snake_case strings, such as `three_cards`, the same
  style as card codes. A number in place of an enum value is refused with `400` `bad_request`, so clients
  never depend on the order of enum members.

### Tarot draw

`POST /api/divination/tarot/draws` draws a spread on the server and returns each reading in both
Thai and English. It needs no sign-in, and nothing about the caller is saved.
The app calls it once, when the user opens the face-down cards they chose; the server decides then,
at random, which card each one is ([Product concept](01-product-concept.md#tarot)).
It is a `POST` because every call gives a new random result, and the response has
`Cache-Control: no-store`, so no cache ever answers it.

```json
{ "spread": "three_cards" }
```

`spread` is `one_card` or `three_cards`. A missing `spread` is a validation error; an unknown one is
`bad_request`. The answer lists the cards in the order of the spread's positions:

```json
{
  "spread": "three_cards",
  "cards": [
    { "position": "past", "cardCode": "the_tower", "isReversed": true, "text": { "th": "...", "en": "..." } },
    { "position": "present", "cardCode": "the_star", "isReversed": false, "text": { "th": "...", "en": "..." } },
    { "position": "future", "cardCode": "the_sun", "isReversed": false, "text": { "th": "...", "en": "..." } }
  ]
}
```

- `position` is `only` for the one-card spread, otherwise `past`, `present` and `future`.
- The app shows each card's name and picture from `cardCode`; the API sends only the reading text.
- `text` holds both languages, so when the user switches language on a result, the app shows the
  same cards with the other text and does not call the API again (a second call would draw new
  cards). This is the one exception to choosing the language with `Accept-Language` (see
  [Language](#language)); the header is still read and echoed in `Content-Language`.
- Until the Minor Arcana readings are written, the cards come from the 22 Major Arcana.

### CORS

The app calls the API from its webview, so the API allows these origins:

| Origin | Where | Environments |
|---|---|---|
| `http://tauri.localhost` | Tauri 2 on Windows and Android | All |
| `tauri://localhost` | Tauri 2 on macOS and Linux | All |
| `http://localhost:4200` | Angular dev server (`npm start`, `npm run tauri dev`) | Development only |

- Allowed methods are `GET` and `POST`, and allowed request headers are `Content-Type` and
  `Accept-Language`. `Retry-After` is exposed so the app can wait after a `429`. The auth PR adds
  `Authorization` when the first endpoint needs it.
- No cookies are sent, so credentials stay off.
- CORS runs before error handling and rate limiting, so errors and `429` responses carry the CORS
  headers too, and a preflight request does not count against the rate limit.
- The origins are fixed in code (`Fortune.Api/Cors/CorsSetup.cs`), not in settings, because they come
  from Tauri and do not change between deployments.

### Errors

Every error response is **ProblemDetails** (RFC 9457) with the media type `application/problem+json`:
failed results, validation errors, unknown routes, rate limits and unhandled exceptions.

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Not Found",
  "status": 404,
  "detail": "The card does not exist.",
  "traceId": "00-769c10d52642c9419ea8d5eb83a1ab0d-976303b917a26b05-00",
  "code": "divination.card_not_found"
}
```

- **`code`** is always present and stable, so the app translates it with Transloco.
  Errors from a module are named `module.snake_case`. Errors made by the pipeline have no prefix:
  `validation_failed`, `not_found`, `too_many_requests`, `internal_error`.
- **`detail`** is English text for developers. The API does not translate error messages.
- A validation error (`400`) also has `errors`: messages per field, with field names in camelCase.
- A request the endpoint cannot bind, such as broken JSON or a value of the wrong type, returns `400`
  with `code` `bad_request` in every environment (`RouteHandlerOptions.ThrowOnBadRequest` is off).
- An unhandled exception returns `500` without the exception message or stack trace, in every
  environment. The exception is logged with the same `traceId`.

| `ErrorType` | HTTP status |
|---|---|
| `Validation` | 400 |
| `Unauthorized` | 401 |
| `Forbidden` (including "subscription required") | 403 |
| `NotFound` | 404 |
| `Conflict` | 409 |

### Language

- `Accept-Language` selects the reading language: `th` or `en`, including regional forms such as
  `en-US`, with quality values respected. Any other language, or no header, falls back to **`th`**,
  the same default as the app.
- The response says which language was used in `Content-Language`.
- Endpoints read the choice with `HttpContext.GetLanguage()` and pass it to queries as a `Language` value.
- Exception: the tarot draw returns both languages in one answer (a `LocalizedText` with `th` and
  `en`), because a draw cannot be repeated to get the other language.
- Only the UI culture follows the header. The formatting culture stays invariant, because the Thai
  culture formats dates in the Buddhist calendar.

### Rate limiting and health

- Built-in ASP.NET Core **rate limiting**, per client IP address, in fixed one-minute windows:
  **60 requests** for every endpoint, and **10** on top of that for auth endpoints
  (the `auth` policy). Both numbers are in the `RateLimiting` section of `appsettings.json`.
- A rejected request gets `429` with a `Retry-After` header.
- Free draws have no daily limit; rate limiting is the only protection.
- Behind Caddy, the client IP is the proxy's address until forwarded headers are set up with deployment.
- **Health checks** at `/health`, without rate limiting.

### Logging and API docs

- **Serilog** writes one structured line per request (method, path, status, duration) to the console.
  Levels are set in the `Serilog` section of `appsettings.json`.
- OpenAPI document at `/openapi/v1.json` with a **Scalar** UI at `/scalar`, in Development only.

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
- **Menu:** shows only pages that exist (now Home and Tarot). Each new page adds its own menu item in
  its own PR. On desktop the menu is in the header; below 600 px it moves to a bar at the bottom of the
  window.
- **Calling the API:** the API address is the `API_BASE_URL` token in `src/app/core/api/`. Until the
  server is deployed it is `http://localhost:5299`, the API run from `backend/README.md`.
- **Tarot page** (`features/tarot`): the user picks one or three cards from the face-down deck, then
  opens them with one call to the tarot draw endpoint. The deck is one tab stop (arrow keys, Home and
  End move between cards); each card is a button with `aria-pressed`, and animations stop when the
  device asks for reduced motion. The layout holds 22 cards now and 78 after the Minor Arcana: at
  most 13 cards a row on desktop and 5 on a 360 px phone, with rows overlapping so every card keeps a
  visible press area of at least 56 x 45 px.
- **Illustrations** are SVG files drawn for this project, one per picture, so colour codes stay out of
  the page templates and stylesheets.
- Static assets (tarot card art, omikuji slips) are bundled with the app, so no blob storage is needed.
  Tarot art comes from scans of the public-domain 1909 deck, with the source credited
  (see [ADR 0012](adr/0012-readings-from-traditional-texts.md)). The files are in
  `src/assets/tarot/cards/`, one `.webp` per card code, and `SOURCES.md` there names the scan each
  file comes from. The face-down card back is our own drawing (`illustrations/card-back.svg`).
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
  switch inline styles off). `connect-src` also allows the API's address (`http://localhost:5299` until
  deployment). `npm run tauri dev` on Windows does not enforce the policy, so a change to it is checked
  with `npm run tauri build`.

## Testing strategy

| Level | Scope | Tools |
|---|---|---|
| Unit | Divination algorithms, domain rules. They have no I/O, so they run fast. Saju pillars are compared with a reliable manseryeok (만세력) calendar. Tarot draws use a `Random` subclass with fixed results. | xUnit, Shouldly, `FakeTimeProvider` |
| Architecture | No module uses another module's entities or schema. Every command and query returns `Result`, and validation attributes on positional records use the `property:` target. | xUnit, Mono.Cecil, reflection |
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
