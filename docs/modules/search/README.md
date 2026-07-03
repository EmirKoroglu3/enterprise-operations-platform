# Enterprise Search Platform

Phase 14 global search engine for EOP.

## Architecture

- **Provider abstraction**: `ISearchProvider` / `ISearchProviderFactory` in `EOP.BuildingBlocks.Search`
- **Active provider**: PostgreSQL (ILIKE + ranking; FTS-ready index table)
- **Stub providers**: ElasticSearch, Azure AI Search, OpenSearch, Meilisearch
- **Index store**: `search_index_entries` unified catalog
- **Indexer**: `SearchIndexer` reads all modules via EF (no business logic duplication)
- **Permissions**: each index entry carries `RequiredPermission`; queries filter by user permissions
- **Background jobs**: Hangfire via `search.index.*` handlers

## API (`/api/search`)

| Endpoint | Permission |
|----------|------------|
| GET / | search.read |
| POST /advanced | search.advanced |
| GET /suggestions | search.read |
| GET /history | search.read |
| GET/POST/DELETE /saved | search.manage |
| GET /dashboard | search.read |
| POST /index/{jobType} | search.admin |

## Sources Indexed

Meetings, Agenda, Minutes, Discussions, Decisions, Tasks, Workflows, Notifications, Documents, Users, Organization, Audit, Microsoft 365.

## Frontend

`/search`, `/search/advanced`, `/search/history`, `/search/dashboard`
