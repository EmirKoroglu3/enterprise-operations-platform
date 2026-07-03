using EOP.BuildingBlocks.Notifications;
using Microsoft.Extensions.Logging;

namespace EOP.Infrastructure.Notifications.Senders;

internal sealed class StubSmsNotificationSender : ISmsNotificationSender
{
    private readonly ILogger<StubSmsNotificationSender> _logger;

    public StubSmsNotificationSender(ILogger<StubSmsNotificationSender> logger)
    {
        _logger = logger;
    }

    public Task SendAsync(string phoneNumber, string message, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Stub SMS notification to {PhoneNumber}", phoneNumber);
        throw new NotImplementedException("SMS notification provider is not configured.");
    }
}
