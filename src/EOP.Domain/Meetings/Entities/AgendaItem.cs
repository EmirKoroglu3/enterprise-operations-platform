using EOP.Domain.Meetings.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Meetings.Entities;

public class AgendaItem : TenantEntity
{
    private readonly List<AgendaItemAttachment> _attachments = [];
    private readonly List<AgendaItemTagAssignment> _tags = [];
    private readonly List<AgendaItemPrivateViewer> _privateViewers = [];

    private AgendaItem()
    {
    }

    public Guid MeetingId { get; private set; }
    public Guid? ParentAgendaItemId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Notes { get; private set; }
    public AgendaItemStatus Status { get; private set; } = AgendaItemStatus.Draft;
    public int OrderIndex { get; private set; }
    public int EstimatedDurationMinutes { get; private set; }
    public int? ActualDurationMinutes { get; private set; }
    public Guid OwnerUserId { get; private set; }
    public Guid? DepartmentId { get; private set; }
    public Guid? CategoryId { get; private set; }
    public bool IsPrivate { get; private set; }
    public DateTimeOffset? StartedAt { get; private set; }
    public DateTimeOffset? FinishedAt { get; private set; }

    public IReadOnlyCollection<AgendaItemAttachment> Attachments => _attachments.AsReadOnly();
    public IReadOnlyCollection<AgendaItemTagAssignment> Tags => _tags.AsReadOnly();
    public IReadOnlyCollection<AgendaItemPrivateViewer> PrivateViewers => _privateViewers.AsReadOnly();

    public static AgendaItem Create(
        Guid tenantId,
        Guid meetingId,
        string title,
        int orderIndex,
        Guid ownerUserId,
        Guid createdById,
        DateTimeOffset createdAt,
        string? notes = null,
        int estimatedDurationMinutes = 15,
        Guid? parentAgendaItemId = null,
        Guid? departmentId = null,
        Guid? categoryId = null,
        bool isPrivate = false)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Agenda item title is required.");
        }

        var item = new AgendaItem
        {
            Id = Guid.NewGuid(),
            MeetingId = meetingId,
            ParentAgendaItemId = parentAgendaItemId,
            Title = title.Trim(),
            Notes = notes?.Trim(),
            OrderIndex = orderIndex,
            OwnerUserId = ownerUserId,
            DepartmentId = departmentId,
            CategoryId = categoryId,
            EstimatedDurationMinutes = estimatedDurationMinutes < 0 ? 0 : estimatedDurationMinutes,
            IsPrivate = isPrivate
        };

        item.AssignTenant(tenantId);
        item.MarkAsCreated(createdById, createdAt);
        return item;
    }

    public void Update(
        string title,
        string? notes,
        int estimatedDurationMinutes,
        Guid ownerUserId,
        Guid? departmentId,
        Guid? categoryId,
        bool isPrivate,
        Guid userId,
        DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Agenda item title is required.");
        }

        Title = title.Trim();
        Notes = notes?.Trim();
        EstimatedDurationMinutes = estimatedDurationMinutes < 0 ? 0 : estimatedDurationMinutes;
        OwnerUserId = ownerUserId;
        DepartmentId = departmentId;
        CategoryId = categoryId;
        IsPrivate = isPrivate;
        MarkAsUpdated(userId, timestamp);
    }

    public void SetOrder(int orderIndex, Guid userId, DateTimeOffset timestamp)
    {
        OrderIndex = orderIndex;
        MarkAsUpdated(userId, timestamp);
    }

    public void SetStatus(AgendaItemStatus status, Guid userId, DateTimeOffset timestamp)
    {
        Status = status;
        MarkAsUpdated(userId, timestamp);
    }

    public void Start(Guid userId, DateTimeOffset timestamp)
    {
        Status = AgendaItemStatus.InProgress;
        StartedAt = timestamp;
        MarkAsUpdated(userId, timestamp);
    }

    public void Finish(int? actualDurationMinutes, Guid userId, DateTimeOffset timestamp)
    {
        Status = AgendaItemStatus.Completed;
        FinishedAt = timestamp;
        ActualDurationMinutes = actualDurationMinutes;
        MarkAsUpdated(userId, timestamp);
    }

    public void AssignTag(Guid tagId, Guid userId, DateTimeOffset timestamp)
    {
        if (_tags.Any(t => t.TagId == tagId))
        {
            return;
        }

        _tags.Add(AgendaItemTagAssignment.Create(Id, TenantId, tagId));
        MarkAsUpdated(userId, timestamp);
    }

    public void SyncTags(IReadOnlyCollection<Guid> tagIds, Guid userId, DateTimeOffset timestamp)
    {
        var desired = tagIds.Distinct().ToHashSet();
        var removable = _tags.Where(t => !desired.Contains(t.TagId)).ToList();
        foreach (var tag in removable)
        {
            _tags.Remove(tag);
        }

        foreach (var tagId in desired)
        {
            AssignTag(tagId, userId, timestamp);
        }

        if (removable.Count > 0)
        {
            MarkAsUpdated(userId, timestamp);
        }
    }

    public void GrantPrivateAccess(Guid participantUserId, Guid userId, DateTimeOffset timestamp)
    {
        if (!_privateViewers.Any(v => v.UserId == participantUserId))
        {
            _privateViewers.Add(AgendaItemPrivateViewer.Create(Id, TenantId, participantUserId));
            MarkAsUpdated(userId, timestamp);
        }
    }

    public void RevokePrivateAccess(Guid participantUserId, Guid userId, DateTimeOffset timestamp)
    {
        var viewer = _privateViewers.FirstOrDefault(v => v.UserId == participantUserId);
        if (viewer is not null)
        {
            _privateViewers.Remove(viewer);
            MarkAsUpdated(userId, timestamp);
        }
    }

    public AgendaItemAttachment AddAttachment(
        AttachmentKind kind,
        string name,
        string? url,
        string? storageKey,
        string? contentType,
        long? sizeInBytes,
        Guid userId,
        DateTimeOffset timestamp)
    {
        var attachment = AgendaItemAttachment.Create(
            TenantId, Id, kind, name, url, storageKey, contentType, sizeInBytes, userId, timestamp);
        _attachments.Add(attachment);
        MarkAsUpdated(userId, timestamp);
        return attachment;
    }

    public void RemoveAttachment(Guid attachmentId, Guid userId, DateTimeOffset timestamp)
    {
        var attachment = _attachments.FirstOrDefault(a => a.Id == attachmentId)
            ?? throw new DomainException("Attachment not found.");
        attachment.SoftDelete(userId, timestamp);
        MarkAsUpdated(userId, timestamp);
    }

    public bool CanBeViewedBy(Guid userId, bool canManageMeeting)
    {
        if (!IsPrivate || canManageMeeting || OwnerUserId == userId)
        {
            return true;
        }

        return _privateViewers.Any(v => v.UserId == userId);
    }
}

