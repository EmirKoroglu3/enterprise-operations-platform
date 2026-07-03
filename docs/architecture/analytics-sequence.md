# Analytics Sequence

```mermaid
sequenceDiagram
    participant UI as Next.js Dashboard
    participant API as AnalyticsController
    participant Med as MediatR
    participant Svc as AnalyticsService
    participant Mod as Module Services
    participant DB as PostgreSQL
    participant Cache as Redis
    participant Hub as AnalyticsHub

    UI->>API: GET /api/analytics/executive
    API->>Med: GetExecutiveDashboardQuery
    Med->>Svc: GetExecutiveDashboardAsync
    Svc->>Cache: Get executive key
    alt cache hit
        Cache-->>Svc: ExecutiveDashboardDto
    else cache miss
        par parallel module dashboards
            Svc->>Mod: GetDashboardAsync (tasks, decisions, ...)
        and meetings/identity
            Svc->>DB: read-only aggregates
        end
        Svc->>Cache: Set TTL 3min
        Svc->>Hub: PublishToTenant live counters
    end
    Svc-->>UI: ExecutiveDashboardDto
```
