# 1. Product Concept

## Vision

Most fortune-telling apps cover a single tradition. **Fortune** brings many traditions together,
grouped by country, so users can explore Thai, Korean, Japanese and Western divination in one app,
in Thai or English.

## Why this project exists

This is a **portfolio project**. It is non-commercial and is built to show:

- Clean, testable domain logic (the divination algorithms)
- A layered .NET backend with background jobs, authentication and subscriptions
- One Angular codebase shipped to desktop and mobile through Tauri
- Engineering practice: tests, CI/CD, static analysis, documented decisions

## Divination systems

Systems fall into two groups. The group decides what input the user gives:

- **Draw:** random or chosen by the user. No personal data needed.
- **Birth data:** calculated from date of birth. Some systems also need the time of birth.

| Country | System | Group | Tier | Phase |
|---|---|---|---|---|
| Italy | Tarot | Draw | Free | MVP |
| Japan | Omikuji (おみくじ) | Draw | Free | MVP |
| Thailand | Lucky colour of the day (สีมงคล) | Birth data | Member | MVP |
| Thailand | Mahathaksa (มหาทักษา) | Birth data | Member | MVP |
| Korea | Saju (사주팔자), needs time of birth | Birth data | Member | MVP |
| Thailand | Phrommachat (ตำราพรหมชาติ) | Birth data | Member | Phase 2 |
| Thailand | Lek 7 Tua 9 Than (เลข 7 ตัว 9 ฐาน) | Birth data | Member | Phase 2 |
| Thailand | Set Phra Chom Klao (เศษพระจอมเกล้า) | TBD | Member | Phase 2, source text still to be confirmed |
| United States | Fortune cookie | Draw | Free | Phase 2 |

Notes:

- **Tarot** began in 15th-century Italy as a card game. Its use for divination developed later, mainly in France.
- **Fortune cookies** are associated with Chinese restaurants in the US and trace back to a Japanese
  cracker. Omikuji is the more authentic Japanese tradition, so it is in the MVP.

**Future ideas:** Chinese BaZi (八字), Kau Cim (เซียมซี), I Ching, Chinese zodiac, Korean
Tojeong Bigyeol (토정비결), Vedic astrology (Jyotish), Western zodiac, numerology.

## User tiers

| | Free (no account) | Member (paid subscription) |
|---|---|---|
| Systems | Draw systems only | All systems |
| Account | Not required | Sign-up + monthly or yearly subscription |
| Stored data | None | Birth date/time, reading history, subscription history |
| Daily notification | — | Lucky colour of the day |

Payments run in **Stripe test mode** (see [ADR 0011](adr/0011-stripe-test-mode-subscriptions.md)).

## Daily notification

The paid subscription only makes sense if members get something new every day.

- **What:** the lucky and unlucky colours for today, based on the member's birth weekday
- **When:** the same time for everyone, **06:00 Asia/Bangkok**
- **Channels:** set per member: in-app local notification, LINE, or both
- **Language:** follows the member's language setting (th / en)

Design details: [Background jobs](03-background-jobs.md).

## Content

- Readings come from **traditional texts**, not AI-generated text ([ADR 0012](adr/0012-readings-from-traditional-texts.md)).
- Content is stored as **data** (seed files and database tables with `th` and `en` columns), never hardcoded.
- Text is **rewritten in our own words** from public-domain sources, so it does not copy modern
  copyrighted books or translations.
- Every reading is labelled **"for entertainment purposes"**.

## Platforms

| Platform | Distribution |
|---|---|
| Windows, macOS | Installer on GitHub Releases |
| Android | APK on GitHub Releases |
| iOS | Runs on a personal device via Xcode. Shown in the demo video (no paid Apple Developer account) |

## MVP scope

| Area | Included |
|---|---|
| Free systems | Tarot, Omikuji |
| Member systems | Lucky colour, Mahathaksa, Saju |
| Accounts | Sign-up, sign-in, refresh tokens, profile with birth data |
| Subscriptions | Monthly/yearly plans, Stripe Checkout, webhooks, renew/cancel/expire |
| Notifications | Daily lucky colour: local notification + LINE |
| i18n | Thai and English throughout the app and notifications |
| Quality | Unit and integration tests, CI, static analysis, demo video |

## Out of scope

- Real payments or app-store distribution
- AI-generated interpretations
- Web version (the code can be reused later, see [ADR 0003](adr/0003-tauri-for-desktop-and-mobile.md))

## Open questions

- Source text and rules for **Set Phra Chom Klao (เศษพระจอมเกล้า)**
- Display prices for the monthly and yearly plans (test mode only)
- Any daily limit on free draws
