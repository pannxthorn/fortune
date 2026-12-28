# ADR 0005 — Use DbContext directly instead of a generic repository

**Status:** Accepted · 2026-12

## Context
MII-NII-ERP wraps EF Core in a generic Repository + Unit of Work. PP-ERP has its own Unit of Work.
EF Core's `DbContext` already is a Unit of Work, and each `DbSet<T>` already is a repository.

## Decision
- **Writes:** handlers use EF Core through an `IAppDbContext` interface that exposes the `DbSet`s and `SaveChangesAsync`.
- **Reads:** handlers use **Dapper** through `IReadDbConnection` for fast projections.
- Soft delete and audit fields move to EF Core **global query filters** and a **SaveChanges interceptor**.

## Consequences

**Positive**

- Full EF Core features (`Include`, projections, `AsNoTracking`) with no wrapper getting in the way
- Less code to maintain
- Soft delete can no longer be forgotten in a query

**Negative**

- Application depends on EF Core abstractions through `IAppDbContext`. That is an accepted trade-off.

## Alternatives considered
- **Generic repository + Unit of Work** (MII-NII-ERP): adds a layer that hides EF Core features
  and gives no real benefit
- **Hand-written soft-delete filters** (PP-ERP): easy to forget in a new query
