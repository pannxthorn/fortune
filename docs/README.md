# Fortune — Design Documents

> **Fortune** is a working title.

A cross-platform app that brings fortune-telling systems from many cultures together in one place
(Thai, Korean, Japanese and Western), in **Thai and English**.

This is a **portfolio project**, not a commercial product. Payments run in Stripe **test mode**, so no
real money changes hands. The goal is to show production-grade engineering:
architecture, testing, background jobs, authentication, subscriptions and cross-platform delivery.

**Status:** design phase (December 2026)

## Documents

| # | Document | What it answers |
|---|---|---|
| 1 | [Product concept](01-product-concept.md) | What the app does, for whom, MVP scope |
| 2 | [Architecture](02-architecture.md) | Tech stack, system structure, key flows |
| 3 | [Background jobs](03-background-jobs.md) | The daily notification job, built on Quartz.NET |
| 4 | [Coding standards](04-coding-standards.md) | How code is written and enforced |
| 5 | [Cost & hosting](05-cost-and-hosting.md) | How the whole system runs for free |
| — | [Design](design/README.md) | Colour tokens, type, shapes and approved mockups |
| — | [Glossary](GLOSSARY.md) | Thai ↔ English domain terms used in code |
| — | [Decision records](adr/) | Why each major choice was made, and what was rejected |

## Architecture Decision Records

| ADR | Decision |
|---|---|
| [0001](adr/0001-use-dotnet-10.md) | Use .NET 10 (LTS) |
| [0002](adr/0002-modular-monolith.md) | Modular monolith instead of microservices |
| [0003](adr/0003-tauri-for-desktop-and-mobile.md) | Tauri 2 + Angular for desktop and mobile |
| [0004](adr/0004-postgresql.md) | PostgreSQL instead of SQL Server |
| [0005](adr/0005-dbcontext-instead-of-generic-repository.md) | Use DbContext directly instead of a generic repository |
| [0006](adr/0006-mediator-instead-of-mediatr.md) | Source-generated Mediator instead of MediatR |
| [0007](adr/0007-mapperly-instead-of-automapper.md) | Mapperly instead of AutoMapper |
| [0008](adr/0008-uuid-v7-instead-of-hashids.md) | UUID v7 public IDs instead of Hashids |
| [0009](adr/0009-quartz-for-scheduled-jobs.md) | Quartz.NET for scheduled jobs |
| [0010](adr/0010-aspnet-identity.md) | ASP.NET Core Identity instead of custom auth |
| [0011](adr/0011-stripe-test-mode-subscriptions.md) | Monthly/yearly subscriptions in Stripe test mode |
| [0012](adr/0012-readings-from-traditional-texts.md) | No AI at runtime; content drafted with AI help from named texts |
| [0013](adr/0013-file-and-function-size-limits.md) | Moderate file and function size limits |
| [0014](adr/0014-app-theme-and-bundled-assets.md) | One dark navy and gold theme, bundled fonts and original illustrations |
