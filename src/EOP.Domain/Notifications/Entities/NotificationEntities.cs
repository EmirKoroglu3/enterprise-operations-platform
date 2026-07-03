using EOP.Domain.Notifications.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Notifications.Entities;

public class NotificationTypeDefinition : TenantEntity
{
    private NotificationTypeDefinition()
    {
    }

    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public NotificationPriority DefaultPriority { get; private set; } = NotificationPriority.Normal;
    public bool IsActive { get; private set; }

    public static NotificationTypeDefinition Create(
        Guid tenantId,
        string code,
        string name,
        Guid createdById,
        DateTimeOffset createdAt,
        string? description = null,
        NotificationPriority defaultPriority = NotificationPriority.Normal)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new DomainException("Notification type code is required.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Notification type name is required.");
        }

        var entity = new NotificationTypeDefinition
        {
            Id = Guid.NewGuid(),
            Code = code.Trim().ToLowerInvariant(),
            Name = name.Trim(),
            Description = description?.Trim(),
            DefaultPriority = defaultPriority,
            IsActive = true
        };

        entity.AssignTenant(tenantId);
        entity.MarkAsCreated(createdById, createdAt);
        return entity;
    }

    public void Update(
        string name,
        string? description,
        NotificationPriority defaultPriority,
        bool isActive,
        Guid updatedById,
        DateTimeOffset updatedAt)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Notification type name is required.");
        }

        Name = name.Trim();
        Description = description?.Trim();
        DefaultPriority = defaultPriority;
        IsActive = isActive;
        MarkAsUpdated(updatedById, updatedAt);
    }
}

public class NotificationCategoryDefinition : TenantEntity
{
    private NotificationCategoryDefinition()
    {
    }

    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }

    public static NotificationCategoryDefinition Create(
        Guid tenantId,
        string code,
        string name,
        Guid createdById,
        DateTimeOffset createdAt,
        string? description = null)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new DomainException("Notification category code is required.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Notification category name is required.");
        }

        var entity = new NotificationCategoryDefinition
        {
            Id = Guid.NewGuid(),
            Code = code.Trim().ToLowerInvariant(),
            Name = name.Trim(),
            Description = description?.Trim(),
            IsActive = true
        };

        entity.AssignTenant(tenantId);
        entity.MarkAsCreated(createdById, createdAt);
        return entity;
    }

    public void Update(string name, string? description, bool isActive, Guid updatedById, DateTimeOffset updatedAt)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Notification category name is required.");
        }

        Name = name.Trim();
        Description = description?.Trim();
        IsActive = isActive;
        MarkAsUpdated(updatedById, updatedAt);
    }
}

public class NotificationMessage : TenantEntity
{
    private readonly List<NotificationInboxItem> _inboxItems = [];
    private readonly List<NotificationDelivery> _deliveries = [];

    private NotificationMessage()
    {
    }

    public Guid? TypeId { get; private set; }
    public Guid? CategoryId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Body { get; private set; } = string.Empty;
    public string? Summary { get; private set; }
    public NotificationPriority Priority { get; private set; }
    public NotificationStatus Status { get; private set; } = NotificationStatus.Draft;
    public NotificationSourceModule SourceModule { get; private set; }
    public NotificationTriggerEventType SourceEventType { get; private set; }
    public string? SourceObjectType { get; private set; }
    public Guid? SourceObjectId { get; private set; }
    public string? TemplateCode { get; private set; }
    public string? CorrelationId { get; private set; }
    public string? ActionUrl { get; private set; }
    public string? MetadataJson { get; private set; }
    public DateTimeOffset? ScheduledAt { get; private set; }
    public DateTimeOffset? DeliveredAt { get; private set; }

    public IReadOnlyCollection<NotificationInboxItem> InboxItems => _inboxItems.AsReadOnly();
    public IReadOnlyCollection<NotificationDelivery> Deliveries => _deliveries.AsReadOnly();

