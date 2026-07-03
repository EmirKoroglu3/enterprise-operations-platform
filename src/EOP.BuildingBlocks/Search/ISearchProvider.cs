namespace EOP.BuildingBlocks.Search;

public sealed record SearchDocument(
    Guid TenantId,
    SearchEntityType EntityType,
    Guid EntityId,
    string Title,
    string? Body,
    string? Snippet,
    string? Tags,
    string? Status,
    string? Priority,
    Guid? DepartmentId,
    Guid? CompanyId,
    Guid? BranchId,
    Guid? OwnerUserId,
    string? UrlPath,
    string RequiredPermission,
    DateTimeOffset? EntityTimestamp);

public sealed record SearchProviderQuery(
    Guid TenantId,
    string Keywords,
    IReadOnlySet<string> UserPermissions,
    Guid? UserId,
    IReadOnlyList<SearchEntityType>? EntityTypes,
    DateTimeOffset? From,
    DateTimeOffset? To,
    Guid? DepartmentId,
    Guid? CompanyId,
    Guid? BranchId,
    Guid? OwnerUserId,
    string? Status,
    string? Priority,
    string? Tags,
    SearchSortBy SortBy,
    int PageNumber,
    int PageSize);

public sealed record SearchProviderHit(
    Guid Id,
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

public sealed record SearchProviderResult(
    IReadOnlyList<SearchProviderHit> Items,
    int TotalCount,
    IReadOnlyDictionary<SearchEntityType, int> GroupCounts);

public interface ISearchProvider
{
    SearchProviderKind Kind { get; }
    string ProviderName { get; }
    bool IsFunctional { get; }
    Task<SearchProviderResult> SearchAsync(SearchProviderQuery query, CancellationToken cancellationToken = default);
    Task UpsertDocumentsAsync(IReadOnlyList<SearchDocument> documents, CancellationToken cancellationToken = default);
    Task DeleteDocumentAsync(Guid tenantId, SearchEntityType entityType, Guid entityId, CancellationToken cancellationToken = default);
    Task<long> RebuildTenantIndexAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task RepairIndexAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task CleanupDeletedAsync(Guid tenantId, CancellationToken cancellationToken = default);
}

public interface ISearchProviderFactory
{
    ISearchProvider GetActiveProvider();
    ISearchProvider GetProvider(SearchProviderKind kind);
    IReadOnlyList<ISearchProvider> GetAllProviders();
}
