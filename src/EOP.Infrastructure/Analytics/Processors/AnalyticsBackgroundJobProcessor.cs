using System.Text.Json;
using EOP.Application.Analytics;
using EOP.BuildingBlocks.BackgroundJobs;

namespace EOP.Infrastructure.Analytics.Processors;

internal sealed class AnalyticsBackgroundJobProcessor : IBackgroundJobProcessor
{
    private readonly IAnalyticsService _analyticsService;

    public AnalyticsBackgroundJobProcessor(IAnalyticsService analyticsService) => _analyticsService = analyticsService;

    public bool CanHandle(string handlerKey) => BackgroundJobHandlerKeys.IsAnalyticsHandler(handlerKey);

    public async Task ProcessAsync(BackgroundJobProcessorContext context, CancellationToken cancellationToken = default)
    {
        if (context.HandlerKey != BackgroundJobHandlerKeys.Analytics.ScheduledReport)
        {
            throw new InvalidOperationException($"Unsupported analytics handler: {context.HandlerKey}");
        }

        if (string.IsNullOrWhiteSpace(context.PayloadJson))
        {
            throw new InvalidOperationException("Analytics report payload is required.");
        }

        using var doc = JsonDocument.Parse(context.PayloadJson);
        if (!doc.RootElement.TryGetProperty("scheduledReportId", out var prop))
        {
            throw new InvalidOperationException("scheduledReportId is required.");
        }

        var result = await _analyticsService.ProcessScheduledReportAsync(prop.GetGuid(), cancellationToken);
        if (!result.IsSuccess)
        {
            throw new InvalidOperationException(result.Error.Message);
        }
    }
}
