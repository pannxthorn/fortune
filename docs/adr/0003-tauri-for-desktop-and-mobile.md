# ADR 0003 — Tauri 2 + Angular for desktop and mobile

**Status:** Accepted · 2026-12 (revised 2026-12-28)

## Context
The app must install on Windows, macOS and Android. I want one UI codebase.
There is no Mac available to build or test iOS.
My earlier projects use Blazor Server.

## Decision
Build the UI in **Angular**, and package it with **Tauri 2** for Windows, macOS and Android.
Rust is used only for OS integration: local notifications, secure token storage and deep links.

- **iOS is not part of the MVP** or the demo.
- The **macOS** installer is built on GitHub Actions and has not been tested on a real machine.
- **Local notifications** are scheduled on the device only on mobile, with 7 days of messages loaded
  ahead. The desktop notification plugin shows a notification immediately and cannot schedule one, so
  on desktop the day's message is shown while the app is open.
- Every pull request runs `cargo fmt`, `cargo clippy` and a release build of the desktop app on a
  Windows runner, so a change that breaks the Windows build cannot be merged. A CI build is not the
  same as opening the app: running it on a real Windows machine stays a manual check.
- The webview has a strict content security policy from the start (see
  [Architecture](../02-architecture.md#frontend)), so later PRs open only the addresses they need.
- The API allows cross-origin calls only from the origins Tauri serves the app from:
  `http://tauri.localhost` (Windows, Android) and `tauri://localhost` (macOS, Linux), plus the
  Angular dev server `http://localhost:4200` in Development
  ([Architecture: CORS](../02-architecture.md#cors)).

## Consequences

**Positive**

- One codebase for three platforms, and Rust experience to show
- Small installers compared with Electron
- The Angular code can later be deployed as a web app as well
- No real sales, so app-store in-app purchase rules do not apply

**Negative**

- The Tauri mobile plugin ecosystem is younger. Remote push is avoided: daily notifications
  use local scheduling and LINE instead.
- Desktop users only see the in-app daily message while the app is open; LINE covers the rest
- iOS is left out, although the same code could target it later with a Mac and an Apple Developer account
- The macOS build is not verified on real hardware

## Alternatives considered
- **Blazor Server** (used in both earlier projects): needs a constant SignalR connection, does not
  work offline, and is a poor fit for a packaged mobile app.
- **Capacitor:** strong on mobile, but has no desktop target.
- **.NET MAUI:** would mean leaving Angular, and it is weaker on macOS and Linux desktop.