    public static NotificationMessage Create(
        Guid tenantId,
        string title,
        string body,
        NotificationPriority priority,
        NotificationSourceModule sourceModule,
        NotificationTriggerEventType sourceEventType,
        Guid createdById,
        DateTimeOffset createdAt,
        Guid? typeId = null,
        Guid? categoryId = null,
        string? summary = null,
        string? sourceObjectType = null,
        Guid? sourceObjectId = null,
        string? templateCode = null,
        string? correlationId = null,
        string? actionUrl = null,
        string? metadataJson = null,
        DateTimeOffset? scheduledAt = null)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Notification title is required.");
        }

        var entity = new NotificationMessage
        {
            Id = Guid.NewGuid(),
            TypeId = typeId,
            CategoryId = categoryId,
            Title = title.Trim(),
            Body = body,
            Summary = summary?.Trim(),
            Priority = priority,
            SourceModule = sourceModule,
            SourceEventType = sourceEventType,
            SourceObjectType = sourceObjectType?.Trim(),
            SourceObjectId = sourceObjectId,
            TemplateCode = templateCode?.Trim(),
            CorrelationId = correlationId?.Trim(),
            ActionUrl = actionUrl?.Trim(),
            MetadataJson = metadataJson,
            ScheduledAt = scheduledAt,
            Status = scheduledAt.HasValue ? NotificationStatus.Scheduled : NotificationStatus.Pending
        };

        entity.AssignTenant(tenantId);
        entity.MarkAsCreated(createdById, createdAt);
        return entity;
    }

    public void Update(
        string title,
        string body,
        string? summary,
        NotificationPriority priority,
        Guid? typeId,
        Guid? categoryId,
        string? actionUrl,
        Guid updatedById,
        DateTimeOffset updatedAt)
    {
        if (Status is not (NotificationStatus.Draft or NotificationStatus.Pending))
        {
            throw new DomainException("Only draft or pending notifications can be updated.");
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Notification title is required.");
        }

        Title = title.Trim();
        Body = body;
        Summary = summary?.Trim();
        Priority = priority;
        TypeId = typeId;
        CategoryId = categoryId;
        ActionUrl = actionUrl?.Trim();
        MarkAsUpdated(updatedById, updatedAt);
    }

    public NotificationInboxItem AddInboxItem(Guid userId, Guid createdById, DateTimeOffset createdAt)
    {
        var item = NotificationInboxItem.Create(TenantId, Id, userId, createdById, createdAt);
        _inboxItems.Add(item);
        return item;
    }

    public NotificationDelivery AddDelivery(
        Guid userId,
        NotificationChannelType channel,
        Guid createdById,
        DateTimeOffset createdAt,
        DateTimeOffset? scheduledAt = null,
        int maxAttempts = 3)
    {
        var delivery = NotificationDelivery.Create(
            TenantId,
            Id,
            userId,
            channel,
            createdById,
            createdAt,
            scheduledAt,
            maxAttempts);

        _deliveries.Add(delivery);
        return delivery;
    }

    public void MarkDelivering(Guid updatedById, DateTimeOffset updatedAt)
    {
        Status = NotificationStatus.Delivering;
        MarkAsUpdated(updatedById, updatedAt);
    }

    public void MarkDelivered(Guid updatedById, DateTimeOffset deliveredAt)
    {
        Status = NotificationStatus.Delivered;
        DeliveredAt = deliveredAt;
        MarkAsUpdated(updatedById, deliveredAt);
    }

    public void MarkPartiallyDelivered(Guid updatedById, DateTimeOffset updatedAt)
    {
        Status = NotificationStatus.PartiallyDelivered;
        MarkAsUpdated(updatedById, updatedAt);
    }

    public void MarkFailed(Guid updatedById, DateTimeOffset updatedAt)
    {
        Status = NotificationStatus.Failed;
        MarkAsUpdated(updatedById, updatedAt);
    }

    public void Cancel(Guid updatedById, DateTimeOffset cancelledAt)
    {
        Status = NotificationStatus.Cancelled;
        MarkAsUpdated(updatedById, cancelledAt);
    }
}

public class NotificationInboxItem : TenantEntity
{
    private NotificationInboxItem()
    {
    }

