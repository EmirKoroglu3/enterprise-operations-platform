using EOP.Application.Notifications.Events;
using EOP.Application.Notifications.Models;
using EOP.BuildingBlocks.Messaging;

namespace EOP.Application.Notifications;

public interface INotificationTriggerPublisher
{
    Task PublishAsync(NotificationTriggerPayload payload, CancellationToken ct = default);
}
