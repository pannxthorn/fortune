# ADR 0008 — UUID v7 public IDs instead of Hashids

**Status:** Accepted · 2026-12

## Context
MII-NII-ERP uses integer keys encoded with Hashids so that IDs are not guessable.
That only hides the number: anyone who can decode it can still reach the record. Real protection
comes from checking that the caller is allowed to see the record. (Hashids has since been renamed Sqids.)

## Decision
- Primary keys are **UUID v7**, created with `Guid.CreateVersion7()`.
- Every data access checks **ownership**: the record must belong to the caller.

## Consequences

**Positive**

- IDs cannot be guessed or enumerated, with no encode/decode step
- UUID v7 values sort by time, so index performance stays close to that of integer keys
- Security rests on authorisation, not obscurity

**Negative**

- 16-byte keys instead of 4 bytes. That is negligible at this size.

## Alternatives considered
- **Integer keys + Hashids** (MII-NII-ERP): security through obscurity, and extra mapping code
- **Random UUID v4:** causes index fragmentation
