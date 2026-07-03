using System.Text.Json;
using EOP.Application.Microsoft;
using EOP.BuildingBlocks.BackgroundJobs;

namespace EOP.Infrastructure.BackgroundJobs.Processors;

internal sealed class MicrosoftBackgroundJobProcessor : IBackgroundJobProcessor
{
    private readonly IMicrosoft365Service _microsoftService;

    public MicrosoftBackgroundJobProcessor(IMicrosoft365Service microsoftService) =>
        _microsoftService = microsoftService;

    public bool CanHandle(string handlerKey) => BackgroundJobHandlerKeys.IsMicrosoftHandler(handlerKey);

    public async Task ProcessAsync(BackgroundJobProcessorContext context, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(context.PayloadJson))
            throw new InvalidOperationException("Microsoft job payload is required.");

        using var doc = JsonDocument.Parse(context.PayloadJson);
        var root = doc.RootElement;

        if (context.HandlerKey == BackgroundJobHandlerKeys.Microsoft.Sync)
        {
            if (!root.TryGetProperty("syncJobId", out var syncProp))
                throw new InvalidOperationException("syncJobId is required.");
            var result = await _microsoftService.ProcessSyncJobAsync(syncProp.GetGuid(), cancellationToken);
            if (!result.IsSuccess)
                throw new InvalidOperationException(result.Error.Message);
            return;
        }

        if (context.HandlerKey == BackgroundJobHandlerKeys.Microsoft.MailDelivery)
        {
            if (!root.TryGetProperty("mailQueueItemId", out var mailProp))
                throw new InvalidOperationException("mailQueueItemId is required.");
            var result = await _microsoftService.ProcessMailQueueItemAsync(mailProp.GetGuid(), cancellationToken);
            if (!result.IsSuccess)
                throw new InvalidOperationException(result.Error.Message);
            return;
        }

        if (context.HandlerKey == BackgroundJobHandlerKeys.Microsoft.TokenRefresh)
        {
            var result = await _microsoftService.RefreshExpiringTokensAsync(cancellationToken);
            if (!result.IsSuccess)
                throw new InvalidOperationException(result.Error.Message);
            return;
        }

        throw new InvalidOperationException($"Unsupported Microsoft handler: {context.HandlerKey}");
    }
}
