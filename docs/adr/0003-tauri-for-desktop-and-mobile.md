# ADR 0003 — Tauri 2 + Angular for desktop and mobile

**Status:** Accepted · 2026-12

## Context
The app must install on Windows, macOS, Android and iOS. I want one UI codebase.
My earlier projects use Blazor Server.

## Decision
Build the UI in **Angular**, and package it with **Tauri 2** for all four platforms.
Rust is used only for OS integration: local notifications, secure token storage and deep links.

## Consequences

**Positive**

- One codebase for four platforms, and Rust experience to show
- Small installers compared with Electron
- The Angular code can later be deployed as a web app as well
- No real sales, so app-store in-app purchase rules do not apply

**Negative**

- The Tauri mobile plugin ecosystem is younger. Remote push is avoided: daily notifications
  use local scheduling and LINE instead.
- iOS distribution needs a paid Apple Developer account, so iOS is shown in a demo video

## Alternatives considered
- **Blazor Server** (used in both earlier projects): needs a constant SignalR connection, does not
  work offline, and is a poor fit for a packaged mobile app.
- **Capacitor:** strong on mobile, but has no desktop target.
- **.NET MAUI:** would mean leaving Angular, and it is weaker on macOS and Linux desktop.
