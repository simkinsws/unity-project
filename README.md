# Project Eclipse

Project Eclipse is a production-quality, cross-platform online strategy MMO targeting **Android, iOS, and PC**. This repository contains the full monorepo: the Unity 6 game client, the ASP.NET Core 9 microservice backend, supporting web tools, and the infrastructure/CI configuration.

> **Sprint 001 — Foundation.** This sprint establishes the repository structure, the backend solution skeleton (all services compile), Unity client scaffolding, Docker Compose for local infrastructure, web-tool scaffolds, and CI/CD. No gameplay, UI, networking, or game mechanics are implemented yet — undefined areas are marked with `TODO` comments explaining what a later sprint must define.

## Tech Stack

| Layer | Technology |
| --- | --- |
| Client | Unity 6 LTS, URP, C#, Addressables, Input System, TextMeshPro |
| Backend | ASP.NET Core 9, C#, Entity Framework Core, PostgreSQL, Redis, SignalR |
| Auth & Security | JWT Bearer authentication, BCrypt password hashing |
| Observability | Serilog, OpenTelemetry (tracing + metrics), Swagger / OpenAPI |
| Messaging | MassTransit (broker selection TODO) |
| Gateway | YARP reverse proxy |
| Infrastructure | Docker, Docker Compose |
| Web Tools | React, TypeScript, Vite |
| CI/CD | GitHub Actions |

## Prerequisites

- **Unity 6 LTS** (`6000.0.23f1` or newer) — for the game client under `client/`
- **.NET 9 SDK** — for the backend under `backend/`
- **Docker Desktop** — to run PostgreSQL, Redis, and the services locally
- **Node.js 20+** — for the web tools under `tools/`
- **PostgreSQL client** (`psql`) — optional, for inspecting the database

## Quick Start

```bash
# 1. Clone
git clone https://github.com/simkinsws/unity-project.git
cd unity-project

# 2. Start local infrastructure + backend services
cp docker/.env.example docker/.env
docker compose -f docker/docker-compose.yml up --build

# 3. Open the Unity client
#    Open the `client/` folder with Unity Hub using Unity 6 LTS.
#    Unity will initialize the Library/ and regenerate lock files on first open.

# 4. (Optional) Run a single backend service without Docker
dotnet run --project backend/src/Gateway/ProjectEclipse.Gateway.csproj
```

Each service exposes Swagger UI at `/swagger` and a liveness probe at `/health` when run in Development.

## Repository Structure

```
unity-project/
├── backend/            ASP.NET Core 9 solution (shared libraries + 16 microservices + tests)
│   ├── shared/         Cross-cutting libraries (Core, Domain, Contracts, Infrastructure, ...)
│   ├── src/            Microservice Web API projects
│   └── tests/          xUnit test projects
├── client/             Unity 6 LTS game client (URP, Addressables, Input System)
├── tools/              React + TypeScript + Vite web tools (AdminPortal, LiveOpsPortal)
├── docker/             Dockerfiles + Docker Compose for local development
├── database/           SQL migrations and seed data
├── docs/               Design documents and specifications
└── .github/workflows/  CI/CD pipelines
```

## Documentation

- [CONTRIBUTING.md](CONTRIBUTING.md) — branch naming, commit format, PR process, and code style.
- [DEVELOPMENT.md](DEVELOPMENT.md) — full developer environment setup for Windows and macOS.

## License

Distributed under the [MIT License](LICENSE).
