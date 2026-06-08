# AI Sprint Manager

A production-grade engineering management platform where admins enter high-level requirements, AI decomposes them into tickets, and a deterministic engine assigns work based on skills, capacity, and seniority.

## Architecture

Clean Architecture with four layers:

```
src/
  AiSprintManager.Domain          — entities, enums (no dependencies)
  AiSprintManager.Application     — CQRS, MediatR, validators, assignment engine
  AiSprintManager.Infrastructure  — EF Core, JWT, Redis, Gemini/mock AI, seeding
  AiSprintManager.Api             — controllers, middleware, auth, versioning
tests/
  AiSprintManager.UnitTests
  AiSprintManager.IntegrationTests
```

**Key design decisions:**
- CQRS + MediatR with FluentValidation pipeline behaviors
- Deterministic assignment engine (50% skill / 30% capacity / 20% band level)
- `IAiPlanningService` abstraction — real Gemini client when `GEMINI_API_KEY` is set, offline mock otherwise
- JWT access + refresh tokens with role-based authorization (`Admin`, `TeamMember`)
- API versioning at `/api/v1`

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (for PostgreSQL, Redis, and containerized API)
- Optional: `GEMINI_API_KEY` for real AI breakdown

## Quick Start (Docker)

```bash
cd backend
cp .env.example .env   # edit secrets if needed
docker compose up --build
```

API available at `http://localhost:5001`

- OpenAPI spec (dev): `http://localhost:5001/openapi/v1.json`
- Health check: `http://localhost:5001/health`

On first startup the API auto-migrates the database and seeds sample data.

## Local Development (without Docker for API)

Start infrastructure only:

```bash
docker compose up postgres redis -d
```

Configure secrets (required — they are not stored in `appsettings.json`):

```bash
cd backend
cp .env.example .env   # adjust POSTGRES_CONNECTION / REDIS_CONNECTION if needed
```

Run the API:

```bash
cd src/AiSprintManager.Api
dotnet run
```

API runs at `https://localhost:7xxx` (see `launchSettings.json`). In Development, the API loads `backend/.env` automatically.

### Apply migrations manually

```bash
export PATH="$PATH:$HOME/.dotnet/tools"
dotnet ef database update \
  --project src/AiSprintManager.Infrastructure \
  --startup-project src/AiSprintManager.Api
```

## Seeded Credentials

| Role        | Email                  | Password     |
|-------------|------------------------|--------------|
| Admin       | admin@aisprint.local   | Admin123!    |
| Team Member | alice@aisprint.local   | Member123!   |
| Team Member | bob@aisprint.local     | Member123!   |
| Team Member | carol@aisprint.local   | Member123!   |

## Authentication

```bash
# Login
curl -s -X POST http://localhost:5001/api/v1/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@aisprint.local","password":"Admin123!"}' | jq

# Use the accessToken in subsequent requests
export TOKEN="<accessToken>"
curl -s http://localhost:5001/api/v1/projects \
  -H "Authorization: Bearer $TOKEN" | jq
```

## API Overview

| Area            | Endpoint                                      | Auth   |
|-----------------|-----------------------------------------------|--------|
| Auth            | `POST /api/v1/auth/login`                     | Public |
| Projects        | `GET/POST /api/v1/projects`                   | Admin* |
| Requirements    | `POST /api/v1/requirements`                   | Admin  |
| AI Breakdown    | `POST /api/v1/requirements/{id}/generate-tickets` | Admin |
| Tickets         | `GET/PATCH /api/v1/tickets`                   | Auth   |
| Auto-Assign     | `POST /api/v1/tickets/{id}/auto-assign`       | Admin  |
| Sprints         | `GET/POST /api/v1/sprints`                    | Admin* |
| Sprint Board    | `GET /api/v1/sprints/{id}/board`            | Auth   |
| Workload        | `GET /api/v1/dashboard/workload`              | Admin  |
| Notifications   | `GET /api/v1/notifications`                   | Auth   |

\* GET endpoints available to all authenticated users; POST requires Admin.

## AI Planning

When `Gemini:ApiKey` is empty (default), the app uses `MockPlanningService` which returns deterministic tickets for authentication-related requirements. Set `GEMINI_API_KEY` in `.env` to enable the real Gemini client.

## Assignment Engine

Pure, deterministic scoring — no AI:

```
Score = 0.50 × SkillMatch + 0.30 × AvailableCapacity + 0.20 × BandLevel
```

- **SkillMatch**: required skills weighted by proficiency (Expert > Beginner)
- **AvailableCapacity**: remaining sprint capacity as a fraction of total
- **BandLevel**: seniority normalized (Junior → Principal)

Candidates who cannot fit the ticket's story points are marked ineligible; the engine falls back to the best overall scorer when everyone is overloaded.

## Running Tests

```bash
# Unit tests (no Docker required)
dotnet test tests/AiSprintManager.UnitTests

# Integration tests (requires Docker for Testcontainers)
dotnet test tests/AiSprintManager.IntegrationTests

# All tests
dotnet test
```

## Configuration

Secrets and connection strings are **not** committed in `appsettings.json`. Set them via environment variables or `backend/.env` (Development only).

| Env variable (shorthand) | ASP.NET Core key | Description |
|--------------------------|------------------|-------------|
| `POSTGRES_CONNECTION` | `ConnectionStrings:DefaultConnection` | PostgreSQL connection string |
| `REDIS_CONNECTION` | `ConnectionStrings:Redis` | Redis connection string |
| `JWT_SECRET` | `Jwt:Secret` | JWT signing key (min 32 chars) |
| `GEMINI_API_KEY` | `Gemini:ApiKey` | Gemini API key (empty = mock) |

You can also set the ASP.NET Core keys directly (`ConnectionStrings__DefaultConnection`, `Jwt__Secret`, etc.). Non-secret settings (JWT issuer/audience, Gemini model URL, Serilog levels, CORS origins) remain in `appsettings*.json`.

## Error Response Format

All errors return a consistent envelope:

```json
{
  "success": false,
  "message": "Human-readable message",
  "errors": ["field-level details"]
}
```

## Project Status

- [x] Backend API (Clean Architecture, CQRS, JWT, EF Core, PostgreSQL, Redis)
- [x] AI requirement breakdown (Gemini + mock fallback)
- [x] Deterministic assignment engine with history
- [x] Sprint management, Kanban board API, workload dashboard
- [x] Ticket dependencies, comments, notifications, activity history
- [x] Unit + integration tests, Docker Compose
- [ ] Frontend (React + Vite + TanStack Query — planned next session)
