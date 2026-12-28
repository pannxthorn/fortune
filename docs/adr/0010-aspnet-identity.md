# ADR 0010 — ASP.NET Core Identity instead of custom auth

**Status:** Accepted · 2026-12 (revised 2026-12-28)

## Context
MII-NII-ERP has hand-written user management with BCrypt and JWT. This app adds paid members, and
they need lockout and, later, password reset and LINE or Google sign-in. The free stack has no email
service, and the daily notification needs each member's LINE user ID.

## Decision
Use **ASP.NET Core Identity** for users and credentials. Issue short-lived **JWT access tokens** and
rotating **refresh tokens**. On the device, store tokens in OS secure storage through Tauri.

- **Not in the MVP:** email confirmation, password reset and LINE sign-in.
- **LINE account linking** is not a sign-in. The app shows a short-lived, single-use code, the member
  types it in the chat with the Fortune LINE Official Account, and the LINE webhook stores the
  member's LINE user ID.

## Consequences

**Positive**

- Password hashing and lockout come built in. Email confirmation, password reset and external logins
  are built in too, so they can be turned on after the MVP without new security code.
- Less security-critical code to write and maintain myself
- Mobile users stay signed in through refresh tokens

**Negative**

- Identity's default schema has to be adapted to the project's naming conventions
- A member who forgets their password cannot recover the account in the MVP

## Alternatives considered
- **Custom user table + BCrypt** (MII-NII-ERP): every security feature has to be built by hand
- **Duende IdentityServer:** commercial licence, and more than this app needs
