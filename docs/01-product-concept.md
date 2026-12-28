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

- **Draw:** the server draws at random. No personal data needed.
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

## System rules (MVP)

### Tarot

- The deck has **78 cards**: 22 Major Arcana and 56 Minor Arcana (Wands, Cups, Swords, Pentacles,
  each Ace to Ten, then Page, Knight, Queen, King). Names and Major Arcana numbers follow Waite's
  *The Pictorial Key to the Tarot*, so Strength is 8 and Justice is 11.
- Two spreads: **one card**, and **three cards** (past, present, future).
- The user chooses the cards from the **whole deck lying face down**: one card, or three cards, which
  become past, present and future in the order they were pressed. Pressing a chosen card again
  cancels it, and the later choices move up.
- The cards are face down, so a choice only says which places in the spread are filled and in what
  order. When the user asks for the reading, the **server decides at random which card each chosen
  card is**: the first reading belongs to the first card pressed. A card never appears twice in one
  draw, and each card has a 50 % chance of being reversed.
- Until the Minor Arcana readings are written, draws use only the **22 Major Arcana**.
- The app calls the server once, when the cards are opened. A failed call keeps the chosen cards, so
  the user can try again without choosing again.
- A draw is random, but the same drawn cards always give the same text
  (see [ADR 0012](adr/0012-readings-from-traditional-texts.md)).

### Birth weekday (Thai systems)

Mahathaksa and the lucky colour use the **birth weekday**, which has **eight** types:
Sunday to Saturday, plus **Wednesday night (Rahu, ราหู)** as a separate type.

- A Thai day starts at **06:00**, so a birth before 06:00 counts as the previous day.
- **Wednesday night** runs from **18:00 on Wednesday to before 06:00 on Thursday**. A birth on
  Thursday before 06:00 is therefore Wednesday night, not Thursday.
- If the birth time is unknown, the birth weekday is the weekday of the calendar date as given, with no
  06:00 adjustment. A Wednesday birth counts as **Wednesday daytime**. The app tells the user that
  their birth weekday was set this way.
- These rules apply to the Thai systems only. Saju has its own day boundary (below).

### Lucky colour of the day

- **Lucky colour:** the colour for today's weekday, from Sunthorn Phu's poem
  **Sawatdi Raksa (สวัสดิรักษาคำกลอน)**. It is the same for every member on a given day.
- **Colour to avoid:** the **kalakini (กาลกิณี)** colour of the member's birth weekday, from Mahathaksa.
- **If the two are the same colour,** the app recommends the colour of the birth weekday's
  **Sri (ศรี)** position instead of the lucky colour.
- The colour tables must be taken from the actual texts, checked before the lucky-colour backend is
  built. They are never written from memory.

### Saju

- The profile stores the **time zone of the birth place**.
- Birth time is used as clock time, with **no solar time correction**.
- The **year pillar** changes at **Ipchun (입춘)**, not on 1 January or the lunar new year.
- The **month pillar** changes at each of the **12 jeolgi (절기)** solar terms, not on day 1 of the month.
- A new **day** starts at **00:00**. This applies to Saju only; the Thai systems use 06:00.
- If the birth time is unknown, the app shows **three pillars** (year, month, day) and no hour pillar.
- Tests compare results with a reliable **manseryeok (만세력)** calendar.

## User tiers

| | Free (no account) | Signed up, no active subscription | Member (paid subscription) |
|---|---|---|---|
| Systems | Draw systems only | Draw systems only | All systems |
| Account | Not required | Sign-up | Sign-up + monthly or yearly subscription |
| Stored data | None | Profile and past reading history stay visible | Birth date/time, reading history, subscription history |
| Daily notification | None | None | Lucky colour of the day |

A user whose subscription is unpaid or has expired has the same access as a free user, but can still
see their profile and past history.

Free draws have **no daily limit**. Only rate limiting protects the API from rapid repeated calls.

