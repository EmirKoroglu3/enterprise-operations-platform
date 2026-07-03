using System.Diagnostics;
using System.Text.Json;
using EOP.Application.Administration.Common;
using EOP.Application.Search;
using EOP.Application.Search.Models;
using EOP.BuildingBlocks.Authorization;
using EOP.BuildingBlocks.BackgroundJobs;
using EOP.BuildingBlocks.Context;
using EOP.BuildingBlocks.Persistence;
using EOP.BuildingBlocks.Search;
using EOP.BuildingBlocks.Time;
using EOP.Domain.Search.Entities;
using EOP.Domain.Search.Enums;
using EOP.Infrastructure.Persistence;
using EOP.Infrastructure.Persistence.Configurations;
using EOP.SharedKernel.Results;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;

namespace EOP.Infrastructure.Search;

internal sealed class SearchService : Application.Search.ISearchService
{
    private readonly ApplicationDbContext _db;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISearchProviderFactory _providerFactory;
    private readonly IPermissionService _permissionService;
    private readonly SearchIndexer _indexer;
    private readonly IDistributedCache _cache;
    private readonly SearchBackgroundJobDispatcher _jobDispatcher;

    public SearchService(
        ApplicationDbContext db,
        ITenantContext tenantContext,
        ICurrentUserContext currentUserContext,
        IDateTimeProvider dateTimeProvider,
        IUnitOfWork unitOfWork,
        ISearchProviderFactory providerFactory,
        IPermissionService permissionService,
        SearchIndexer indexer,
        IDistributedCache cache,
        SearchBackgroundJobDispatcher jobDispatcher)
    {
        _db = db;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
        _dateTimeProvider = dateTimeProvider;
        _unitOfWork = unitOfWork;
        _providerFactory = providerFactory;
        _permissionService = permissionService;
        _indexer = indexer;
        _cache = cache;
        _jobDispatcher = jobDispatcher;
    }

    public Task<Result<GlobalSearchResultDto>> SearchAsync(GlobalSearchRequest request, CancellationToken ct = default) =>
        ExecuteSearchAsync(request.Query, request.Filter, request.SortBy, request.PageNumber, request.PageSize, recordHistory: true, ct);

    public Task<Result<GlobalSearchResultDto>> AdvancedSearchAsync(AdvancedSearchRequest request, CancellationToken ct = default) =>
        ExecuteSearchAsync(request.Query ?? string.Empty, request.Filter, request.SortBy, request.PageNumber, request.PageSize, recordHistory: true, ct);

