# MAGS-Stack udviklingsguide

## Kommandoer

```bash
# Lokal dev (anbefalet)
aspire run

# Build & test
dotnet build MAGS.Stack.sln -c Release
dotnet test MAGS.Stack.sln -c Release

# Lokal Docker
docker compose -f docker-compose.yml -f docker-compose.local.yml up --build

# EF-migration (fra Api-mappen)
dotnet ef migrations add <Navn> --project src/MAGS.Stack.Api
dotnet ef database update --project src/MAGS.Stack.Api
```

## Tilføj ny API-feature

1. Entity i `src/MAGS.Stack.Api/Models/`
2. `DbSet` + konfiguration i `Data/AppDbContext.cs`
3. Migration: `dotnet ef migrations add ...`
4. Controller i `Controllers/`
5. Unit test i `tests/MAGS.Stack.Tests/`
6. Evt. integration test med `WebApplicationFactory<Program>`

## Tilføj ny Blazor-side

| Render mode | Placering |
|-------------|-----------|
| Statisk / SSR | `src/MAGS.Stack.Web/Components/Pages/` |
| Interactive Auto | `src/MAGS.Stack.Web.Client/Pages/` med `@rendermode InteractiveAuto` |

- NavLink i `Components/Layout/NavMenu.razor`
- API-kald: typed `HttpClient` (se `WeatherApiClient.cs`)
- Aspire dev: `https+http://api` via service discovery
- Docker/prod: `Api__BaseUrl=http://magsstack-api:8080`

## Tilføj Aspire-ressource

Rediger `src/MAGS.Stack.AppHost/AppHost.cs`:

```csharp
var resource = builder.AddPostgres("postgres").WithDataVolume();
var api = builder.AddProject<Projects.MAGS_Stack_Api>("api")
    .WithReference(magsstackDb)
    .WaitFor(postgres);
```

- Nye projekter: `ProjectReference` i AppHost `.csproj` først
- Health check: `WithHttpHealthCheck("/alive")`
- Web afhænger af API: `WithReference(api).WaitFor(api)`

## Docker / Dokploy-ændringer

Ved ændringer der påvirker deploy:

1. Opdater `docker-compose.yml` (Traefik-labels, env, netværk)
2. Opdater `docker-compose.local.yml` hvis host-porte ændres
3. Opdater `.env.example` med dokumentation
4. Verificér: `docker compose -f docker-compose.yml -f docker-compose.local.yml config`

**Mønster fra UptimeDaddy:**

- `internal` + `dokploy-network` (external)
- Postgres kun på `internal`
- Traefik-labels: `Host()`, `entrypoints=web`, `loadbalancer.server.port`
- ASP.NET env: `ConnectionStrings__*`, `CORS_ALLOWED_ORIGINS`, `Api__BaseUrl`

## Konventioner

- Pakkeversioner i `Directory.Packages.props` — ikke hardcode version i `.csproj`
- `ServiceDefaults` deles mellem Api og Web — udvid `Extensions.cs` for fælles cross-cutting
- `/alive` eksponeres altid (container healthchecks)
- Swagger kun i Development
- CORS via `CORS_ALLOWED_ORIGINS` env
- Connection strings tomme i `appsettings.json` — sættes via Aspire eller Docker env
- Minimér scope: følg eksisterende mønstre, ingen over-engineering

## Test

- **Unit:** InMemory EF + direkte controller/DbContext (se `WeatherForecastControllerTests.cs`)
- **Integration:** `WebApplicationFactory<Program>` med InMemory DB override (se `ApiIntegrationTests.cs`)
- CI kører `dotnet test` på push/PR til `main`

## Afgrænsninger (ikke i skabelon endnu)

- Mercantec Auth / JWT
- `aspire publish` til prod
- Redis, MQTT, background workers