    public Guid NotificationId { get; private set; }
    public Guid UserId { get; private set; }
    public NotificationInboxState InboxState { get; private set; } = NotificationInboxState.Unread;
    public bool IsPinned { get; private set; }
    public DateTimeOffset? SnoozedUntil { get; private set; }
    public DateTimeOffset? ReadAt { get; private set; }
    public DateTimeOffset? ArchivedAt { get; private set; }

    public static NotificationInboxItem Create(
        Guid tenantId,
        Guid notificationId,
        Guid userId,
        Guid createdById,
        DateTimeOffset createdAt)
    {
        var item = new NotificationInboxItem
        {
            Id = Guid.NewGuid(),
            NotificationId = notificationId,
            UserId = userId,
            InboxState = NotificationInboxState.Unread
        };

        item.AssignTenant(tenantId);
        item.MarkAsCreated(createdById, createdAt);
        return item;
    }

    public void MarkRead(DateTimeOffset readAt, Guid updatedById)
    {
        InboxState = NotificationInboxState.Read;
        ReadAt = readAt;
        MarkAsUpdated(updatedById, readAt);
    }

    public void MarkUnread(Guid updatedById, DateTimeOffset updatedAt)
    {
        InboxState = NotificationInboxState.Unread;
        ReadAt = null;
        MarkAsUpdated(updatedById, updatedAt);
    }

    public void Archive(DateTimeOffset archivedAt, Guid updatedById)
    {
        InboxState = NotificationInboxState.Archived;
        ArchivedAt = archivedAt;
        MarkAsUpdated(updatedById, archivedAt);
    }

    public void Snooze(DateTimeOffset snoozedUntil, Guid updatedById)
    {
        InboxState = NotificationInboxState.Snoozed;
        SnoozedUntil = snoozedUntil;
        MarkAsUpdated(updatedById, snoozedUntil);
    }

    public void Unsnooze(Guid updatedById, DateTimeOffset updatedAt)
    {
        InboxState = NotificationInboxState.Unread;
        SnoozedUntil = null;
        MarkAsUpdated(updatedById, updatedAt);
    }

    public void Pin(Guid updatedById, DateTimeOffset updatedAt)
    {
        IsPinned = true;
        MarkAsUpdated(updatedById, updatedAt);
    }

    public void Unpin(Guid updatedById, DateTimeOffset updatedAt)
    {
        IsPinned = false;
        MarkAsUpdated(updatedById, updatedAt);
    }
}

public class NotificationDelivery : TenantEntity
{
    private NotificationDelivery()
    {
    }

    public Guid NotificationId { get; private set; }
    public Guid UserId { get; private set; }
    public NotificationChannelType Channel { get; private set; }
    public NotificationDeliveryStatus Status { get; private set; } = NotificationDeliveryStatus.Pending;
    public int AttemptCount { get; private set; }
    public int MaxAttempts { get; private set; }
    public DateTimeOffset? ScheduledAt { get; private set; }
    public DateTimeOffset? DeliveredAt { get; private set; }
    public DateTimeOffset? FailedAt { get; private set; }
    public DateTimeOffset? NextRetryAt { get; private set; }
    public string? LastErrorMessage { get; private set; }
    public Guid? BackgroundJobExecutionId { get; private set; }

    public static NotificationDelivery Create(
        Guid tenantId,
        Guid notificationId,
        Guid userId,
        NotificationChannelType channel,
        Guid createdById,
        DateTimeOffset createdAt,
        DateTimeOffset? scheduledAt = null,
        int maxAttempts = 3)
    {
        if (maxAttempts < 1)
        {
            throw new DomainException("Max attempts must be at least 1.");
        }

        var delivery = new NotificationDelivery
        {
            Id = Guid.NewGuid(),
            NotificationId = notificationId,
            UserId = userId,
            Channel = channel,
            MaxAttempts = maxAttempts,
            ScheduledAt = scheduledAt,
            Status = scheduledAt.HasValue ? NotificationDeliveryStatus.Pending : NotificationDeliveryStatus.Queued
        };

        delivery.AssignTenant(tenantId);
        delivery.MarkAsCreated(createdById, createdAt);
        return delivery;
    }

