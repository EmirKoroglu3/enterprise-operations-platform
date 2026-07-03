using EOP.BuildingBlocks.Notifications;
using Microsoft.Extensions.Logging;

namespace EOP.Infrastructure.Notifications.Senders;

internal sealed class StubTeamsNotificationSender : ITeamsNotificationSender
{
    private readonly ILogger<StubTeamsNotificationSender> _logger;

    public StubTeamsNotificationSender(ILogger<StubTeamsNotificationSender> logger)
    {
        _logger = logger;
    }

    public Task SendAsync(string webhookUrl, string message, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Stub Teams notification to {WebhookUrl}", webhookUrl);
        throw new NotImplementedException("Teams notification provider is not configured.");
    }
}
