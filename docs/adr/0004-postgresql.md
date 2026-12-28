# ADR 0004 — PostgreSQL instead of SQL Server

**Status:** Accepted · 2026-12

## Context
My earlier projects use SQL Server (LocalDB / Express). This project must be hosted for free.

## Decision
Use **PostgreSQL**, running in Docker on the VM, with a managed free tier as a fallback.

## Consequences

**Positive**

- Free everywhere: container, Neon, Supabase
- Fully supported by EF Core (Npgsql), Dapper, Quartz.NET and Testcontainers
- Adds a second database engine to my skill set

**Negative**

- Small dialect differences from T-SQL in raw Dapper queries

## Alternatives considered
- **SQL Server:** few free hosting options, and the Express edition has resource limits