Payments run in **Stripe test mode** (see [ADR 0011](adr/0011-stripe-test-mode-subscriptions.md)).

| Plan | Price (test mode) |
|---|---|
| Monthly | THB 59 |
| Yearly | THB 590 |

A failed renewal has a **7-day grace period** before the subscription expires.

## Daily notification

The paid subscription only makes sense if members get something new every day.

- **What:** today's lucky colour, and the colour the member should avoid
  (see [Lucky colour of the day](#lucky-colour-of-the-day))
- **When:** the same time for everyone, **06:00 Asia/Bangkok**
- **Channels:** set per member: in-app local notification, LINE, or both
  - **In-app:** scheduled on the device on mobile, with 7 days of messages loaded ahead.
    On desktop, the message is shown while the app is open.
  - **LINE:** the member links their LINE account by typing a one-time code from the app into the
    chat with the Fortune LINE Official Account. There is no LINE sign-in in the MVP.
- **Language:** follows the member's language setting (th / en)

Design details: [Background jobs](03-background-jobs.md).

## Content

- The app **does not generate readings with AI at runtime**. Readings come from stored content
  ([ADR 0012](adr/0012-readings-from-traditional-texts.md)).
- The content is **drafted with AI help** from **named public-domain texts**, and the project owner
  reviews every piece before it is merged.
- **Tarot's** main source is A. E. Waite, *The Pictorial Key to the Tarot*. Every other system names
  its source text before its work starts.
- Content is stored as **data** (seed files and database tables with `th` and `en` columns), never hardcoded.
- Text is **rewritten in our own words** from public-domain sources, so it does not copy modern
  copyrighted books or translations.
- **Tarot readings** follow Waite's divinatory meanings in *The Pictorial Key to the Tarot*, Part III,
  section 3, upright and reversed. Each reading is two or three sentences and:
  - keeps Waite's main meanings, including his second readings ("another account says ..."), and
    words harsh ones such as sickness, ruin or death as cautions, not predictions;
  - leaves out Waite's references to the Querent's gender ("if male", "for a maid"), so every reading
    fits every user;
  - does not repeat the card's name or orientation, which the app shows next to the text;
  - stands on its own. A reversed reading never points back to the upright one ("the same, but milder"),
    because the user sees only the text of the card they drew.
- **Tarot card art** comes from scans of the public-domain **1909** deck, with the source credited.
  The 1971 U.S. Games Systems edition is never used, and the app does not use the name "Rider-Waite".
- Every reading is labelled **"for entertainment purposes"**.

## Platforms

| Platform | Distribution |
|---|---|
| Windows | Installer on GitHub Releases |
| macOS | Installer on GitHub Releases, built on GitHub Actions. Not tested on a real machine. |
| Android | APK on GitHub Releases |

iOS is not part of the MVP: building and running it needs a Mac.

## MVP scope

| Area | Included |
|---|---|
| Free systems | Tarot, Omikuji |
| Member systems | Lucky colour, Mahathaksa, Saju |
| Accounts | Sign-up, sign-in, refresh tokens, profile with birth data, LINE account linking |
| Subscriptions | Monthly/yearly plans, Stripe Checkout, webhooks, renew/cancel/expire |
| Notifications | Daily lucky colour: local notification + LINE |
| i18n | Thai and English throughout the app and notifications |
| Quality | Unit and integration tests, CI, static analysis, demo video (Windows and Android) |

## Out of scope

- Real payments or app-store distribution
- AI-generated interpretations at runtime
- iOS (no Mac to build or test on)
- Email confirmation and password reset (no email service in the free stack)
- LINE sign-in (LINE is used for notifications only, linked by a one-time code)
- Web version (the code can be reused later, see [ADR 0003](adr/0003-tauri-for-desktop-and-mobile.md))

## Open questions

- Source text and rules for **Set Phra Chom Klao (เศษพระจอมเกล้า)**
