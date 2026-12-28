# ADR 0007 — Mapperly instead of AutoMapper

**Status:** Accepted · 2026-12

## Context
MII-NII-ERP uses AutoMapper 13. Recent AutoMapper versions are commercially licensed, and a mapping
mistake only shows up at runtime.

## Decision
Use **Mapperly** (source generator, Apache 2.0). Simple mappings may also be written by hand.

## Consequences

**Positive**

- Mapping errors are reported at compile time
- The generated code is plain C#, so it is easy to read and debug, with no reflection
- Free licence

**Negative**

- Mappers are declared as partial classes, which is slightly more setup per mapping

## Alternatives considered
- **AutoMapper** (MII-NII-ERP): commercial licence and runtime errors
- **Mapster:** free, but its mapping is less explicit
