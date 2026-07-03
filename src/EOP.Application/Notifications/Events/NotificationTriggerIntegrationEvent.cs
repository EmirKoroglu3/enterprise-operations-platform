using EOP.Application.Notifications.Models;
using EOP.BuildingBlocks.Messaging;
using EOP.SharedKernel.Events;

namespace EOP.Application.Notifications.Events;

public sealed record NotificationTriggerIntegrationEvent(
    NotificationTriggerPayload Payload,
    Guid? TenantId = null,
    Guid? CorrelationId = null)
    : IntegrationEvent(TenantId, CorrelationId), IIntegrationEvent;
