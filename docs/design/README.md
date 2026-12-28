# Design

The look of the app: colour tokens, type, shapes and the approved mockups. The decision and its
reasons are in [ADR 0014](../adr/0014-app-theme-and-bundled-assets.md). The values are defined once,
in `frontend/fortune-app/src/styles/_theme.scss`.

## Mockups

Approved 2026-12-28. The cards show "coming soon" until each reading's PR makes it work.
The images are at twice the size in pixels, saved with fewer colours to keep the repository small.

| | 1280 px | 390 px |
|---|---|---|
| Thai | [home-th-1280.png](mockups/home-th-1280.png) | [home-th-390.png](mockups/home-th-390.png) |
| English | [home-en-1280.png](mockups/home-en-1280.png) | [home-en-390.png](mockups/home-en-390.png) |

The page also has to hold up at 360, 768 and 1920 px with no horizontal scrolling. Content is at
most 1240 px wide. Below 600 px the phone layout is used.

## Colour tokens

Contrast is the lowest ratio against the backgrounds the colour is used on.

| Colour | Code | Used for | Theme variable | Lowest contrast |
|---|---|---|---|---|
| App background | `#14172A` | Page background, hero panel | `--mat-sys-surface` | - |
| Main panel | `#1D2138` | Main panel, language switcher | `--mat-sys-surface-container` | - |
| Card | `#282D49` | Cards | `--mat-sys-surface-container-high` | - |
| Illustration ground | `#2B2F52` | Behind card illustrations | `--mat-sys-surface-container-highest` | - |
| Main text | `#F3F1EA` | Text, focus ring | `--mat-sys-on-surface` | 11.8:1 |
| Secondary text | `#B6B8C9` | Subtitles, summaries, countries | `--mat-sys-on-surface-variant` | 6.8:1 |
| Gold | `#E4B75A` | Highlighted heading, chosen language, main buttons | `--mat-sys-primary` | 7.1:1 |
| Text on gold | `#2A1D03` | Text on gold buttons | `--mat-sys-on-primary` | 8.7:1 |
| Pink | `#EE9DB4` | Members-only lock icon, card positions | `--mat-sys-tertiary` | 6.4:1 |
| Outline | `#8F96BC` | Badge and secondary button borders | `--mat-sys-outline` | 4.6:1 |
| Decorative line | `#434968` | Decorative lines only, never meaning | `--mat-sys-outline-variant` | - |

Minimums: text 4.5:1, focus ring and meaningful icons 3:1.

## Type

| Role | Font | Weight | Size (phone) | Line height | Variable |
|---|---|---|---|---|---|
| Brand name | Prompt | 600 | 22 px | 1.5 | `--app-type-brand` |
| Page title | Prompt | 600 | 44 px (28 px) | 1.5 | `--app-type-display` |
| Section title | Prompt | 600 | 26 px (22 px) | 1.5 | `--app-type-section` |
| Card title | Prompt | 600 | 20 px (18 px) | 1.5 | `--app-type-card-title` |
| Badge | Prompt | 500 | 14 px | 22 px | `--app-type-badge` |
| Lead text | IBM Plex Sans Thai Looped | 400 | 18 px (16 px) | 1.8 | `--app-type-lead` |
| Body | IBM Plex Sans Thai Looped | 400 | 16 px | 1.8 | `--app-type-body` |
| Small | IBM Plex Sans Thai Looped | 400 | 14 px | 1.8 | `--app-type-small` |

Only these weights are bundled. Material's own titles and labels also use Prompt, because it is the
font with weights 500 and 600.

## Shapes

| Element | Radius | Variable |
|---|---|---|
| Main panel, phone hero | 28 px | `--app-radius-panel` |
| Desktop hero | 24 px | `--app-radius-hero` |
| Card | 20 px | `--app-radius-card` |
| Badge | 16 px | `--app-radius-badge` |

Buttons and toggles are 44 px high, so they are easy to tap.

## Illustrations

Drawn for this project, one SVG file each in `frontend/fortune-app/src/assets/illustrations/`. Their
colours are part of the drawing and are not tokens. The face-down tarot card back
(`card-back.svg`) is one of them. The tarot card faces are not illustrations: they are scans of the
public-domain 1909 deck in `src/assets/tarot/cards/` (see [ADR 0012](../adr/0012-readings-from-traditional-texts.md)).
