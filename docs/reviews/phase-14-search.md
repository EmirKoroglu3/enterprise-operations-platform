# Phase 14 — Enterprise Search Platform

## Engineering Summary

### Scope Delivered

- Global search engine (`SearchService`) with provider abstraction (`ISearchProvider`)
- Active provider: **PostgreSQL** (ILIKE + ranking); stubs for ElasticSearch, Azure AI Search, OpenSearch, Meilisearch
- Unified index catalog (`search_index_entries`) fed by `SearchIndexer` across 16 source types
- Features: global search, advanced search, suggestions, history, saved/pinned searches, dashboard
- Result capabilities: highlights, grouping, sorting, ranking, pagination, snippets, related results
- Permission filtering per indexed document (`RequiredPermission`) + tenant isolation
- Hangfire background indexing: incremental, full rebuild, repair, cleanup
- Frontend: `/search`, `/search/advanced`, `/search/history`, `/search/dashboard`
- Migration: `AddEnterpriseSearchPlatform`
- Unit tests: `SearchValidatorTests` (3 tests)

### Metrics

| Metric | Count |
|--------|------:|
| Total domain entities (platform) | 141 |
| Total API endpoints (platform) | 419 |
| New search domain entities | 4 |
| Search API endpoints | 10 |
| New permissions | 4 |
| Total EF migrations | 13 |
| Frontend pages | 4 |
| Unit tests (total) | 117 |
| Estimated test coverage | ~35% (Application validators + behaviors) |

### Pre-Implementation Validation

| Check | Status |
|-------|--------|
| EF migration generated & applied | OK (`AddEnterpriseSearchPlatform`) |
| PostgreSQL schema | OK (4 search tables) |
| Redis | OK (PONG) |
| Hangfire storage | OK (PostgreSQL schema installed) |
| Docker postgres/redis | Healthy |
| Seed data | OK (+ SuperAdmin permission sync) |
| `dotnet build` | 0 errors, 0 warnings |
| `dotnet test` | 117/117 |
| `npm run build` | OK (54 routes) |

### Runtime Validation

| Check | Status |
|-------|--------|
| API `/health` | 200 |
| Search endpoints smoke test | OK |
| Full index rebuild trigger | OK |
| Frontend production build | OK |

### Fixes Applied (Phase 14 completion)

- `AddMemoryCache()` for Analytics cache DI
- `ISearchProviderFactory` → scoped (singleton/scoped violation)
- `SyncSuperAdminPermissionsAsync` — new catalog permissions auto-assigned to SuperAdmin
- Dashboard keyword aggregation EF translation fix
- `AdvancedSearchRequest.Filter` optional
- Frontend Button `variant="link"` → `ghost` (shadcn compatibility)

### Security Review

- Tenant isolation on all search queries and index operations
- JWT + `X-Tenant-Id` required
- Permission policies: `search.read`, `search.advanced`, `search.manage`, `search.admin`
- Index entries carry module permission codes; results filtered server-side
- No AI/LLM integration (infrastructure only per spec)

### Performance Review

- Suggestions cached in Redis (5 min TTL)
- Query timing stored in distributed cache
- PostgreSQL ILIKE suitable for dev/medium datasets; production should add GIN/tsvector index
- Background full rebuild offloads indexing from request path

### Technical Debt

- PostgreSQL provider uses ILIKE, not native `tsvector`/`tsquery`
- External search providers are stubs (factory ready)
- Dashboard `AverageQueryMs` placeholder (0) until aggregation pipeline added
- Index rebuild on empty tenant yields low document count until module data exists

### Diagrams

- `docs/architecture/search-sequence.md`
- `docs/architecture/search-architecture.md`
- `docs/modules/search/README.md`
