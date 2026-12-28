# ADR 0005 — Use DbContext directly instead of a generic repository

**Status:** Accepted · 2026-12 (revised 2026-12-28)

## Context
MII-NII-ERP wraps EF Core in a generic Repository + Unit of Work. PP-ERP has its own Unit of Work.
EF Core's `DbContext` already is a Unit of Work, and each `DbSet<T>` already is a repository.

## Decision
- **Writes:** handlers use EF Core through an `IAppDbContext` interface that exposes the `DbSet`s and `SaveChangesAsync`.
- There is **one** `IAppDbContext` for the whole app. Each module's entities map to that module's own
  PostgreSQL schema, and an architecture test stops one module from using another module's `DbSet`s
  ([ADR 0002](0002-modular-monolith.md)).
- **Reads:** handlers use **Dapper** through `IReadDbConnection` for fast projections.
- Soft delete and audit fields move to EF Core **global query filters** and a **SaveChanges interceptor**.

## Consequences

**Positive**

- Full EF Core features (`Include`, projections, `AsNoTracking`) with no wrapper getting in the way
- Less code to maintain
- Soft delete can no longer be forgotten in a query

**Negative**

- Application depends on EF Core abstractions through `IAppDbContext`. That is an accepted trade-off.
- One `IAppDbContext` can see every module's tables, so module boundaries rely on the architecture test.

## Alternatives considered
- **Generic repository + Unit of Work** (MII-NII-ERP): adds a layer that hides EF Core features
  and gives no real benefit
- **Hand-written soft-delete filters** (PP-ERP): easy to forget in a new query
