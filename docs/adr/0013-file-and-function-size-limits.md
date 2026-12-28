# ADR 0013 — Moderate file and function size limits

**Status:** Accepted · 2026-12 (revised 2026-12-28)

## Context
Size limits keep code readable, but there is no industry standard. Common tool defaults vary widely:

| Source | Per file | Per function |
|---|---|---|
| ESLint (`max-lines`, `max-lines-per-function`) | 300 | 50 |
| Angular Style Guide (earlier edition) | 400 | 75 |
| Rust clippy (`too_many_lines`) | — | 100 |
| Meziantou.Analyzer `MA0051` (C#) | — | 60 |
| SonarQube | 1,000 | cognitive complexity 15 |

## Decision
Use a **moderate** set of limits, close to these defaults. Each limit has a target and a CI-enforced ceiling.
Details: [Coding standards §14](../04-coding-standards.md#14-file-and-function-size).

- Files: C# 300 / 500, Angular `.ts` 300 / 400, templates 200 / 300, Rust 400 / 600, tests 500 / 800
- Methods: 40 / 60 lines, ≤ 5 parameters, nesting ≤ 4, complexity ≤ 15
- In C#, parameter count and nesting depth are checked in code review. Every other limit is checked by CI.
- Angular test files (`*.spec.ts`) have no function length limit, because ESLint counts a whole
  `describe` block as one function. The 800-line file ceiling still applies.

## Consequences

**Positive**

- Matches what working teams use, so it reads as realistic, not dogmatic
- Catches real problems (god classes, long methods) without forcing artificial splits
- Mostly enforced automatically in CI

**Negative**

- Allows somewhat larger files than strict Clean Code would

## Alternatives considered
- **Strict limits** (handlers ≤ 150, domain ≤ 250, methods ≤ 40, close to *Clean Code*): splits code
  into many tiny files, which means jumping between files to follow one piece of logic
- **No limits:** nothing stops large files from growing over time
