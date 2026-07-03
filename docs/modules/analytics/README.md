# Enterprise Dashboard & Analytics Platform

Phase 13 central BI layer aggregating metrics from all EOP modules without duplicating business logic.

## Architecture

- **Application**: `IAnalyticsService`, CQRS queries/commands, DTOs
- **Infrastructure**: `AnalyticsService` orchestrates existing module `GetDashboardAsync` services + read-only EF aggregations (meetings, identity)
- **Cache**: Redis (`IDistributedCache`) + in-memory L1 via `AnalyticsCacheService`
- **Real-time**: SignalR `AnalyticsHub` at `/hubs/analytics`
- **Scheduled reports**: Hangfire recurring jobs via `AnalyticsBackgroundJobDispatcher`

## API (`/api/analytics`)

| Endpoint | Permission |
|----------|------------|
| GET executive | analytics.executive |
| GET personal | analytics.read |
| GET departments/{id} | analytics.department |
| GET kpis | analytics.read |
| GET widgets/catalog | analytics.read |
| GET/PUT widgets/layout | read / manage |
| POST reports/export | analytics.export |
| POST/GET reports/scheduled | analytics.manage |
| GET search | analytics.read |
| POST cache/invalidate | analytics.manage |

## Domain Entities

- `AnalyticsKpiDefinition`
- `AnalyticsScheduledReport`
- `AnalyticsDashboardAccessLog`
- Extended `DashboardWidget` (layout: pinned, hidden, width, height, x, y)

## Frontend

- `/dashboard`, `/dashboard/executive`, `/dashboard/personal`, `/dashboard/departments`, `/dashboard/reports`, `/dashboard/widgets`, `/dashboard/settings`

## Data Sources (composed, not reimplemented)

Meetings, Decisions, Tasks, Workflows, Notifications, Documents, Background Jobs, Microsoft 365, Identity, Audit.

## Out of Scope (Phase 13)

AI, Enterprise Search, Visual Workflow Designer.