public class AgendaItemTagAssignment : BaseEntity
{
    private AgendaItemTagAssignment()
    {
    }

    public Guid AgendaItemId { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid TagId { get; private set; }

    public static AgendaItemTagAssignment Create(Guid agendaItemId, Guid tenantId, Guid tagId) =>
        new()
        {
            Id = Guid.NewGuid(),
            AgendaItemId = agendaItemId,
            TenantId = tenantId,
            TagId = tagId
        };
}

public class AgendaItemPrivateViewer : BaseEntity
{
    private AgendaItemPrivateViewer()
    {
    }

    public Guid AgendaItemId { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid UserId { get; private set; }

    public static AgendaItemPrivateViewer Create(Guid agendaItemId, Guid tenantId, Guid userId) =>
        new()
        {
            Id = Guid.NewGuid(),
            AgendaItemId = agendaItemId,
            TenantId = tenantId,
            UserId = userId
        };
}

public class AgendaItemAttachment : TenantEntity
{
    private AgendaItemAttachment()
    {
    }

    public Guid AgendaItemId { get; private set; }
    public AttachmentKind Kind { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Url { get; private set; }
    public string? StorageKey { get; private set; }
    public string? ContentType { get; private set; }
    public long? SizeInBytes { get; private set; }

    public static AgendaItemAttachment Create(
        Guid tenantId,
        Guid agendaItemId,
        AttachmentKind kind,
        string name,
        string? url,
        string? storageKey,
        string? contentType,
        long? sizeInBytes,
        Guid createdById,
        DateTimeOffset createdAt)
    {
        var attachment = new AgendaItemAttachment
        {
            Id = Guid.NewGuid(),
            AgendaItemId = agendaItemId,
            Kind = kind,
            Name = name.Trim(),
            Url = url?.Trim(),
            StorageKey = storageKey?.Trim(),
            ContentType = contentType?.Trim(),
            SizeInBytes = sizeInBytes
        };
        attachment.AssignTenant(tenantId);
        attachment.MarkAsCreated(createdById, createdAt);
        return attachment;
    }
}
