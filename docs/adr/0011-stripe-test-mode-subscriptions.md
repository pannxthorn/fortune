# ADR 0011 — Monthly/yearly subscriptions in Stripe test mode

**Status:** Accepted · 2026-12 (revised 2026-12-28)

## Context
Paid membership unlocks all divination systems and the daily notification. This is a portfolio
project, so no real money should be taken, but the subscription flow should be real.

## Decision
- **Monthly (THB 59) and yearly (THB 590)** subscription plans, using Stripe Billing in **test mode**
- A failed renewal keeps access for a **7-day grace period**, then the subscription expires
- A checkout that is never completed moves from `Pending` to `Expired` (`checkout.session.expired`)
- The app opens Stripe Checkout in the system browser and returns through a deep link
- The **webhook** is the only source of truth for subscription state. Signatures are verified and
  each event is processed exactly once (event IDs are stored).

## Consequences

**Positive**

- Shows a production-style payment integration: checkout, webhooks, renewals, failed payments, cancellation
- No business registration, tax or refund handling needed
- No app-store fees, because nothing is sold through a store

**Negative**

- Test-mode cards only. The README explains how to try it with Stripe test card numbers.

## Alternatives considered
- **Pay per reading or credits:** simpler, but does not fit a daily-notification product
- **App-store in-app purchase:** needs paid developer accounts, and stores take 15–30 %
