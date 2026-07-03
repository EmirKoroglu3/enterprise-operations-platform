using EOP.BuildingBlocks.Search;
using EOP.Domain.Search.Enums;

namespace EOP.Application.Search.Models;

public sealed record SearchFilterDto(
    DateTimeOffset? From = null,
    DateTimeOffset? To = null,
    Guid? DepartmentId = null,
    Guid? CompanyId = null,
    Guid? BranchId = null,
    Guid? UserId = null,
    Guid? MeetingId = null,
    Guid? TaskId = null,
    Guid? DecisionId = null,
    Guid? WorkflowId = null,
    Guid? DocumentId = null,
    string? Status = null,
    string? Priority = null,
    string? Tags = null,
    IReadOnlyList<SearchEntityType>? EntityTypes = null);

public sealed record GlobalSearchRequest(
    string Query,
    SearchFilterDto? Filter = null,
    SearchSortBy SortBy = SearchSortBy.Relevance,
    int PageNumber = 1,
    int PageSize = 20);

public sealed record AdvancedSearchRequest(
    string? Query,
    SearchFilterDto? Filter = null,
    SearchSortBy SortBy = SearchSortBy.Relevance,
    int PageNumber = 1,
    int PageSize = 50);

public sealed record SearchResultItemDto(
    Guid IndexEntryId,
    SearchEntityType EntityType,
    Guid EntityId,
    string Title,
    string? Snippet,
    string? Highlight,
    string? UrlPath,
    string? Status,
    string? Priority,
    string? Tags,
    DateTimeOffset? EntityTimestamp,
    double Rank);

public sealed record SearchResultGroupDto(SearchEntityType EntityType, int Count);

public sealed record GlobalSearchResultDto(
    IReadOnlyList<SearchResultItemDto> Items,
    int TotalCount,
    IReadOnlyList<SearchResultGroupDto> Groups,
    IReadOnlyList<SearchResultItemDto> Related,
    DateTimeOffset SearchedAt);

public sealed record SearchSuggestionDto(string Text, int HitCount, SearchEntityType? EntityType);

public sealed record SearchHistoryItemDto(
    Guid Id, string Query, int ResultCount, DateTimeOffset SearchedAt, string? FilterJson);

public sealed record SavedSearchDto(
    Guid Id, string Name, string Query, string? FilterJson, bool IsPinned, DateTimeOffset CreatedAt);

public sealed record SaveSearchRequest(string Name, string Query, string? FilterJson = null, bool IsPinned = false);

public sealed record SearchDashboardDto(
    IReadOnlyList<SearchKeywordStatDto> TopKeywords,
    IReadOnlyList<SearchHistoryItemDto> RecentSearches,
    SearchPerformanceDto Performance,
    SearchIndexHealthDto IndexHealth,
    int FailedIndexingJobs);

public sealed record SearchKeywordStatDto(string Keyword, int Count);

public sealed record SearchPerformanceDto(
    double AverageQueryMs,
    int QueriesLast24h,
    SearchProviderKind ActiveProvider);

public sealed record SearchIndexHealthDto(
    SearchIndexHealth Health,
    long IndexedCount,
    DateTimeOffset? LastFullRebuildAt,
    DateTimeOffset? LastIncrementalAt,
    string? LastError);
