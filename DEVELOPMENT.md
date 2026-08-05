# Development Guide

This guide walks through setting up a local development environment for Project Eclipse on **Windows** and **macOS**.

## 1. Prerequisites Installation

| Tool | Version | Windows | macOS |
| --- | --- | --- | --- |
| .NET SDK | 9.0 | [Download](https://dotnet.microsoft.com/download/dotnet/9.0) or `winget install Microsoft.DotNet.SDK.9` | `brew install --cask dotnet-sdk` |
| Docker Desktop | latest | [Download](https://www.docker.com/products/docker-desktop/) | `brew install --cask docker` |
| Node.js | 20+ | `winget install OpenJS.NodeJS.LTS` | `brew install node@20` |
| Unity Hub + Unity 6 LTS | `6000.0.23f1` | [Unity Hub](https://unity.com/download) | [Unity Hub](https://unity.com/download) |
| PostgreSQL client | 16 | `winget install PostgreSQL.psql` | `brew install libpq` |

Verify:

```bash
dotnet --version   # 9.0.x
node --version     # v20+ (or newer LTS)
docker --version
```

## 2. Environment Setup

```bash
git clone https://github.com/simkinsws/unity-project.git
cd unity-project
cp docker/.env.example docker/.env   # then edit values as needed
```

The backend reads configuration from `appsettings.json` + `appsettings.Development.json`. Development connection strings default to the Docker Compose Postgres/Redis instances.

## 3. Running the Backend Locally

### Option A — everything in Docker (recommended)

```bash
docker compose -f docker/docker-compose.yml up --build
```

This starts PostgreSQL, Redis, and all microservices on the `eclipse-network`.

### Option B — infrastructure in Docker, service on the host

```bash
# Start only infra
docker compose -f docker/docker-compose.yml up postgres redis

# Run a service against it
dotnet run --project backend/src/AuthService/ProjectEclipse.AuthService.csproj
```

Set the environment explicitly if needed:

- Windows (PowerShell): `$env:ASPNETCORE_ENVIRONMENT = "Development"`
- macOS/Linux: `export ASPNETCORE_ENVIRONMENT=Development`

Build/test the whole solution:

```bash
cd backend
dotnet restore ProjectEclipse.sln
dotnet build ProjectEclipse.sln --configuration Release
dotnet test ProjectEclipse.sln --configuration Release
```

## 4. Running the Unity Client

1. Open **Unity Hub** → *Add* → select the `client/` folder.
2. Ensure the installed editor is **Unity 6 LTS (`6000.0.23f1`)**.
3. On first open Unity regenerates `Library/` and `Packages/packages-lock.json`.
4. Open the `Assets/Scenes/Bootstrap.unity` scene and press Play.

> The client currently only logs a bootstrap message. Networking and gameplay arrive in later sprints.

## 5. Running the Web Tools

```bash
cd tools/AdminPortal      # or tools/LiveOpsPortal
npm install
npm run dev               # local dev server
npm run build             # production build into dist/
```

## 6. Database Migrations

EF Core migrations live per service (added in a later sprint). General workflow:

```bash
# Add a migration for a service that owns a DbContext
dotnet ef migrations add <Name> \
  --project backend/src/<Service>/ProjectEclipse.<Service>.csproj

# Apply it
dotnet ef database update \
  --project backend/src/<Service>/ProjectEclipse.<Service>.csproj
```

Raw SQL migrations and seed data are tracked under `database/migrations/` and `database/seed/`.

## 7. Environment Variables Reference

See [`docker/.env.example`](docker/.env.example) for the authoritative list. Key variables:

| Variable | Description | Example (dev) |
| --- | --- | --- |
| `POSTGRES_DB` | Default database name | `eclipse` |
| `POSTGRES_USER` | Postgres username | `eclipse` |
| `POSTGRES_PASSWORD` | Postgres password | `eclipse_dev` |
| `POSTGRES_PORT` | Host port for Postgres | `5432` |
| `REDIS_PORT` | Host port for Redis | `6379` |
| `ASPNETCORE_ENVIRONMENT` | Runtime environment | `Development` |
| `JWT__SECRETKEY` | JWT signing secret | *(dev-only placeholder)* |
| `JWT__ISSUER` | JWT issuer | `ProjectEclipse` |
| `JWT__AUDIENCE` | JWT audience | `ProjectEclipse` |

> Never commit real secrets. `docker/.env` is git-ignored; only `.env.example` is tracked.