    public async Task<Result<IReadOnlyList<SearchSuggestionDto>>> GetSuggestionsAsync(string prefix, CancellationToken ct = default)
    {
        if (!TryGetActor(out var tenantId, out var userId, out var error))
            return Result.Failure<IReadOnlyList<SearchSuggestionDto>>(error);

        var cacheKey = $"search:suggest:{tenantId}:{prefix.ToLowerInvariant()}";
        var cached = await _cache.GetStringAsync(cacheKey, ct);
        if (cached is not null)
            return Result.Success<IReadOnlyList<SearchSuggestionDto>>(JsonSerializer.Deserialize<List<SearchSuggestionDto>>(cached)!);

        var perms = await GetUserPermissionsAsync(userId, tenantId, ct);
        var provider = _providerFactory.GetActiveProvider();
        var result = await provider.SearchAsync(new SearchProviderQuery(
            tenantId, prefix, perms, userId, null, null, null, null, null, null, null, null, null, null,
            SearchSortBy.Relevance, 1, 8), ct);

        var suggestions = result.Items
            .GroupBy(i => i.Title)
            .Select(g => new SearchSuggestionDto(g.Key, g.Count(), g.First().EntityType))
            .Take(8)
            .ToList();

        await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(suggestions),
            new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5) }, ct);

        return Result.Success<IReadOnlyList<SearchSuggestionDto>>(suggestions);
    }

    public async Task<Result<IReadOnlyList<SearchHistoryItemDto>>> GetHistoryAsync(PaginationRequest pagination, CancellationToken ct = default)
    {
        if (!TryGetActor(out var tenantId, out var userId, out var error))
            return Result.Failure<IReadOnlyList<SearchHistoryItemDto>>(error);

        var items = await _db.Set<SearchHistoryEntry>()
            .Where(h => h.TenantId == tenantId && h.UserId == userId)
            .OrderByDescending(h => h.SearchedAt)
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .Select(h => new SearchHistoryItemDto(h.Id, h.Query, h.ResultCount, h.SearchedAt, h.FilterJson))
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<SearchHistoryItemDto>>(items);
    }

    public async Task<Result<IReadOnlyList<SavedSearchDto>>> GetSavedSearchesAsync(CancellationToken ct = default)
    {
        if (!TryGetActor(out var tenantId, out var userId, out var error))
            return Result.Failure<IReadOnlyList<SavedSearchDto>>(error);

        var items = await _db.Set<SavedSearch>()
            .Where(s => s.TenantId == tenantId && s.UserId == userId)
            .OrderByDescending(s => s.IsPinned)
            .ThenByDescending(s => s.CreatedAt)
            .Select(s => new SavedSearchDto(s.Id, s.Name, s.Query, s.FilterJson, s.IsPinned, s.CreatedAt))
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<SavedSearchDto>>(items);
    }

    public async Task<Result<Guid>> SaveSearchAsync(SaveSearchRequest request, CancellationToken ct = default)
    {
        if (!TryGetActor(out var tenantId, out var userId, out var error))
            return Result.Failure<Guid>(error);

        var entity = SavedSearch.Create(tenantId, userId, request.Name, request.Query,
            _dateTimeProvider.UtcNow, request.FilterJson, request.IsPinned);
        await _db.Set<SavedSearch>().AddAsync(entity, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success(entity.Id);
    }

    public async Task<Result> DeleteSavedSearchAsync(Guid savedSearchId, CancellationToken ct = default)
    {
        if (!TryGetActor(out var tenantId, out var userId, out var error))
            return Result.Failure(error);

        var entity = await _db.Set<SavedSearch>()
            .FirstOrDefaultAsync(s => s.Id == savedSearchId && s.TenantId == tenantId && s.UserId == userId, ct);
        if (entity is null)
            return Result.Failure(Error.NotFound("Search.Saved.NotFound", "Saved search was not found."));

        _db.Set<SavedSearch>().Remove(entity);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> PinSavedSearchAsync(Guid savedSearchId, bool isPinned, CancellationToken ct = default)
    {
        if (!TryGetActor(out var tenantId, out var userId, out var error))
            return Result.Failure(error);

        var entity = await _db.Set<SavedSearch>()
            .FirstOrDefaultAsync(s => s.Id == savedSearchId && s.TenantId == tenantId && s.UserId == userId, ct);
        if (entity is null)
            return Result.Failure(Error.NotFound("Search.Saved.NotFound", "Saved search was not found."));

        entity.SetPinned(isPinned, userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<SearchDashboardDto>> GetDashboardAsync(CancellationToken ct = default)
    {
        if (!TryGetTenant(out var tenantId, out var error))
            return Result.Failure<SearchDashboardDto>(error);

        var state = await GetOrCreateIndexStateAsync(tenantId, ct);
        var since = _dateTimeProvider.UtcNow.AddHours(-24);

        var topKeywordsRaw = await _db.Set<SearchHistoryEntry>()
            .Where(h => h.TenantId == tenantId && h.SearchedAt >= since)
            .GroupBy(h => h.Query)
            .Select(g => new { Keyword = g.Key, Count = g.Count() })
            .OrderByDescending(k => k.Count)
            .Take(10)
            .ToListAsync(ct);

        var topKeywords = topKeywordsRaw
            .Select(k => new SearchKeywordStatDto(k.Keyword, k.Count))
            .ToList();

        var recent = await _db.Set<SearchHistoryEntry>()
            .Where(h => h.TenantId == tenantId)
            .OrderByDescending(h => h.SearchedAt)
            .Take(10)
            .Select(h => new SearchHistoryItemDto(h.Id, h.Query, h.ResultCount, h.SearchedAt, h.FilterJson))
            .ToListAsync(ct);

        var provider = _providerFactory.GetActiveProvider();
        var dto = new SearchDashboardDto(
            topKeywords,
            recent,
            new SearchPerformanceDto(0, topKeywords.Sum(k => k.Count), provider.Kind),
            new SearchIndexHealthDto(state.Health, state.IndexedCount, state.LastFullRebuildAt, state.LastIncrementalAt, state.LastError),
            (int)state.FailedJobCount);

        return Result.Success(dto);
    }

    public Task<Result> TriggerIndexJobAsync(SearchIndexJobType jobType, CancellationToken ct = default)
    {
        if (!TryGetTenant(out var tenantId, out var error))
            return Task.FromResult(Result.Failure(error));

        _jobDispatcher.Enqueue(tenantId, jobType);
        return Task.FromResult(Result.Success());
    }

    public async Task<Result> ProcessIndexJobAsync(SearchIndexJobType jobType, Guid tenantId, CancellationToken ct = default)
    {
        if (TenantFilterContext.CurrentTenantId is Guid contextTenantId && contextTenantId != tenantId)
        {
            return Result.Failure(
                Error.Forbidden(
                    "Search.TenantMismatch",
                    "Search index job tenant does not match the execution tenant context."));
        }

        var state = await GetOrCreateIndexStateAsync(tenantId, ct);
        var provider = _providerFactory.GetActiveProvider();
        var now = _dateTimeProvider.UtcNow;

        try
        {
            state.SetHealth(SearchIndexHealth.Rebuilding, null, Guid.Empty, now);
            await _unitOfWork.SaveChangesAsync(ct);

            switch (jobType)
            {
                case SearchIndexJobType.FullRebuild:
                {
                    var docs = await _indexer.BuildTenantDocumentsAsync(tenantId, ct);
                    await provider.UpsertDocumentsAsync(docs, ct);
                    var count = await provider.RebuildTenantIndexAsync(tenantId, ct);
                    state.RecordFullRebuild(count, now, Guid.Empty);
                    break;
                }
                case SearchIndexJobType.Incremental:
                {
                    var docs = await _indexer.BuildTenantDocumentsAsync(tenantId, ct);
                    await provider.UpsertDocumentsAsync(docs, ct);
                    var count = await _db.Set<SearchIndexEntry>().LongCountAsync(e => e.TenantId == tenantId && !e.IsDeleted, ct);
                    state.RecordIncremental(count, now, Guid.Empty);
                    break;
                }
                case SearchIndexJobType.Repair:
                    await provider.RepairIndexAsync(tenantId, ct);
                    break;
                case SearchIndexJobType.Cleanup:
                    await provider.CleanupDeletedAsync(tenantId, ct);
                    break;
            }

            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            state.SetHealth(SearchIndexHealth.Failed, ex.Message, Guid.Empty, now);
            state.IncrementFailedJobs(Guid.Empty, now);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Failure(Error.Failure("Search.Index.Failed", ex.Message));
        }
    }

    private async Task<Result<GlobalSearchResultDto>> ExecuteSearchAsync(
        string query, SearchFilterDto? filter, SearchSortBy sortBy,
        int pageNumber, int pageSize, bool recordHistory, CancellationToken ct)
    {
        if (!TryGetActor(out var tenantId, out var userId, out var error))
            return Result.Failure<GlobalSearchResultDto>(error);

        var sw = Stopwatch.StartNew();
        var perms = await GetUserPermissionsAsync(userId, tenantId, ct);
        var provider = _providerFactory.GetActiveProvider();

        var providerQuery = new SearchProviderQuery(
            tenantId, query, perms, userId,
            filter?.EntityTypes,
            filter?.From, filter?.To,
            filter?.DepartmentId, filter?.CompanyId, filter?.BranchId,
            filter?.UserId, filter?.Status, filter?.Priority, filter?.Tags,
            sortBy, pageNumber, pageSize);

        var result = await provider.SearchAsync(providerQuery, ct);
        sw.Stop();

        var items = result.Items.Select(MapHit).ToList();
        var groups = result.GroupCounts.Select(g => new SearchResultGroupDto(g.Key, g.Value)).ToList();
        var related = items.Take(5).ToList();
        var searchedAt = _dateTimeProvider.UtcNow;

        if (recordHistory && query.Length >= 2)
        {
            var history = SearchHistoryEntry.Create(tenantId, userId, query, result.TotalCount, searchedAt,
                filter is null ? null : JsonSerializer.Serialize(filter));
            await _db.Set<SearchHistoryEntry>().AddAsync(history, ct);
            await _unitOfWork.SaveChangesAsync(ct);
        }

        await _cache.SetStringAsync($"search:perf:{tenantId}", sw.ElapsedMilliseconds.ToString(),
            new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1) }, ct);

        return Result.Success(new GlobalSearchResultDto(items, result.TotalCount, groups, related, searchedAt));
    }

    private static SearchResultItemDto MapHit(SearchProviderHit h) => new(
        h.Id, h.EntityType, h.EntityId, h.Title, h.Snippet, h.Highlight,
        h.UrlPath, h.Status, h.Priority, h.Tags, h.EntityTimestamp, h.Rank);

    private async Task<HashSet<string>> GetUserPermissionsAsync(Guid userId, Guid tenantId, CancellationToken ct)
    {
        var perms = await _permissionService.GetUserPermissionsAsync(userId, tenantId, ct);
        var set = perms.ToHashSet(StringComparer.OrdinalIgnoreCase);
        set.Add("search.read");
        return set;
    }

    private async Task<SearchIndexState> GetOrCreateIndexStateAsync(Guid tenantId, CancellationToken ct)
    {
        var state = await _db.Set<SearchIndexState>().FirstOrDefaultAsync(s => s.TenantId == tenantId, ct);
        if (state is not null) return state;

        state = SearchIndexState.Create(tenantId, Guid.Empty, _dateTimeProvider.UtcNow);
        await _db.Set<SearchIndexState>().AddAsync(state, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return state;
    }

    private bool TryGetTenant(out Guid tenantId, out Error error)
    {
        if (_tenantContext.HasTenant && _tenantContext.TenantId.HasValue)
        {
            tenantId = _tenantContext.TenantId.Value;
            error = default!;
            return true;
        }
        tenantId = default;
        error = Error.Forbidden("Search.TenantRequired", "Tenant context is required.");
        return false;
    }

    private bool TryGetActor(out Guid tenantId, out Guid userId, out Error error)
    {
        if (!TryGetTenant(out tenantId, out error))
        {
            userId = default;
            return false;
        }
        if (_currentUserContext.IsAuthenticated && _currentUserContext.UserId.HasValue)
        {
            userId = _currentUserContext.UserId.Value;
            error = default!;
            return true;
        }
        userId = default;
        error = Error.Forbidden("Search.UserRequired", "Authenticated user is required.");
        return false;
    }
}
