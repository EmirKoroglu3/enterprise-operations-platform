namespace EOP.BuildingBlocks.Search;

public enum SearchableEntityType
{
    Company = 0,
    Branch = 1,
    Department = 2,
    Team = 3,
    Position = 4
}

public sealed record OrganizationSearchFilter(
    IReadOnlyCollection<SearchableEntityType>? EntityTypes = null,
    string? Query = null,
    DateTimeOffset? From = null,
    DateTimeOffset? To = null,
    int PageNumber = 1,
    int PageSize = 20);

public sealed record OrganizationSearchResultItem(
    SearchableEntityType EntityType,
    Guid EntityId,
    string Title,
    string? Snippet,
    double Score);

public sealed record OrganizationSearchResults(
    IReadOnlyList<OrganizationSearchResultItem> Items,
    int TotalCount,
    int PageNumber,
    int PageSize);

public interface IOrganizationSearchService
{
    Task IndexAsync(
        SearchableEntityType entityType,
        Guid entityId,
        string title,
        string? content,
        CancellationToken cancellationToken = default);

    Task RemoveAsync(
        SearchableEntityType entityType,
        Guid entityId,
        CancellationToken cancellationToken = default);

    Task<OrganizationSearchResults> SearchAsync(
        OrganizationSearchFilter filter,
        CancellationToken cancellationToken = default);
}
