# football-data

ASP.NET Core MVC application (`.NET 10`) that consumes API-Football v3, stores data locally in SQLite via EF Core migrations, and exposes local JSON endpoints.

## Features

- MVC + Razor web UI for:
  - syncing leagues from API-Football into local DB
  - syncing standings for selected league and season
  - syncing fixtures for selected league and season
- Display pages backed only by local SQLite data:
  - standings by league + season
  - fixtures by league + season
- Local REST API endpoints backed only by local DB:
  - `GET /api/standings?league={leagueApiId}&season={2024|2025}`
  - `GET /api/fixtures?league={leagueApiId}&season={2024|2025}`
- Supported seasons:
  - `2024/2025` mapped to API season `2024`
  - `2025/2026` mapped to API season `2025`
- Incremental merge sync strategy (upsert):
  - insert new rows
  - update existing rows
  - do not hard-delete old rows
- League-season sync metadata:
  - `LastStandingsSyncUtc`
  - `LastFixturesSyncUtc`

## Security

API key is not hardcoded. Configure it through secure configuration:

- Development: User Secrets
- Production: environment variable or secret store

### Configure User Secrets (recommended for local development)

From repository root:

```powershell
dotnet user-secrets --project .\football-data\football-data.csproj set "ApiFootball:ApiKey" "<YOUR_API_KEY>"
```

Optional overrides:

```powershell
dotnet user-secrets --project .\football-data\football-data.csproj set "ApiFootball:BaseUrl" "https://v3.football.api-sports.io/"
dotnet user-secrets --project .\football-data\football-data.csproj set "ApiFootball:TimeoutSeconds" "30"
```

### Configure via Environment Variable

```powershell
$env:ApiFootball__ApiKey="<YOUR_API_KEY>"
```

## Run

```powershell
dotnet tool restore
dotnet restore .\football-data\football-data.csproj
dotnet dotnet-ef database update --project .\football-data\football-data.csproj --startup-project .\football-data\football-data.csproj
dotnet run --project .\football-data\football-data.csproj
```

Open:

- `https://localhost:xxxx/Sync`

## Migrations

Create a migration:

```powershell
dotnet tool restore
dotnet dotnet-ef migrations add <Name> --project .\football-data\football-data.csproj --startup-project .\football-data\football-data.csproj
```

Apply migrations:

```powershell
dotnet dotnet-ef database update --project .\football-data\football-data.csproj --startup-project .\football-data\football-data.csproj
```
