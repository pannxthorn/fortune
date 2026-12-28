# ADR 0002 — Modular monolith instead of microservices

**Status:** Accepted · 2026-12

## Context
MII-NII-ERP used a "microservices-ready" layout with a YARP API gateway in front of the services.
This project has one developer and one product, and it must run for free on a single VM.

## Decision
Build a **modular monolith**: separate modules (Divination, Membership, Billing, Notifications)
inside one solution, with Clean Architecture layering. Deploy one API and one worker.

## Consequences

**Positive**

- One deployment, one database, simple local development and debugging
- Module boundaries still enforced: no module reads another module's tables
- A module can be extracted into its own service later, along an existing boundary

**Negative**

- Modules cannot be scaled independently. That is not needed at this size.

## Alternatives considered
- **Microservices + YARP gateway** (used in MII-NII-ERP): more services to host and monitor,
  network calls between services, and distributed data, with no problem here that this solves.
