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

## Alternatives considered
- **MediatR 13+** (both earlier projects): commercial licence
- **No mediator, handlers injected directly:** a valid simpler option, but loses pipeline behaviours
  such as validation and logging
