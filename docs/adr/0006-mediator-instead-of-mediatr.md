# ADR 0006 — Source-generated Mediator instead of MediatR

**Status:** Accepted · 2026-12

## Context
Both earlier projects use MediatR 13 for CQRS. From version 13, MediatR moved to a commercial
licence. A free community licence exists, but it needs a licence key.

## Decision
Keep the CQRS approach, and use **Mediator** (martinothamar/Mediator, MIT licence), which generates
its dispatch code at compile time.

## Consequences

**Positive**

- Free with no licence key, and faster because it does not use reflection at runtime
- Familiar API (`IRequest`, handlers, pipeline behaviours), so moving over is easy
- A missing handler is reported at compile time

**Negative**

- Smaller community than MediatR

## How it is set up

- The API calls the generated `AddMediator` with **scoped** lifetime, because handlers use the scoped
  `IAppDbContext`. Messages and handlers are found in `Fortune.Application`.
- Pipeline behaviours are listed in `AddMediator` in the order they run: logging, then validation.
  Mediator registers them for each message, not as open generics.
- Every command and query returns `Result` or `Result<T>`. The behaviours are constrained to these
  types, which lets the validation behaviour return a failed result instead of throwing. Because a
  message with another response type would skip the behaviours silently, an architecture test checks
  that every command and query returns `Result` or `Result<T>`.
- A message without a handler fails the build (Mediator diagnostic `MSG0005`).

## Alternatives considered
- **MediatR 13+** (both earlier projects): commercial licence
- **No mediator, handlers injected directly:** a valid simpler option, but loses pipeline behaviours
  such as validation and logging
