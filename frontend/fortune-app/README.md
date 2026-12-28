# Fortune app

The Angular UI of Fortune. See [docs/02-architecture.md](../../docs/02-architecture.md#frontend) for the
folder layout and the rules it follows.

## Requirements

Node.js 22 (22.22.3 or later), 24 (24.15 or later) or 26 and later, as Angular 22 requires, and npm.

## Commands

Run these in `frontend/fortune-app`.

| Command                     | What it does                                                             |
| --------------------------- | ------------------------------------------------------------------------ |
| `npm ci`                    | Installs the exact dependency versions from `package-lock.json`          |
| `npm start`                 | Serves the app at http://localhost:4200 and reloads on change            |
| `npm test -- --watch=false` | Runs the unit tests once (Vitest)                                        |
| `npm run lint`              | Runs angular-eslint, including the size limits from the coding standards |
| `npm run format:check`      | Checks formatting with Prettier (`npm run format` fixes it)              |
| `npm run build`             | Builds for production into `dist/fortune-app`                            |

## Translations

The Thai and English texts are in `src/assets/i18n/th.json` and `src/assets/i18n/en.json`. Every
user-facing text needs a key in both files. Thai is the default language.
