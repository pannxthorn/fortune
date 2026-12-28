# ADR 0012 — Readings come from traditional texts, not AI

**Status:** Accepted · 2026-12

## Context
Readings could be written by an AI model for each user, or taken from the rules and
interpretations of each tradition's texts.

## Decision
Readings are **deterministic**: algorithms implement each tradition's rules, and interpretations
come from curated content stored as data (`text_th`, `text_en`). Content is rewritten in our own
words from public-domain sources.

## Consequences

**Positive**

- The same input always gives the same reading, so every rule can be unit tested
- No AI API cost, and no risk of made-up interpretations
- Respects each tradition as it is written

**Negative**

- Content has to be written by hand, in both languages, for every system. This is the biggest
  effort in the project, and it is why the MVP has only five systems.

## Alternatives considered
- **AI-generated readings:** ongoing cost, results that cannot be reproduced, and harder to test
