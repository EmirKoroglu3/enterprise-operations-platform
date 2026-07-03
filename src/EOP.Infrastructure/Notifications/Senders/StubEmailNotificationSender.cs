using EOP.BuildingBlocks.Notifications;
using Microsoft.Extensions.Logging;

namespace EOP.Infrastructure.Notifications.Senders;

internal sealed class StubEmailNotificationSender : IEmailNotificationSender
{
    private readonly ILogger<StubEmailNotificationSender> _logger;

    public StubEmailNotificationSender(ILogger<StubEmailNotificationSender> logger)
    {
        _logger = logger;
    }

    public Task SendEmailAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Stub email notification to {Recipient}. Subject={Subject}", to, subject);
        throw new NotImplementedException("Email notification provider is not configured.");
    }
}