    public void SetBackgroundJobExecutionId(Guid executionId, Guid updatedById, DateTimeOffset updatedAt)
    {
        BackgroundJobExecutionId = executionId;
        Status = NotificationDeliveryStatus.Queued;
        MarkAsUpdated(updatedById, updatedAt);
    }

    public void MarkSending(Guid updatedById, DateTimeOffset updatedAt)
    {
        AttemptCount++;
        Status = NotificationDeliveryStatus.Sending;
        MarkAsUpdated(updatedById, updatedAt);
    }

    public void MarkDelivered(DateTimeOffset deliveredAt, Guid updatedById)
    {
        Status = NotificationDeliveryStatus.Delivered;
        DeliveredAt = deliveredAt;
        NextRetryAt = null;
        LastErrorMessage = null;
        MarkAsUpdated(updatedById, deliveredAt);
    }

    public void MarkFailed(string errorMessage, DateTimeOffset failedAt, Guid updatedById, DateTimeOffset? nextRetryAt, bool willRetry)
    {
        LastErrorMessage = errorMessage;
        FailedAt = willRetry ? null : failedAt;
        NextRetryAt = nextRetryAt;
        Status = willRetry ? NotificationDeliveryStatus.Retrying : NotificationDeliveryStatus.Failed;
        MarkAsUpdated(updatedById, failedAt);
    }

    public void MarkSkipped(string reason, Guid updatedById, DateTimeOffset updatedAt)
    {
        Status = NotificationDeliveryStatus.Skipped;
        LastErrorMessage = reason;
        MarkAsUpdated(updatedById, updatedAt);
    }

    public bool CanRetry() => AttemptCount < MaxAttempts;
}

public class NotificationUserPreference : TenantEntity
{
    private NotificationUserPreference()
    {
    }

    public Guid UserId { get; private set; }
    public string EnabledChannelsJson { get; private set; } = "[]";
    public NotificationDeliveryMode DeliveryMode { get; private set; } = NotificationDeliveryMode.Instant;
    public TimeSpan? QuietHoursStart { get; private set; }
    public TimeSpan? QuietHoursEnd { get; private set; }
    public int WorkingDaysBitmask { get; private set; } = 62; // Mon-Fri default
    public NotificationPriority MinPriorityForInstant { get; private set; } = NotificationPriority.Normal;
    public TimeSpan? DigestTimeUtc { get; private set; }
    public bool IsActive { get; private set; } = true;

    public static NotificationUserPreference CreateDefault(
        Guid tenantId,
        Guid userId,
        Guid createdById,
        DateTimeOffset createdAt)
    {
        var pref = new NotificationUserPreference
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            EnabledChannelsJson = "[0,2]",
            DeliveryMode = NotificationDeliveryMode.Instant,
            WorkingDaysBitmask = 62,
            MinPriorityForInstant = NotificationPriority.Normal,
            IsActive = true
        };

        pref.AssignTenant(tenantId);
        pref.MarkAsCreated(createdById, createdAt);
        return pref;
    }

    public void Update(
        string enabledChannelsJson,
        NotificationDeliveryMode deliveryMode,
        TimeSpan? quietHoursStart,
        TimeSpan? quietHoursEnd,
        int workingDaysBitmask,
        NotificationPriority minPriorityForInstant,
        TimeSpan? digestTimeUtc,
        bool isActive,
        Guid updatedById,
        DateTimeOffset updatedAt)
    {
        EnabledChannelsJson = enabledChannelsJson;
        DeliveryMode = deliveryMode;
        QuietHoursStart = quietHoursStart;
        QuietHoursEnd = quietHoursEnd;
        WorkingDaysBitmask = workingDaysBitmask;
        MinPriorityForInstant = minPriorityForInstant;
        DigestTimeUtc = digestTimeUtc;
        IsActive = isActive;
        MarkAsUpdated(updatedById, updatedAt);
    }
}
