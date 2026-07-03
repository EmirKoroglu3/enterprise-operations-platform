using EOP.Application.Notifications;
using EOP.Application.Notifications.Events;
using EOP.Application.Notifications.Models;
using EOP.BuildingBlocks.Context;
using EOP.BuildingBlocks.Messaging;
using EOP.Infrastructure.Persistence.Configurations;
using MediatR;

namespace EOP.Infrastructure.Notifications.Handlers;

internal sealed class NotificationTriggerIntegrationEventHandler
    : IIntegrationEventHandler<NotificationTriggerIntegrationEvent>,
      INotificationHandler<NotificationTriggerIntegrationEvent>
{
    private readonly INotificationService _notificationService;
    private readonly ITenantContext _tenantContext;

    public NotificationTriggerIntegrationEventHandler(
        INotificationService notificationService,
        ITenantContext tenantContext)
    {
        _notificationService = notificationService;
        _tenantContext = tenantContext;
    }

    public Task Handle(NotificationTriggerIntegrationEvent notification, CancellationToken cancellationToken) =>
        HandleAsync(notification, cancellationToken);

    public async Task HandleAsync(NotificationTriggerIntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
    {
        if (integrationEvent.TenantId.HasValue)
        {
            _tenantContext.SetTenant(integrationEvent.TenantId.Value);
            TenantFilterContext.CurrentTenantId = integrationEvent.TenantId.Value;
        }

        var payload = integrationEvent.Payload;
        var request = new DispatchNotificationRequest(
            payload.Title,
            payload.Body,
            payload.Priority,
            payload.SourceModule,
            payload.SourceEventType,
            payload.RecipientUserIds,
            Summary: payload.Summary,
            SourceObjectType: payload.SourceObjectType,
            SourceObjectId: payload.SourceObjectId,
            TemplateCode: payload.TemplateCode,
            CorrelationId: integrationEvent.CorrelationId?.ToString() ?? payload.CorrelationId,
            ActionUrl: payload.ActionUrl,
            MetadataJson: payload.MetadataJson);

        await _notificationService.DispatchNotificationAsync(request, cancellationToken);
    }
}
