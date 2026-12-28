# 4. Coding Standards

The goal is **human-friendly code**: someone new to the repository should understand any file
within a few minutes. Tools enforce these rules wherever they can, so nobody has to remember them.

## 1. Naming

- Use the [Glossary](GLOSSARY.md) for every Thai domain term. One concept gets one English name everywhere.
- Follow .NET conventions: `PascalCase` types and members, `camelCase` locals, `_camelCase` private fields.
  Private `const` and private `static readonly` fields use `PascalCase`, like `MaxCardsPerDraw`.
- Commands and queries are named **verb + noun + kind**: `CreateSubscriptionCommand`, `GetReadingHistoryQuery`.
- Booleans read as questions: `IsActive`, `HasActivePlan`, `CanDraw`.

Avoid:

```csharp
public class SYS_USER { public int CREATED_BY_ID { get; set; } }
public record CommandCreateCompany(...);
```

Prefer:

```csharp
public class User { public Guid CreatedById { get; init; } }
public record CreateCompanyCommand(...);
```

## 2. No magic values

Avoid:

```csharp
string GetColor(int d) { if (d == 0) return "red"; /* ... */ }
```

Prefer:

```csharp
public static Color ColorOf(DayOfWeek day) => day switch
{
    DayOfWeek.Sunday    => Color.Red,
    DayOfWeek.Monday    => Color.Yellow,
    DayOfWeek.Tuesday   => Color.Pink,
    DayOfWeek.Wednesday => Color.Green,
    DayOfWeek.Thursday  => Color.Orange,
    DayOfWeek.Friday    => Color.LightBlue,
    DayOfWeek.Saturday  => Color.Purple,
    _ => throw new ArgumentOutOfRangeException(nameof(day))
};
```

