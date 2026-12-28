# ADR 0012 — No AI at runtime; content drafted with AI help from named texts

**Status:** Accepted · 2026-12 (revised 2026-12-28: tarot cards are chosen face down)

## Context
Readings could be written by an AI model for each user, or taken from the rules and
interpretations of each tradition's texts. Writing all content by hand, in two languages, is the
biggest effort in the project. Tarot draws are random, so "the same input" has to mean
the cards that were drawn, not the request.

## Decision
Readings are **deterministic**: algorithms implement each tradition's rules, and interpretations
come from curated content stored as data (`text_th`, `text_en`). Content is rewritten in our own
words from public-domain sources.

- **Draws are random, text is fixed.** The user chooses face-down cards from the whole deck (one or
  three); when they are opened, the server decides at random which card each chosen card is, with a
  50 % chance of reversed. The first reading belongs to the first card chosen. The app cannot know or
  influence the cards before they are opened, so the choice is part of the ritual, not of the result.
  The same drawn cards always give the same text. The draw takes its randomness from a `Random` passed
  in, so tests fix the result.
- **No AI at runtime.** The app never generates a reading with AI while it is being used.
- **Who writes the content.** The content is drafted with AI help from **named public-domain texts**,
  and the project owner reviews every piece before it is merged.
- **Named sources.**
  - Tarot: A. E. Waite, *The Pictorial Key to the Tarot*.
  - Lucky colour: the colour for the day comes from Sunthorn Phu's *Sawatdi Raksa* (สวัสดิรักษาคำกลอน).
    The colour to avoid is the kalakini colour of the birth weekday, and the replacement colour on a
    clash is the Sri colour, both from Mahathaksa. The actual texts are checked before the lucky-colour
    backend is built; no colour table is written from memory.
  - Every other system names its source text before its work starts.
- **Stored as reviewed data.** Content lives in JSON files in the repository, so every change is
  reviewed in a pull request, and EF Core seeding copies it into the database. Each text names its
  source, and a check stops the seeding when a text is missing Thai or English
  ([Architecture: Data](../02-architecture.md#data)). Tarot files also quote Waite's original words
  beside each reading, so a reviewer can compare the two.
- **Tarot art** comes from scans of the public-domain **1909** deck, with the source credited.
  The 1971 U.S. Games Systems edition is never used, and the app does not use the name "Rider-Waite".

## Consequences

**Positive**

- The same drawn cards or birth data always give the same reading, so every rule can be unit tested
- No AI API cost at runtime, and no risk of made-up interpretations reaching users unreviewed
- Respects each tradition as it is written

**Negative**

- Content has to be drafted for every system, in both languages, and every piece reviewed by hand. This is the
  biggest effort in the project, and it is why the MVP has only five systems.

## Alternatives considered
- **AI-generated readings at runtime:** ongoing cost, results that cannot be reproduced, and harder to test
- **Content written with no AI help:** slower, with no gain in accuracy once every draft is reviewed
  against its named source
