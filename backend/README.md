# Fortune backend

.NET 10 API and worker. The design is in [docs/02-architecture.md](../docs/02-architecture.md).

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) on Windows, with the WSL 2 backend
  (Docker Desktop installs WSL 2 if it is missing), or Docker Engine on Linux.
  Start Docker and wait until it is running before the steps below.
- Git

## Start PostgreSQL and create the schemas

From the repository root (PowerShell on Windows, any shell on Linux):

```powershell
docker compose -f compose.dev.yaml up -d --wait
cd backend
dotnet tool restore
dotnet restore Fortune.slnx
dotnet ef database update --project src/Fortune.Infrastructure --startup-project src/Fortune.Api
```

`dotnet restore` is needed on a fresh clone, otherwise `dotnet ef` fails with NETSDK1004.

`dotnet ef database update` also loads the reading texts from the content files (see below).

PostgreSQL listens on `127.0.0.1:5432` only, so other machines on the network cannot connect.
The password in `compose.dev.yaml` and `src/Fortune.Api/appsettings.Development.json` is a local
development default, not a real secret.

Stop PostgreSQL with `docker compose -f compose.dev.yaml down`. Add `-v` to delete its data as well.

If PostgreSQL is already installed on Windows, port 5432 is taken. Stop the `postgresql-x64-*` service in
Services, or change the port in `compose.dev.yaml` (the `5432` before the last colon) and in
`appsettings.Development.json`.

## Run the API

PostgreSQL must be running and the schemas created (see above).

```powershell
cd backend
dotnet run --project src/Fortune.Api
```

The API listens on `http://localhost:5299`. In Development, the Scalar UI is at
<http://localhost:5299/scalar> and the OpenAPI document at <http://localhost:5299/openapi/v1.json>.
Rate limits are in the `RateLimiting` section of `src/Fortune.Api/appsettings.json`.

### Try a tarot draw

No sign-in is needed. In PowerShell, with the API running:

```powershell
$body = '{ "spread": "three_cards" }'
Invoke-RestMethod -Method Post -Uri http://localhost:5299/api/divination/tarot/draws `
  -ContentType 'application/json' -Headers @{ 'Accept-Language' = 'th' } -Body $body |
  ConvertTo-Json -Depth 3
```

Use `one_card` for a single card. Each reading comes in Thai and English (`text.th` and `text.en`),
whatever `Accept-Language` says. On Linux:

```bash
curl -s -X POST http://localhost:5299/api/divination/tarot/draws \
  -H 'Content-Type: application/json' -H 'Accept-Language: en' -d '{ "spread": "one_card" }'
```

You can also send it from the Scalar UI. The request and answer are described in
[docs/02-architecture.md](../docs/02-architecture.md#tarot-draw).

## Run the tests

Docker must be running. The integration tests start their own PostgreSQL container with Testcontainers
and do not use the one above.

```powershell
cd backend
dotnet test --solution Fortune.slnx
```

## Change the reading texts

Reading texts are JSON files in the repository, such as
`src/Fortune.Infrastructure/Divination/Tarot/Content/major-arcana.json`. After you edit one, run
`dotnet ef database update` again (as above). It adds, updates and removes rows until the tables match
the files, even when there is no new migration. If a text is missing Thai or English, or a card code is
wrong, it stops and lists the problems.

## Add a migration

```powershell
cd backend
dotnet ef migrations add <Name> --project src/Fortune.Infrastructure --startup-project src/Fortune.Api --output-dir Persistence/Migrations
```
