using EOP.Domain.Notifications.Enums;

namespace EOP.Application.Notifications.Models;

// Catalog — types & categories

public sealed record NotificationTypeListItemDto(
    Guid Id,
    string Code,
    string Name,
    NotificationPriority DefaultPriority,
    bool IsActive,
    DateTimeOffset CreatedAt);

public sealed record NotificationTypeDetailDto(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    NotificationPriority DefaultPriority,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);

public sealed record CreateNotificationTypeRequest(
    string Code,
    string Name,
    string? Description = null,
    NotificationPriority DefaultPriority = NotificationPriority.Normal);

public sealed record UpdateNotificationTypeRequest(
    string Name,
    string? Description,
    NotificationPriority DefaultPriority,
    bool IsActive);

public sealed record NotificationCategoryListItemDto(
    Guid Id,
    string Code,
    string Name,
    bool IsActive,
    DateTimeOffset CreatedAt);

public sealed record NotificationCategoryDetailDto(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);

public sealed record CreateNotificationCategoryRequest(
    string Code,
    string Name,
    string? Description = null);

public sealed record UpdateNotificationCategoryRequest(
    string Name,
    string? Description,
    bool IsActive);

// Notifications CRUD & dispatch

public sealed record CreateNotificationRequest(
    string Title,
    string Body,
    NotificationPriority Priority,
    NotificationSourceModule SourceModule,
    NotificationTriggerEventType SourceEventType,
    Guid? TypeId = null,
    Guid? CategoryId = null,
    string? Summary = null,
    string? SourceObjectType = null,
    Guid? SourceObjectId = null,
    string? TemplateCode = null,
    string? CorrelationId = null,
    string? ActionUrl = null,
    string? MetadataJson = null,
    DateTimeOffset? ScheduledAt = null,
    IReadOnlyList<Guid>? RecipientUserIds = null);

public sealed record UpdateNotificationRequest(
    string Title,
    string Body,
    string? Summary,
    NotificationPriority Priority,
    Guid? TypeId,
    Guid? CategoryId,
    string? ActionUrl);

public sealed record DispatchNotificationRequest(
    string Title,
    string Body,
    NotificationPriority Priority,
    NotificationSourceModule SourceModule,
    NotificationTriggerEventType SourceEventType,
    IReadOnlyList<Guid> RecipientUserIds,
    Guid? TypeId = null,
    Guid? CategoryId = null,
    string? Summary = null,
    string? SourceObjectType = null,
    Guid? SourceObjectId = null,
    string? TemplateCode = null,
    string? CorrelationId = null,
    string? ActionUrl = null,
    string? MetadataJson = null,
    DateTimeOffset? ScheduledAt = null,
    IReadOnlyList<NotificationChannelType>? Channels = null);

public sealed record NotificationListItemDto(
    Guid Id,
    string Title,
    string? Summary,
    NotificationPriority Priority,
    NotificationStatus Status,
    NotificationSourceModule SourceModule,
    NotificationTriggerEventType SourceEventType,
    string? CorrelationId,
    DateTimeOffset? ScheduledAt,
    DateTimeOffset? DeliveredAt,
    DateTimeOffset CreatedAt);

public sealed record NotificationDetailDto(
    Guid Id,
    string Title,
    string Body,
    string? Summary,
    NotificationPriority Priority,
    NotificationStatus Status,
    Guid? TypeId,
    Guid? CategoryId,
    NotificationSourceModule SourceModule,
    NotificationTriggerEventType SourceEventType,
    string? SourceObjectType,
    Guid? SourceObjectId,
    string? TemplateCode,
    string? CorrelationId,
    string? ActionUrl,
    string? MetadataJson,
    DateTimeOffset? ScheduledAt,
    DateTimeOffset? DeliveredAt,
    IReadOnlyList<NotificationDeliverySummaryDto> Deliveries,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);

public sealed record NotificationDeliverySummaryDto(
    Guid Id,
    Guid UserId,
    NotificationChannelType Channel,
    NotificationDeliveryStatus Status,
    int AttemptCount,
    DateTimeOffset? DeliveredAt,
    string? LastErrorMessage);

public sealed record NotificationSearchFilter(
    NotificationStatus? Status = null,
    NotificationPriority? Priority = null,
    NotificationSourceModule? SourceModule = null,
    Guid? TypeId = null,
    Guid? CategoryId = null,
    DateTimeOffset? From = null,
    DateTimeOffset? To = null,
    string? Keywords = null);

// Inbox

public sealed record NotificationInboxItemDto(
    Guid Id,
    Guid NotificationId,
    string Title,
    string? Summary,
    string Body,
    NotificationPriority Priority,
    NotificationInboxState InboxState,
    bool IsPinned,
    NotificationSourceModule SourceModule,
    string? ActionUrl,
    DateTimeOffset? SnoozedUntil,
    DateTimeOffset? ReadAt,
    DateTimeOffset CreatedAt);

