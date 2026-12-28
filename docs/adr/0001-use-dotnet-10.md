# ADR 0001 — Use .NET 10 (LTS)

**Status:** Accepted · 2026-12

## Context
My earlier projects (MII-NII-ERP, PP-ERP) target .NET 8. .NET 8 support ended on 10 November 2026,
so it no longer gets security patches. This app handles accounts and subscriptions.

## Decision
Use **.NET 10** (LTS, supported until November 2028) with **EF Core 10**.

## Consequences

**Positive**

- Security patches throughout the life of the project
- Newer features: built-in Minimal API validation, `Guid.CreateVersion7()`, built-in OpenAPI

**Negative**

- Some third-party packages may lag behind the newest runtime

## Alternatives considered
- **.NET 8:** out of support
