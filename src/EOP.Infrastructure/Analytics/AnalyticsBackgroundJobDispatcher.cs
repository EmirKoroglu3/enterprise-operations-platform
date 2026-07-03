using EOP.Application.Analytics;
using EOP.BuildingBlocks.BackgroundJobs;
using Microsoft.Extensions.DependencyInjection;

namespace EOP.Infrastructure.Analytics;

internal sealed class AnalyticsReportJobRunner
{
    private readonly IServiceScopeFactory _scopeFactory;

    public AnalyticsReportJobRunner(IServiceScopeFactory scopeFactory) => _scopeFactory = scopeFactory;

    public async Task RunAsync(Guid scheduledReportId)
    {
        using var scope = _scopeFactory.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IAnalyticsService>();
        await service.ProcessScheduledReportAsync(scheduledReportId, CancellationToken.None);
    }
}

internal sealed class AnalyticsBackgroundJobDispatcher
{
    private readonly IBackgroundJobScheduler _scheduler;
    private readonly AnalyticsReportJobRunner _runner;

    public AnalyticsBackgroundJobDispatcher(IBackgroundJobScheduler scheduler, AnalyticsReportJobRunner runner)
    {
        _scheduler = scheduler;
        _runner = runner;
    }

    public string ScheduleReport(Guid reportId, string cronExpression)
    {
        var recurringJobId = $"analytics-report-{reportId:N}";
        _scheduler.AddOrUpdateRecurring(recurringJobId, cronExpression, () => _runner.RunAsync(reportId));
        return recurringJobId;
    }

    public void RemoveSchedule(Guid reportId)
    {
        _scheduler.RemoveRecurring($"analytics-report-{reportId:N}");
    }
}
