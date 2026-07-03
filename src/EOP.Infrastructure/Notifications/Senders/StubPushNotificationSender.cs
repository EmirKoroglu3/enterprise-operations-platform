using EOP.BuildingBlocks.Notifications;
using Microsoft.Extensions.Logging;

namespace EOP.Infrastructure.Notifications.Senders;

internal sealed class StubPushNotificationSender : IPushNotificationSender
{
    private readonly ILogger<StubPushNotificationSender> _logger;

    public StubPushNotificationSender(ILogger<StubPushNotificationSender> logger)
    {
        _logger = logger;
    }

    public Task SendAsync(
        Guid userId,
        string title,
        string body,
        string? actionUrl = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Stub push notification for user {UserId}. Title={Title}", userId, title);
        throw new NotImplementedException("Push notification provider is not configured.");
    }
}
