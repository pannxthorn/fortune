# ADR 0012 — Readings come from traditional texts, not AI

**Status:** Accepted · 2026-12 (revised 2026-12-28)

## Context
Readings could be written by an AI model for each user, or taken from the rules and
interpretations of each tradition's texts. Tarot draws are random, so "the same input" has to mean
the cards that were drawn, not the request.

## Decision
Readings are **deterministic**: algorithms implement each tradition's rules, and interpretations
come from curated content stored as data (`text_th`, `text_en`). Content is rewritten in our own
words from public-domain sources.

- **Draws are random, text is fixed.** The server draws tarot cards (one-card and three-card spreads,
  50 % chance of reversed). The same drawn cards always give the same text.
- **Who writes the content.** Claude drafts the text from **named public-domain texts**, and the
  project owner reviews it before it is merged. The app calls no AI at runtime.
- **Named sources.**
  - Tarot: A. E. Waite, *The Pictorial Key to the Tarot*.
  - Lucky colour: the colour for the day comes from Sunthorn Phu's *Sawatdi Raksa* (สวัสดิรักษาคำกลอน).
    The colour to avoid is the kalakini colour of the birth weekday, and the replacement colour on a
    clash is the Sri colour, both from Mahathaksa. The actual texts are checked before the lucky-colour
    backend is built; no colour table is written from memory.
  - Every other system names its source text before its work starts.
- **Tarot art** comes from scans of the public-domain **1909** deck, with the source credited.
  The 1971 U.S. Games Systems edition is never used, and the app does not use the name "Rider-Waite".

## Consequences

**Positive**

- The same drawn cards or birth data always give the same reading, so every rule can be unit tested
- No AI API cost at runtime, and no risk of made-up interpretations reaching users unreviewed
- Respects each tradition as it is written

**Negative**

- Content has to be written for every system, in both languages, and reviewed by hand. This is the
  biggest effort in the project, and it is why the MVP has only five systems.

## Alternatives considered
- **AI-generated readings at runtime:** ongoing cost, results that cannot be reproduced, and harder to test
- **Content written with no AI help:** slower, with no gain in accuracy once every draft is reviewed
  against its named source
