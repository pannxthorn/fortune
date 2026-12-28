# 5. Cost & Hosting

**Target: USD 0 a month.** Everything below is free. Free-tier terms change over time, so check them
again before deploying.

## Running cost

| Item | Choice | Cost |
|---|---|---|
| API + Worker + PostgreSQL | Oracle Cloud **Always Free** VM, Docker Compose | Free |
| HTTPS | Caddy with an automatic Let's Encrypt certificate | Free |
| Domain | Free DuckDNS subdomain, which gives the app and the Stripe and LINE webhooks one stable HTTPS address. The bare IP is not used. | Free |
| Payments | Stripe **test mode** | Free |
| LINE notifications | LINE Official Account, free plan (limited monthly quota, enough for a demo) | Free |
| In-app notifications | Local notifications scheduled on the device (mobile), or shown while the app is open (desktop) | Free |
| CI/CD | GitHub Actions on a public repository | Free |
| Distribution | GitHub Releases (Windows, macOS, Android APK). The macOS build runs on GitHub Actions and has not been tested on a real machine. | Free |

### Why not a free tier that sleeps?

Platforms such as Render's free plan put the service to sleep when it is idle. That would stop
Quartz.NET, so the 06:00 notification would never be sent. The worker needs a machine that is
always on.

**Alternative database:** a managed PostgreSQL free tier (Neon or Supabase) works if a database
container on the VM is not wanted.

## Costs we deliberately avoid

| Item | Cost | Decision |
|---|---|---|
| Apple Developer Program | USD 99 a year | Skip. iOS is not part of the MVP. |
| Google Play Console | USD 25 one-time | Optional. Distribute the APK directly. |
| Azure Blob Storage | Pay per use | Not needed. Static assets are bundled with the app. |
| Store in-app purchase fees | 15–30 % | Not applicable. No real sales. |

## Licence watch list

These libraries changed to commercial or restricted licences, or have paid tiers.
The project avoids them or stays within the free terms.

| Library | Licence situation | What we use instead |
|---|---|---|
| MediatR (v13+) | Commercial. A free community licence key is available. | Mediator (MIT) |
| AutoMapper (recent versions) | Commercial | Mapperly (Apache 2.0) |
| FluentAssertions (v8+) | Commercial | Shouldly or AwesomeAssertions |
| Syncfusion | Community licence with conditions | Angular Material (MIT) |
| PrimeNG | Announced that its next major version will not be open source | Angular Material (MIT) |
| SixLabors ImageSharp | Split licence (depends on revenue) | Not needed |
| Hangfire Pro | Paid (the core is free) | Quartz.NET (Apache 2.0) |

All libraries in the [tech stack](02-architecture.md#tech-stack) are open source and free to use.