The colours in this example only show the coding style. They are not the app's colour rules, which
come from the source texts (see [Product concept](01-product-concept.md#lucky-colour-of-the-day)).

## 3. Small functions, early returns

Each function does one thing at one level of abstraction. Use guard clauses instead of nested `if`s.
For the size limits, see [14. File and function size](#14-file-and-function-size).

```csharp
if (user is null)             return MembershipErrors.UserNotFound;
if (!user.IsActive)           return MembershipErrors.UserInactive;
if (!user.HasActivePlan(now)) return BillingErrors.SubscriptionRequired;

return Result.Ok(reading);
```

## 4. Comments

**The junior test:** if a junior developer could not understand a piece of code just by reading it,
write a comment. Typical cases:

- Complex algorithms, such as the Saju pillar calculation
- Traditional rules the code follows, and which text they come from
- Non-obvious decisions or workarounds, and why they were needed

```csharp
// Mahathaksa: start counting from the birth-day planet and move clockwise through the 8 positions.
foreach (var planet in Mahathaksa.OrderFrom(birthPlanet))
```

Code that already explains itself needs no comment:

```csharp
foreach (var planet in planets)
```

**No emoji:** not in code, comments, identifiers or log messages, and not anywhere in the
documentation (`docs/`, READMEs).

## 5. Immutable by default

Use `record` types and `init` setters for DTOs, commands, queries and reading results.
A reading that has been calculated never changes.

## 6. Errors

| Situation | Mechanism |
|---|---|
| Expected outcome (not found, subscription expired, invalid input) | `Result` / `Result<T>` |
| Truly exceptional (database down, bug) | Exception → global handler → ProblemDetails |

`Result`, `Result<T>` and `Error` live in `Fortune.Domain.Common`. An `Error` converts to a failed
`Result` by itself, so a handler can return it directly:

```csharp
public static class DivinationErrors
{
    public static readonly Error CardNotFound =
        Error.NotFound("divination.card_not_found", "The card does not exist.");
}
```

- Error codes are `module.snake_case`. Clients translate them, so never change a code once it is used.
- The message is English text for developers. User-facing text comes from Transloco in the app.

### Validation

Put DataAnnotations attributes on commands and queries. For a rule across several fields, implement
`IValidatableObject`. The validation pipeline behaviour checks both before the handler runs.
On a positional record, add the `property:` target, or the attribute is not checked
(an architecture test catches a missing target):

```csharp
public sealed record DrawTarotCommand([property: Range(1, 3)] int CardCount) : ICommand<Result<Reading>>;
```

Nullable reference types are on, and warnings are errors.

## 7. Keep it simple (YAGNI)

- Use interfaces **only at boundaries**: database, LINE, Stripe, time. Domain logic uses plain classes.
- Inject `TimeProvider`, never call `DateTime.Now`, so time-based rules can be tested.
- Pass a `Random` into code that draws at random, never create one inside it, so draws can be tested.
  The server passes `Random.Shared`. A test passes a subclass that overrides `Next` with fixed results,
  so `Random` needs no interface of its own.
- Add no abstraction until a second real use appears.

## 8. Async

- Pass a `CancellationToken` through every async call chain.
- Never block on async code (`.Result`, `.Wait()`).

## 9. C# style

- File-scoped namespaces, one public type per file
- Primary constructors for dependency injection
- `sealed` by default for classes that are not designed to be inherited
- Use `var` when the type is obvious from the right-hand side

## 10. Tests are documentation

- Name tests `Method_Scenario_ExpectedResult`, or name them after the rule they prove.
- Structure each test as Arrange / Act / Assert, separated by blank lines.
- Use `[Theory]` with data to show a traditional rule as a table.

```csharp
[Theory]
[InlineData(DayOfWeek.Sunday,    Color.Red)]
[InlineData(DayOfWeek.Wednesday, Color.Green)]
public void ColorOf_ReturnsTraditionalDayColor(DayOfWeek day, Color expected)
{
    var color = DayColor.ColorOf(day);

    color.ShouldBe(expected);
}
```

The colours in this example only show the coding style. They are not the app's colour rules, which
come from the source texts (see [Product concept](01-product-concept.md#lucky-colour-of-the-day)).

## 11. Angular

- Standalone components, **signals**, `OnPush`
- TypeScript `strict`, with no `any`
- Folders by feature (`features/tarot`, `features/saju`, …)
- Container components fetch data. Presentational components only render.
- All user-facing text goes through Transloco keys. Never hardcode Thai or English strings.
- Colours, fonts and radii come from the theme variables (`--mat-sys-*`, `--app-*`), never a colour
  code in a component (see [Design](design/README.md)).

## 12. Rust (Tauri)

- Rust handles only what needs the operating system: notifications, secure storage, deep links.
- Business logic stays in the backend.
- Formatting is plain `rustfmt` with no `rustfmt.toml`.
- Lint settings live in `src-tauri/Cargo.toml` (`[lints.clippy]`) and the size thresholds in
  `src-tauri/clippy.toml`.
- A window gets only the permissions listed in `src-tauri/capabilities/`. Add a permission in the
  same PR as the code that needs it, never a broad one "for later".

## 13. Git

- **Conventional Commits:** `feat:`, `fix:`, `refactor:`, `test:`, `docs:`, `chore:`
- Small, focused pull requests. CI must pass before merging.

## 14. File and function size

These limits are a moderate middle ground, close to the defaults of common tools. See
[ADR 0013](adr/0013-file-and-function-size-limits.md).

- **Target:** the normal size to aim for
- **Ceiling:** CI fails above this, and the file has to be split

In C#, parameter count and nesting depth are checked in code review, not by CI.
All other limits are checked by CI.

Lines are counted as shown in the editor, including blank lines and comments.

### Files

| File type | Target | Ceiling |
|---|---|---|
| C# (handlers, domain, infrastructure, endpoints) | ≤ 300 | 500 |
| Angular `.ts`, services, `.scss` | ≤ 300 | 400 |
| Angular templates `.html` | ≤ 200 | 300 |
| Rust | ≤ 400 | 600 |
| Test files (any language) | ≤ 500 | 800 |

### Methods and functions

| Rule | Limit |
|---|---|
| Length | target ≤ 40 lines, ceiling 60 |
| Parameters | ≤ 5 (otherwise group them into a record or object) |
| Nesting depth (`if` / loops) | ≤ 4 |
| Complexity | ≤ 15 |

### Excluded

EF Core migrations, source-generated code (Mediator, Mapperly), seed JSON files, i18n files
(`th.json`, `en.json`) and lock files.

Angular test files (`*.spec.ts`) have no function length limit, because ESLint
`max-lines-per-function` counts a whole `describe` block as one function. Their file ceiling of 800
lines still applies.

### The spirit of the rule

The numbers are a **warning signal, not a target**. Never split a file just to get under a limit.
If a split makes the code harder to follow, the responsibilities were divided in the wrong place.
With one use case per handler and one algorithm per class, most files will sit well below the ceiling.

## Enforcement

| Area | Tooling |
|---|---|
| C# | `.editorconfig`, .NET analyzers (`AnalysisLevel` = `latest-recommended`), `TreatWarningsAsErrors`, `dotnet format` |
| C# size | Method length: Meziantou.Analyzer `MA0051` (60 lines). Complexity: `CA1502`. File length: CI line-count script. Parameter count and nesting depth: code review. |
| Angular | angular-eslint, Prettier |
| Angular size | ESLint `max-lines`, `max-lines-per-function`, `max-params`, `max-depth`, `complexity` |
| Rust | `cargo clippy -- -D warnings`, `cargo fmt` |
| Rust size | clippy `too_many_lines` (60), `cognitive_complexity` (15) and `too_many_arguments` (5), thresholds in `src-tauri/clippy.toml`. File length: CI line-count script. Nesting depth: code review. |
| No emoji | CI script scans source and documentation files (`.cs`, `.ts`, `.html`, `.scss`, `.rs`, `.md`) and fails on any emoji character |
| Commits | Conventional Commits |
| CI | GitHub Actions runs everything above on each pull request |

### Running the line-count and emoji checks locally

The scripts in `scripts/` need only Node.js 22 or later and git, so they run the same way on
Windows, macOS and Linux. Run them from the repository root:

```
node scripts/check-line-count.mjs
node scripts/check-emoji.mjs
node --test "scripts/tests/*.test.mjs"
```

Each check prints the file (and the line and column for an emoji) and exits with code 1 when it
finds a problem. The `Repo checks` workflow runs all three on each pull request.
