using EOP.Application.Notifications;
using EOP.BuildingBlocks.BackgroundJobs;
using EOP.Infrastructure.Notifications;

namespace EOP.Infrastructure.BackgroundJobs.Processors;

internal sealed class NotificationBackgroundJobProcessor : IBackgroundJobProcessor
{
    private readonly INotificationService _notificationService;

    public NotificationBackgroundJobProcessor(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    public bool CanHandle(string handlerKey) => BackgroundJobHandlerKeys.IsNotificationHandler(handlerKey);

    public async Task ProcessAsync(BackgroundJobProcessorContext context, CancellationToken cancellationToken = default)
    {
        var deliveryId = NotificationDeliveryEngine.TryParseDeliveryId(context.PayloadJson);
        if (!deliveryId.HasValue)
        {
            throw new InvalidOperationException("Notification job payload must include deliveryId.");
        }

        var result = await _notificationService.ProcessDeliveryAsync(deliveryId.Value, cancellationToken);
        if (!result.IsSuccess)
        {
            throw new InvalidOperationException(result.Error.Message);
        }
    }
}
