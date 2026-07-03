using EOP.BuildingBlocks.Search;

namespace EOP.Infrastructure.Search.Providers;

internal abstract class StubSearchProviderBase : ISearchProvider
{
    public abstract SearchProviderKind Kind { get; }
    public abstract string ProviderName { get; }
    public bool IsFunctional => false;

    public Task<SearchProviderResult> SearchAsync(SearchProviderQuery query, CancellationToken cancellationToken = default) =>
        Task.FromResult(new SearchProviderResult([], 0, new Dictionary<SearchEntityType, int>()));

    public Task UpsertDocumentsAsync(IReadOnlyList<SearchDocument> documents, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;

    public Task DeleteDocumentAsync(Guid tenantId, SearchEntityType entityType, Guid entityId, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;

    public Task<long> RebuildTenantIndexAsync(Guid tenantId, CancellationToken cancellationToken = default) =>
        Task.FromResult(0L);

    public Task RepairIndexAsync(Guid tenantId, CancellationToken cancellationToken = default) => Task.CompletedTask;
    public Task CleanupDeletedAsync(Guid tenantId, CancellationToken cancellationToken = default) => Task.CompletedTask;
}

internal sealed class ElasticSearchProvider : StubSearchProviderBase
{
    public override SearchProviderKind Kind => SearchProviderKind.ElasticSearch;
    public override string ProviderName => "ElasticSearch";
}

internal sealed class AzureAiSearchProvider : StubSearchProviderBase
{
    public override SearchProviderKind Kind => SearchProviderKind.AzureAiSearch;
    public override string ProviderName => "Azure AI Search";
}

internal sealed class OpenSearchProvider : StubSearchProviderBase
{
    public override SearchProviderKind Kind => SearchProviderKind.OpenSearch;
    public override string ProviderName => "OpenSearch";
}

internal sealed class MeilisearchProvider : StubSearchProviderBase
{
    public override SearchProviderKind Kind => SearchProviderKind.Meilisearch;
    public override string ProviderName => "Meilisearch";
}
