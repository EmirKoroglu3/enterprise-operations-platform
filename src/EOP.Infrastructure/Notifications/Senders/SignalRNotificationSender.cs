using EOP.BuildingBlocks.Notifications;
using Microsoft.AspNetCore.SignalR;

namespace EOP.Infrastructure.Notifications.Senders;

internal sealed class SignalRNotificationSender : ISignalRNotificationSender
{
    private const string ReceiveMethod = "ReceiveNotification";

    private readonly IHubContext<Hubs.NotificationHub> _hubContext;

    public SignalRNotificationSender(IHubContext<Hubs.NotificationHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public Task SendToUserAsync(
        Guid userId,
        string method,
        object payload,
        CancellationToken cancellationToken = default) =>
        _hubContext.Clients.Group(Hubs.NotificationHubGroups.User(userId)).SendAsync(method, payload, cancellationToken);

    public Task SendToGroupAsync(
        string groupName,
        string method,
        object payload,
        CancellationToken cancellationToken = default) =>
        _hubContext.Clients.Group(groupName).SendAsync(method, payload, cancellationToken);

    public Task SendNotificationAsync(
        Guid userId,
        object payload,
        CancellationToken cancellationToken = default) =>
        SendToUserAsync(userId, ReceiveMethod, payload, cancellationToken);
}
