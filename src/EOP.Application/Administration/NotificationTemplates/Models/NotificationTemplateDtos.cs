using EOP.Domain.Administration.Enums;

namespace EOP.Application.Administration.NotificationTemplates.Models;

public sealed record NotificationTemplateListItemDto(
    Guid Id, NotificationTemplateType TemplateType, string Code, string Name, bool IsActive);

public sealed record NotificationTemplateDetailDto(
    Guid Id, NotificationTemplateType TemplateType, string Code, string Name, string Subject, string Body, bool IsActive);

public sealed record CreateNotificationTemplateRequest(
    NotificationTemplateType TemplateType, string Code, string Name, string Subject, string Body);

public sealed record UpdateNotificationTemplateRequest(string Name, string Subject, string Body, bool IsActive);
