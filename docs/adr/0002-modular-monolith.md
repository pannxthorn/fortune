# ADR 0002 — Modular monolith instead of microservices

**Status:** Accepted · 2026-12 (revised 2026-12-28)

## Context
MII-NII-ERP used a "microservices-ready" layout with a YARP API gateway in front of the services.
This project has one developer and one product, and it must run for free on a single VM.

## Decision
Build a **modular monolith**: separate modules (Divination, Membership, Billing, Notifications)
inside one solution, with Clean Architecture layering. Deploy one API and one worker.

- Each module's tables live in their own PostgreSQL schema, mapped by one `IAppDbContext`
  ([ADR 0005](0005-dbcontext-instead-of-generic-repository.md)).
- An architecture test fails the build if one module uses another module's entities or schema.
- A module that needs another module's data calls a contract that the owning module implements.
  The daily notification job gets due members from Membership and Billing this way.

## Consequences

**Positive**

- One deployment, one database, simple local development and debugging
- Module boundaries still enforced: no module reads another module's tables, and a test checks it
- A module can be extracted into its own service later, along an existing boundary

**Negative**

- Modules cannot be scaled independently. That is not needed at this size.

## Alternatives considered
- **Microservices + YARP gateway** (used in MII-NII-ERP): more services to host and monitor,
  network calls between services, and distributed data, with no problem here that this solves.
