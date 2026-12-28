# ADR 0010 — ASP.NET Core Identity instead of custom auth

**Status:** Accepted · 2026-12

## Context
MII-NII-ERP has hand-written user management with BCrypt and JWT. This app adds paid members, and
they need password reset, lockout and, later, LINE or Google sign-in.

## Decision
Use **ASP.NET Core Identity** for users and credentials. Issue short-lived **JWT access tokens** and
rotating **refresh tokens**. On the device, store tokens in OS secure storage through Tauri.

## Consequences

**Positive**

- Password hashing, lockout, email confirmation and external logins come built in
- Less security-critical code to write and maintain myself
- Mobile users stay signed in through refresh tokens

**Negative**

- Identity's default schema has to be adapted to the project's naming conventions

## Alternatives considered
- **Custom user table + BCrypt** (MII-NII-ERP): every security feature has to be built by hand
- **Duende IdentityServer:** commercial licence, and more than this app needs
