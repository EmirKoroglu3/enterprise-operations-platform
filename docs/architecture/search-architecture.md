# Enterprise Search Architecture

```mermaid
flowchart TB
    subgraph Frontend
        GS["/search"]
        AS["/search/advanced"]
        SH["/search/history"]
        SD["/search/dashboard"]
    end

    subgraph API
        SC[SearchController]
    end

    subgraph Application
        CQRS[MediatR Queries/Commands]
        VAL[FluentValidation]
    end

    subgraph Infrastructure
        SS[SearchService]
        IDX[SearchIndexer]
        SPF[ISearchProviderFactory]
        PG[(PostgreSqlSearchProvider)]
        ES[ElasticSearch stub]
        AZ[Azure AI Search stub]
        OS[OpenSearch stub]
        ME[Meilisearch stub]
        HF[Hangfire Jobs]
    end

    subgraph Data
        SIE[(search_index_entries)]
        SHE[(search_history_entries)]
        SSAV[(saved_searches)]
        SIS[(search_index_states)]
        MOD[(Module Tables)]
    end

    GS --> SC
    AS --> SC
    SH --> SC
    SD --> SC
    SC --> CQRS --> SS
    SS --> SPF --> PG
    SPF -.-> ES
    SPF -.-> AZ
    SPF -.-> OS
    SPF -.-> ME
    SS --> SIE
    SS --> SHE
    SS --> SSAV
    SS --> SIS
    HF --> IDX
    IDX --> MOD
    IDX --> PG
    PG --> SIE
```

## Permission Matrix

| Endpoint | Permission |
|----------|------------|
| GET /api/search | search.read |
| POST /api/search/advanced | search.advanced |
| GET /api/search/suggestions | search.read |
| GET /api/search/history | search.read |
| GET /api/search/dashboard | search.read |
| GET/POST/DELETE /api/search/saved | search.manage |
| PUT /api/search/saved/{id}/pin | search.manage |
| POST /api/search/index/{jobType} | search.admin |

## ER (Search Module)

```mermaid
erDiagram
    search_index_entries {
        uuid id PK
        uuid tenant_id
        string entity_type
        uuid entity_id
        string title
        string body
        string required_permission
        bool is_deleted
    }
    search_history_entries {
        uuid id PK
        uuid tenant_id
        uuid user_id
        string query
        int result_count
        timestamptz searched_at
    }
    saved_searches {
        uuid id PK
        uuid tenant_id
        uuid user_id
        string name
        string query
        bool is_pinned
    }
    search_index_states {
        uuid id PK
        uuid tenant_id
        string health
        bigint indexed_count
        timestamptz last_full_rebuild_at
    }
```
