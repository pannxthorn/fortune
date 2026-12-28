# ADR 0014 — One dark navy and gold theme, bundled fonts and original illustrations

**Status:** Accepted · 2026-12-28

## Context
PR 06 shipped the Angular skeleton with Material's default violet theme and system fonts. The app
needs its own look before the reading screens are built, so every later screen starts from the same
colours, type and spacing. The approved mockup of the home page (Thai and English, 1280 and 390 px)
and the colour token table are in [docs/design/](../design/README.md) (images in
[docs/design/mockups/](../design/mockups/)).

Constraints:

- The desktop and mobile builds must work offline, and the content security policy allows fonts and
  images only from the app itself, so nothing may load from a font CDN.
- Thai vowels and tone marks stack above and below the letters and are clipped at tight line heights.
- The app window can be made as narrow as 360 px.

## Decision

**One look.** The MVP has a single dark navy and gold look and no light/dark switch. Both modes
would double the colour work and the screenshots to check, for a portfolio app that is shown in one
look. `color-scheme: dark` is set on the page, so the browser draws its scrollbars and form controls
to match.

**Theme in one place.** All colours, fonts, shapes and type roles are defined in
`frontend/fortune-app/src/styles/_theme.scss`:

- The Material theme is generated as a dark theme, then the eleven tokens of the design are set
  exactly with `mat.theme-overrides`, so Material components and our own components share the same
  `--mat-sys-*` variables.
- Values Material has no token for (font stacks, type roles of the mockup, corner radii, content width,
  focus ring) are `--app-*` variables defined next to them.
- Components use only these variables. `npm run check:colors` fails CI when a template or stylesheet
  under `src/app` contains a colour code.

**Fonts bundled with the app.** Prompt 500 and 600 for headings and labels, IBM Plex Sans Thai Looped
400 for body text, both under the SIL Open Font License 1.1. The `.woff2` files and each font's
`OFL.txt` are committed under `src/assets/fonts/`, so the licence ships with the app.

- Prompt comes from `@fontsource/prompt` 6.0.1, Thai and Latin files only.
- IBM Plex Sans Thai Looped is IBM's original Regular file from `@ibm/plex-sans-thai-looped` 1.1.0,
  not a subset: "Plex" is a Reserved Font Name, so a modified font could not keep its name.
- The files are copied in rather than installed from npm: the IBM package runs a telemetry script on
  install, and copying keeps the fonts, their licences and the exact weights in one reviewable place.
- `font-synthesis: none` stops the browser from faking a weight that is not bundled.

**Line heights for Thai.** Headings 1.5, labels 1.6, body 1.8. At 1.4 and 1.6 stacked marks were
measured 1 to 1.6 px outside the line box. Text lines never get `overflow: hidden` without padding.

**Contrast.** Text is at least 6.8:1 against the backgrounds it sits on (4.5:1 is the minimum).
Meaningful icons, badge borders and the 3 px focus ring are at least 4.6:1 (3:1 is the minimum).

**Menu.** The menu shows only pages that exist. With only the home page there is no menu bar; each new
page adds its own menu item in its own PR (PR 11 adds Home and Tarot).

**Original illustrations.** The logo, the card backs, the omikuji slips, the colour wheel, the
Mahathaksa grid and the Saju pillars were drawn for this project as SVG. None were copied from a
template or example website: the style example the look was chosen from is inspiration only, and none
of its files are in the repository. Each illustration is its own file in `src/assets/illustrations/`.
Colour codes are allowed inside those files, because they are part of the drawing, but not in page
templates or stylesheets. A narrow crop for the phone layout is a `<view id="compact">` inside the
same file.

## Consequences

**Positive**

- Later screens reuse the theme and only add layout
- Works offline and inside the strict content security policy
- Thai text is not clipped, and the licences of everything shipped are in the repository

**Negative**

- About 110 KB of font files in the repository, updated by hand
- Users who prefer a light look cannot switch to one
- The illustrations' colours are outside the token table, so a palette change has to edit them too

## Alternatives considered

- **Google Fonts CDN:** blocked by the content security policy and needs a network connection
- **Fonts as npm dependencies:** the IBM package runs telemetry on install, and the build would load
  every weight unless each file is picked by hand anyway
- **Light and dark themes with a switch:** more design and testing work with no benefit for the demo
- **Inline SVG in the page templates:** would put colour codes in the templates
