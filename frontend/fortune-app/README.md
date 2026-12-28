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
| `npm run check:colors`      | Fails when a component under `src/app` writes a colour code itself       |
| `npm run format:check`      | Checks formatting with Prettier (`npm run format` fixes it)              |
| `npm run build`             | Builds for production into `dist/fortune-app`                            |

## Try the tarot page

The tarot page calls the API at `http://localhost:5299`. Start PostgreSQL and the API first, as in
[backend/README.md](../../backend/README.md), then run `npm start` and open
http://localhost:4200/tarot. Without the API, the page shows that it cannot reach the server and keeps
the chosen cards, so "Try again" works once the API is running.

## Desktop app (Tauri)

The desktop app is the same Angular app inside a Tauri 2 window. The Rust part is in `src-tauri/`
and only does what needs the operating system (see
[ADR 0003](../../docs/adr/0003-tauri-for-desktop-and-mobile.md)).

### Set up on Windows

Do these once, in this order. Windows 10 (version 1803 or later) and Windows 11 already have the
WebView2 runtime that Tauri uses, so it does not need installing.

1. **Node.js** as listed under [Requirements](#requirements).
2. **Microsoft C++ Build Tools** with the **Desktop development with C++** workload. Rust uses its
   compiler and linker. Either download the installer from
   https://visualstudio.microsoft.com/visual-cpp-build-tools/ and tick that workload, or run this
   in PowerShell:

   ```powershell
   winget install -e --id Microsoft.VisualStudio.BuildTools --override "--passive --wait --add Microsoft.VisualStudio.Workload.VCTools --includeRecommended"
   ```

3. **Rust** through rustup, from https://rustup.rs or with
   `winget install -e --id Rustlang.Rustup`. Keep the default MSVC toolchain
   (`x86_64-pc-windows-msvc`). If Rust was installed before with another toolchain, run
   `rustup default stable-msvc`.
4. Close and reopen the terminal so that `cargo` is on the `PATH`, then check:

   ```powershell
   rustc --version
   cargo --version
   ```

The minimum Rust version is in `src-tauri/Cargo.toml` (`rust-version`). Setup for macOS and Linux
is in the [Tauri prerequisites](https://v2.tauri.app/start/prerequisites/).

### Run

Run these in `frontend/fortune-app`, after `npm ci`.

| Command                                                      | What it does                                                                              |
| ------------------------------------------------------------ | ----------------------------------------------------------------------------------------- |
| `npm run tauri dev`                                          | Starts `npm start` and opens the app in a desktop window that reloads on change           |
| `npm run tauri build -- --no-bundle`                         | Builds `src-tauri/target/release/fortune.exe` (no installer), with the CSP enforced       |
| `cargo fmt --check` (in `src-tauri`)                         | Checks Rust formatting (`cargo fmt` fixes it)                                             |
| `cargo clippy --all-targets -- -D warnings` (in `src-tauri`) | Runs clippy with warnings as errors, including the size limits in `src-tauri/clippy.toml` |

The first `npm run tauri dev` compiles every Rust dependency and takes several minutes. Later runs
take seconds. Installers for Windows, macOS and Android are built by the release workflow, not here.

Each CI run on a pull request also uploads `fortune.exe` as the `fortune-windows-exe` artifact for
seven days, so a build can be tried without setting up Rust.

## Translations

The Thai and English texts are in `src/assets/i18n/th.json` and `src/assets/i18n/en.json`. Every
user-facing text needs a key in both files. Thai is the default language.