public sealed record NotificationInboxSearchFilter(
    NotificationInboxState? InboxState = null,
    bool? IsPinned = null,
    NotificationPriority? Priority = null,
    NotificationSourceModule? SourceModule = null,
    bool IncludeSnoozed = false,
    DateTimeOffset? From = null,
    DateTimeOffset? To = null,
    string? Keywords = null);

// Preferences

public sealed record NotificationUserPreferenceDto(
    Guid Id,
    Guid UserId,
    IReadOnlyList<NotificationChannelType> EnabledChannels,
    NotificationDeliveryMode DeliveryMode,
    TimeSpan? QuietHoursStart,
    TimeSpan? QuietHoursEnd,
    int WorkingDaysBitmask,
    NotificationPriority MinPriorityForInstant,
    TimeSpan? DigestTimeUtc,
    bool IsActive);

public sealed record UpdateNotificationUserPreferenceRequest(
    IReadOnlyList<NotificationChannelType> EnabledChannels,
    NotificationDeliveryMode DeliveryMode,
    TimeSpan? QuietHoursStart,
    TimeSpan? QuietHoursEnd,
    int WorkingDaysBitmask,
    NotificationPriority MinPriorityForInstant,
    TimeSpan? DigestTimeUtc,
    bool IsActive);

// Deliveries

public sealed record NotificationDeliveryListItemDto(
    Guid Id,
    Guid NotificationId,
    Guid UserId,
    string NotificationTitle,
    NotificationChannelType Channel,
    NotificationDeliveryStatus Status,
    int AttemptCount,
    int MaxAttempts,
    DateTimeOffset? ScheduledAt,
    DateTimeOffset? DeliveredAt,
    DateTimeOffset? FailedAt,
    string? LastErrorMessage,
    DateTimeOffset CreatedAt);

public sealed record NotificationDeliverySearchFilter(
    NotificationDeliveryStatus? Status = null,
    NotificationChannelType? Channel = null,
    Guid? UserId = null,
    Guid? NotificationId = null,
    DateTimeOffset? From = null,
    DateTimeOffset? To = null,
    string? Keywords = null);

// Dashboard

public sealed record NotificationDashboardDto(
    NotificationUnreadWidgetDto Unread,
    NotificationFailedDeliveriesWidgetDto FailedDeliveries,
    NotificationVolumeWidgetDto Volume,
    NotificationSuccessRateWidgetDto SuccessRate);

public sealed record NotificationUnreadWidgetDto(int TotalCount, IReadOnlyList<NotificationInboxItemDto> RecentItems);

public sealed record NotificationFailedDeliveriesWidgetDto(
    int TotalCount,
    int Last24HoursCount,
    IReadOnlyList<NotificationDeliveryListItemDto> RecentItems);

public sealed record NotificationVolumeWidgetDto(
    int TotalSent,
    int Last24HoursCount,
    IReadOnlyList<NotificationVolumeBySourceDto> BySource,
    IReadOnlyList<NotificationVolumeByChannelDto> ByChannel);

public sealed record NotificationVolumeBySourceDto(NotificationSourceModule SourceModule, int Count);

public sealed record NotificationVolumeByChannelDto(NotificationChannelType Channel, int Count);

public sealed record NotificationSuccessRateWidgetDto(
    double SuccessRatePercent,
    int DeliveredCount,
    int FailedCount,
    int SkippedCount);

// Templates (module-facing DTOs wrapping admin templates)

public sealed record NotificationTemplateListItemDto(
    Guid Id,
    string Code,
    string Name,
    string Subject,
    bool IsActive,
    DateTimeOffset CreatedAt);

public sealed record NotificationTemplateDetailDto(
    Guid Id,
    string Code,
    string Name,
    string Subject,
    string Body,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);

public sealed record CreateNotificationTemplateRequest(
    string Code,
    string Name,
    string Subject,
    string Body);

public sealed record UpdateNotificationTemplateRequest(
    string Name,
    string Subject,
    string Body,
    bool IsActive);

// Event trigger payload

public sealed record NotificationTriggerPayload(
    string Title,
    string Body,
    NotificationPriority Priority,
    NotificationSourceModule SourceModule,
    NotificationTriggerEventType SourceEventType,
    IReadOnlyList<Guid> RecipientUserIds,
    string? Summary = null,
    string? SourceObjectType = null,
    Guid? SourceObjectId = null,
    string? TemplateCode = null,
    string? CorrelationId = null,
    string? ActionUrl = null,
    string? MetadataJson = null);
