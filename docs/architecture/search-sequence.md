# Search Sequence

```mermaid
sequenceDiagram
    participant UI as Next.js
    participant API as SearchController
    participant Svc as SearchService
    participant Prov as PostgreSqlSearchProvider
    participant Idx as SearchIndexer
    participant DB as PostgreSQL
    participant HF as Hangfire

    UI->>API: GET /api/search?q=
    API->>Svc: GlobalSearchQuery
    Svc->>Prov: SearchAsync (permission-filtered)
    Prov->>DB: search_index_entries
    Svc->>DB: search_history_entries
    Svc-->>UI: GlobalSearchResultDto

    Note over HF,Idx: Admin triggers POST /api/search/index/FullRebuild
    HF->>Svc: ProcessIndexJobAsync
    Svc->>Idx: BuildTenantDocumentsAsync
    Idx->>DB: read module tables
    Svc->>Prov: UpsertDocumentsAsync
```
