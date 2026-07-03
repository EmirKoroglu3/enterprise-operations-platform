using System.Text.Json;
using EOP.Application.Search;
using EOP.BuildingBlocks.BackgroundJobs;
using EOP.BuildingBlocks.Context;
using EOP.Domain.Search.Enums;
using Microsoft.Extensions.DependencyInjection;

namespace EOP.Infrastructure.Search;

internal sealed class SearchBackgroundJobDispatcher
{
    private readonly IBackgroundJobScheduler _scheduler;
    private readonly SearchJobRunner _runner;

    public SearchBackgroundJobDispatcher(IBackgroundJobScheduler scheduler, SearchJobRunner runner)
    {
        _scheduler = scheduler;
        _runner = runner;
    }

    public void Enqueue(Guid tenantId, SearchIndexJobType jobType) =>
        _scheduler.Enqueue(() => _runner.RunAsync(tenantId, jobType));
}

internal sealed class SearchJobRunner
{
    private readonly IServiceScopeFactory _scopeFactory;

    public SearchJobRunner(IServiceScopeFactory scopeFactory) => _scopeFactory = scopeFactory;

    public async Task RunAsync(Guid tenantId, SearchIndexJobType jobType)
    {
        using var scope = _scopeFactory.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<ISearchService>();
        await service.ProcessIndexJobAsync(jobType, tenantId, CancellationToken.None);
    }
}
