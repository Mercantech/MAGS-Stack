# MAGS-Stack arkitektur

## Formål

Genbrugelig **.NET 10 + Aspire** skabelon til MAGS-projekter. Ikke et færdigt produkt — en startstruktur der fork'es og omdøbes.

## Projekter

```
src/
├── MAGS.Stack.AppHost/        # Aspire orchestrator (kun lokal dev)
├── MAGS.Stack.ServiceDefaults/ # OTel, /alive, HttpClient resilience, service discovery
├── MAGS.Stack.Api/            # Web API + EF Core + PostgreSQL
├── MAGS.Stack.Web/            # Blazor host (Server + WASM bootstrap)
└── MAGS.Stack.Web.Client/     # Blazor WASM-komponenter (Interactive Auto)
tests/
└── MAGS.Stack.Tests/          # xUnit unit + integration
```

## Runtime-miljøer

| Miljø | Orkestrering | Postgres | Routing |
|-------|--------------|----------|---------|
| Lokal (inner-loop) | `aspire run` / AppHost | Aspire-container + volume | Aspire dashboard |
| Lokal (Compose) | `docker compose` + `docker-compose.local.yml` | `postgres:16-alpine` | localhost-porte |
| Prod (Dokploy) | `docker compose up` | `postgres:16-alpine` (kun `internal`) | Traefik via `dokploy-network` |

## Hybrid Docker-strategi

- **Aspire** = kilde til sandhed for lokal udvikling og service wiring
- **Håndskrevet `docker-compose.yml`** = prod/Dokploy (UptimeDaddy-mønster)
- **`aspire publish` bruges ikke** til prod i denne skabelon

## Dataflow (prod)

```
Browser → Traefik → magsstack-web (Blazor)
                         ↓ server-side HttpClient
                    magsstack-api (Web API)
                         ↓ EF Core
                    postgres (internal)
```

## Nøglefiler

- AppHost: `src/MAGS.Stack.AppHost/AppHost.cs`
- API entry: `src/MAGS.Stack.Api/Program.cs`
- Web entry: `src/MAGS.Stack.Web/Program.cs`
- Compose prod: `docker-compose.yml`
- Compose lokal: `docker-compose.local.yml`
- Env-skabelon: `.env.example`
