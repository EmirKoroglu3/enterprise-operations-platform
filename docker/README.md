# Docker assets

Dockerfiles and compose definitions for the EOP platform live at the repository root:

| File | Purpose |
|------|---------|
| [`docker-compose.yml`](../docker-compose.yml) | Local development stack (PostgreSQL, Redis, API, optional pgAdmin) |
| [`docker-compose.e2e.yml`](../docker-compose.e2e.yml) | Full stack for Playwright E2E tests |

| Dockerfile | Purpose |
|------------|---------|
| `Dockerfile` | ASP.NET Core API |
| `Dockerfile.web` | Next.js web application |
| `Dockerfile.e2e` | Playwright test runner |

See the [root README](../README.md) for setup instructions.
