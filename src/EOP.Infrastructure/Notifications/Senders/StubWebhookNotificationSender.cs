using EOP.BuildingBlocks.Notifications;
using Microsoft.Extensions.Logging;

namespace EOP.Infrastructure.Notifications.Senders;

internal sealed class StubWebhookNotificationSender : IWebhookNotificationSender
{
    private readonly ILogger<StubWebhookNotificationSender> _logger;

    public StubWebhookNotificationSender(ILogger<StubWebhookNotificationSender> logger)
    {
        _logger = logger;
    }

    public Task SendAsync(string webhookUrl, object payload, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Stub webhook notification to {WebhookUrl}", webhookUrl);
        throw new NotImplementedException("Webhook notification provider is not configured.");
    }
}
