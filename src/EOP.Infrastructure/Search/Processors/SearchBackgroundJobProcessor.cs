using System.Text.Json;
using EOP.Application.Search;
using EOP.BuildingBlocks.BackgroundJobs;
using EOP.Domain.Search.Enums;

namespace EOP.Infrastructure.Search.Processors;

internal sealed class SearchBackgroundJobProcessor : IBackgroundJobProcessor
{
    private readonly ISearchService _searchService;

    public SearchBackgroundJobProcessor(ISearchService searchService) => _searchService = searchService;

    public bool CanHandle(string handlerKey) => BackgroundJobHandlerKeys.IsSearchHandler(handlerKey);

    public async Task ProcessAsync(BackgroundJobProcessorContext context, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(context.PayloadJson))
            throw new InvalidOperationException("Search job payload is required.");

        using var doc = JsonDocument.Parse(context.PayloadJson);
        var root = doc.RootElement;
        if (!root.TryGetProperty("tenantId", out var tenantProp))
            throw new InvalidOperationException("tenantId is required.");

        var tenantId = tenantProp.GetGuid();
        if (tenantId != context.TenantId)
        {
            throw new InvalidOperationException(
                $"Search job payload tenant '{tenantId}' does not match execution tenant '{context.TenantId}'.");
        }

        var jobType = context.HandlerKey switch
        {
            BackgroundJobHandlerKeys.Search.FullRebuild => SearchIndexJobType.FullRebuild,
            BackgroundJobHandlerKeys.Search.Repair => SearchIndexJobType.Repair,
            BackgroundJobHandlerKeys.Search.Cleanup => SearchIndexJobType.Cleanup,
            _ => SearchIndexJobType.Incremental
        };

        var result = await _searchService.ProcessIndexJobAsync(jobType, tenantId, cancellationToken);
        if (!result.IsSuccess)
            throw new InvalidOperationException(result.Error.Message);
    }
}
