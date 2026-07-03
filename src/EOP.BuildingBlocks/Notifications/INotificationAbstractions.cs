namespace EOP.BuildingBlocks.Notifications;

public enum NotificationChannel
{
    InApp = 0,
    Email = 1,
    SignalR = 2,
    Teams = 3,
    Sms = 4,
    Webhook = 5,
    Push = 6
}

public sealed record NotificationMessage(
    string Title,
    string Body,
    NotificationChannel Channel,
    Guid RecipientId,
    string? ActionUrl = null,
    IDictionary<string, string>? Metadata = null);

public interface INotificationSender
{
    Task SendAsync(NotificationMessage message, CancellationToken cancellationToken = default);

    Task SendAsync(
        IEnumerable<NotificationMessage> messages,
        CancellationToken cancellationToken = default);
}

public interface IEmailNotificationSender
{
    Task SendEmailAsync(
        string to,
        string subject,
        string body,
        CancellationToken cancellationToken = default);
}

public interface ISignalRNotificationSender
{
    Task SendToUserAsync(
        Guid userId,
        string method,
        object payload,
        CancellationToken cancellationToken = default);

    Task SendToGroupAsync(
        string groupName,
        string method,
        object payload,
        CancellationToken cancellationToken = default);
}

public interface ITeamsNotificationSender
{
    Task SendAsync(string webhookUrl, string message, CancellationToken cancellationToken = default);
}

public interface ISmsNotificationSender
{
    Task SendAsync(string phoneNumber, string message, CancellationToken cancellationToken = default);
}

public interface IWebhookNotificationSender
{
    Task SendAsync(string webhookUrl, object payload, CancellationToken cancellationToken = default);
}
