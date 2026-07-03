# Enterprise Operations Platform (EOP)

[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4)](https://dotnet.microsoft.com/)
[![Next.js](https://img.shields.io/badge/Next.js-16-black)](https://nextjs.org/)

**EOP** is an enterprise-grade operations platform for meetings, decisions, tasks, documents, workflows, notifications, analytics, and Microsoft 365 integration. It is built for multi-tenant organizations that need governed collaboration, auditability, and operational visibility in a single system.

---

## Table of Contents

- [Features](#features)
- [Technology Stack](#technology-stack)
- [Architecture](#architecture)
- [Modules](#modules)
- [Screenshots](#screenshots)
- [Prerequisites](#prerequisites)
- [Quick Start](#quick-start)
- [Docker](#docker)
- [Local Development](#local-development)
- [Testing](#testing)
- [Project Structure](#project-structure)
- [Configuration](#configuration)
- [Documentation](#documentation)
- [Contributing](#contributing)
- [Security](#security)
- [License](#license)

---

## Features

- **Multi-tenant identity** — JWT authentication, role-based permissions, tenant isolation, admin user management.
- **Meetings** — Scheduling, agendas, minutes, live sessions, calendar views, and action items.
- **Decisions** — Corporate decision lifecycle with approvals, review dates, and dashboards.
- **Tasks** — Assignment, Kanban board, department views, SLA/overdue tracking, and personal workload.
- **Documents** — Library, versioning, checkout, sharing, and storage abstraction.
- **Workflows** — Visual designer, approval queues, templates, simulator, and execution history.
- **Notifications** — Inbox, templates, preferences, real-time delivery via SignalR.
- **Analytics** — Executive, personal, and department dashboards with KPIs and scheduled reports.
- **Search** — Cross-module search with dashboards and history.
- **Microsoft 365** — Graph integration for Teams, Outlook, SharePoint, and OneDrive.
- **Background jobs** — Hangfire-based scheduling, retry queues, and operational dashboards.
- **Audit** — Structured audit logs for compliance and administration.

---

## Technology Stack

| Layer | Technologies |
|-------|----------------|
| **API** | ASP.NET Core 9, EF Core, PostgreSQL, Redis, SignalR, Hangfire, Serilog, MediatR, FluentValidation |
| **Web** | Next.js 16, React 19, TypeScript, TanStack Query, Zustand, Tailwind CSS, Radix UI |
| **Testing** | xUnit, FluentAssertions, Playwright |
| **Infrastructure** | Docker, Docker Compose, GitHub Actions |

---

## Architecture

EOP follows **Clean Architecture** with clear boundaries:

```
┌─────────────────────────────────────────────────────────┐
│  EOP.Api          HTTP, SignalR, middleware, auth       │
├─────────────────────────────────────────────────────────┤
│  EOP.Application  CQRS commands/queries, validators     │
├─────────────────────────────────────────────────────────┤
│  EOP.Domain       Entities, enums, domain rules         │
├─────────────────────────────────────────────────────────┤
│  EOP.Infrastructure  EF Core, services, integrations  │
└─────────────────────────────────────────────────────────┘
         ▲                          ▲
         │                          │
  EOP.BuildingBlocks          EOP.SharedKernel
  (cross-cutting)             (Result, errors)
```

**Patterns in use:**

- **CQRS** via MediatR (`Commands` / `Queries` with pipeline behaviors for logging, validation, and exception handling).
- **Repository + Unit of Work** through EF Core `ApplicationDbContext`.
- **Multi-tenancy** via tenant context middleware and query filters.
- **Permission-based authorization** enforced in API and reflected in the web UI.

---

## Modules

| Module | API area | Web routes | Docs |
|--------|----------|------------|------|
| Administration | `/api/admin` | `/admin/*` | — |
| Meetings | `/api/meetings` | `/meetings/*` | [docs/modules/meetings](docs/modules/meetings/README.md) |
| Decisions | `/api/decisions` | `/decisions/*` | [docs/modules/decisions](docs/modules/decisions/README.md) |
| Tasks | `/api/tasks` | `/tasks/*` | [docs/modules/tasks](docs/modules/tasks/README.md) |
| Documents | `/api/documents` | `/documents/*` | [docs/modules/documents](docs/modules/documents/README.md) |
| Workflows | `/api/workflows` | `/workflows/*` | [docs/modules/workflows](docs/modules/workflows/README.md) |
| Notifications | `/api/notifications` | `/notifications/*` | [docs/modules/notifications](docs/modules/notifications/README.md) |
| Analytics | `/api/analytics` | `/dashboard/*` | [docs/modules/analytics](docs/modules/analytics/README.md) |
| Search | `/api/search` | `/search/*` | [docs/modules/search](docs/modules/search/README.md) |
| Microsoft 365 | `/api/microsoft` | `/microsoft/*` | [docs/modules/microsoft](docs/modules/microsoft/README.md) |
| Background Jobs | `/api/jobs` | `/jobs/*` | [docs/modules/background-jobs](docs/modules/background-jobs/README.md) |

---

## Screenshots

> Placeholder paths — add real screenshots before the first public announcement.

| Screen | Preview |
|--------|---------|
| Dashboard | ![Executive dashboard](docs/assets/screenshots/dashboard-executive.png) |
| Meetings | ![Meetings list](docs/assets/screenshots/meetings-list.png) |
| Workflow designer | ![Workflow designer](docs/assets/screenshots/workflow-designer.png) |
| Admin users | ![Admin users](docs/assets/screenshots/admin-users.png) |

---

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- [Node.js 22+](https://nodejs.org/) and npm
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (recommended)
- PostgreSQL 16 and Redis 7 (if not using Docker)

**Default ports**

| Service | Port |
|---------|------|
| API | `5080` |
| Web | `3000` |
| PostgreSQL | `5433` |
| Redis | `6379` |

---

## Quick Start

```bash
# 1. Clone the repository
git clone https://github.com/your-org/eop.git
cd eop

# 2. Configure environment
cp .env.example .env
# Edit .env — set Jwt__SecretKey and Microsoft365__TokenEncryptionKey (min 32 chars each)

# 3. Start infrastructure + API
docker compose up -d postgres redis api

# 4. Start the web app
cd eop-web
cp .env.example .env.local
npm ci
npm run dev
```

Open [http://localhost:3000](http://localhost:3000). After seeding, sign in with:

- **Email:** `admin@eop.local`
- **Password:** `Admin123!`
- **Tenant:** `default`

---

## Docker

### Development stack

```bash
cp .env.example .env
docker compose up -d
```

Services: `postgres`, `redis`, `api`. Optional pgAdmin profile:

```bash
docker compose --profile tools up -d pgadmin
```

### E2E stack

```bash
cp .env.example .env
docker compose -f docker-compose.e2e.yml up -d postgres redis api web
cd e2e && npm ci && npm test
```

See [docker/README.md](docker/README.md) for Dockerfile details.

---

## Local Development

### API (without Docker)

```bash
# Start PostgreSQL and Redis (or use docker compose up postgres redis)

# Set secrets via environment variables or User Secrets:
cd src/EOP.Api
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5433;Database=eop;Username=eop;Password=YOUR_PASSWORD"
dotnet user-secrets set "Jwt:SecretKey" "YOUR_JWT_SECRET_MIN_32_CHARACTERS"
dotnet user-secrets set "Microsoft365:TokenEncryptionKey" "YOUR_ENCRYPTION_KEY_32_CHARS"

dotnet run --urls http://localhost:5080
```

Swagger UI: [http://localhost:5080/swagger](http://localhost:5080/swagger)

Reference: [`appsettings.Development.example.json`](src/EOP.Api/appsettings.Development.example.json)

### Web

```bash
cd eop-web
cp .env.example .env.local
npm ci
npm run dev
```

---

## Testing

```bash
# Unit tests
dotnet test

# Web lint & build
cd eop-web && npm run lint && npm run build

# E2E (requires running stack)
cd e2e && npm ci && npm test
```

CI runs build, unit tests, lint, and E2E via GitHub Actions (see `.github/workflows/`).

---

## Project Structure

```
eop/
├── .github/workflows/     # CI pipelines
├── docker/                # Dockerfiles
├── docs/                  # Architecture & module documentation
├── e2e/                   # Playwright tests
├── eop-web/               # Next.js frontend
├── scripts/               # Helper scripts
├── src/
│   ├── EOP.Api/           # HTTP API host
│   ├── EOP.Application/   # Application layer (CQRS)
│   ├── EOP.Domain/        # Domain model
│   ├── EOP.Infrastructure/# Persistence & integrations
│   ├── EOP.BuildingBlocks/
│   ├── EOP.SharedKernel/
│   └── EOP.Persistence.Migrations/
├── tests/
│   └── EOP.Application.Tests/
├── docker-compose.yml
├── docker-compose.e2e.yml
├── .env.example
└── EOP.sln
```

---

## Configuration

| File | Purpose |
|------|---------|
| [`.env.example`](.env.example) | Root environment template for Docker and API |
| [`eop-web/.env.example`](eop-web/.env.example) | Frontend public API URL |
| [`src/EOP.Api/appsettings.json`](src/EOP.Api/appsettings.json) | Base API configuration (no secrets) |
| [`src/EOP.Api/appsettings.Development.example.json`](src/EOP.Api/appsettings.Development.example.json) | Development overrides template |

**Never commit** `.env`, `.env.local`, or production secrets. Use your platform's secret manager in production.

---

## Documentation

- [Architecture sequences](docs/architecture/)
- [Module guides](docs/modules/)
- [Phase review reports](docs/reviews/)

---

## Contributing

We welcome contributions. Please read [CONTRIBUTING.md](CONTRIBUTING.md) and [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md) before opening a pull request.

---

## Security

To report a vulnerability, see [SECURITY.md](SECURITY.md). Do not open public issues for security-sensitive findings.

---

## License

This project is licensed under the [MIT License](LICENSE).
