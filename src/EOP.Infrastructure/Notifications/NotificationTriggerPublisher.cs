using EOP.Application.Notifications;
using EOP.Application.Notifications.Events;
using EOP.Application.Notifications.Models;
using EOP.BuildingBlocks.Context;
using EOP.BuildingBlocks.Messaging;

namespace EOP.Infrastructure.Notifications;

internal sealed class NotificationTriggerPublisher : INotificationTriggerPublisher
{
    private readonly IEventPublisher _eventPublisher;
    private readonly ITenantContext _tenantContext;

    public NotificationTriggerPublisher(IEventPublisher eventPublisher, ITenantContext tenantContext)
    {
        _eventPublisher = eventPublisher;
        _tenantContext = tenantContext;
    }

    public Task PublishAsync(NotificationTriggerPayload payload, CancellationToken ct = default)
    {
        var integrationEvent = new NotificationTriggerIntegrationEvent(
            payload,
            _tenantContext.TenantId);

        return _eventPublisher.PublishAsync(integrationEvent, ct);
    }
}
