# Phase 13 — Enterprise Dashboard & Analytics Platform

## Engineering Summary

### Scope Delivered

- Central BI orchestration layer (`AnalyticsService`) composing all module dashboards
- Executive, Personal, Department dashboards
- Widget catalog + layout persistence (extends `DashboardWidget`)
- KPI engine with tenant-defined definitions
- Reporting (CSV, Excel, PDF) + scheduled reports (Hangfire)
- Redis + memory cache
- SignalR live updates (`/hubs/analytics`)
- Permission-based API (`analytics.read` through `analytics.manage`)
- Tenant isolation + dashboard access audit log
- Frontend: 7 `/dashboard/*` pages (Next.js, TanStack Query, Zustand)
- Migration: `AddAnalyticsPlatform`
- Unit tests: `AnalyticsValidatorTests` (4 tests)

### Metrics (approximate)

| Metric | Count |
|--------|------:|
| New domain entities | 3 |
| Extended entities | 1 (`DashboardWidget`) |
| Analytics API endpoints | 12 |
| New permissions | 5 |
| Frontend pages | 7 |
| Unit tests added | 4 |
| Total unit tests | 114 |

### Build Validation

- `dotnet build`: 0 errors, 0 warnings
- `dotnet test`: all pass
- `npm run build`: frontend production build

### Security

- Permission attributes on all analytics endpoints
- Tenant-scoped queries and cache keys
- Dashboard access logged to `analytics_dashboard_access_logs`

### Technical Debt

- Department dashboard uses module-wide task/decision dashboards filtered by department counts (not dedicated department-scoped service calls)
- PDF export uses minimal PDF generator (production may adopt QuestPDF)
- Cache invalidation is TTL-based; prefix purge not implemented for Redis

### Diagrams

See `docs/architecture/analytics-sequence.md` and module README.
