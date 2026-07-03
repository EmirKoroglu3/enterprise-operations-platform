using EOP.Domain.Meetings.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Meetings.Entities;

public class DiscussionItem : TenantEntity
{
    private readonly List<DiscussionParticipant> _participants = [];

    private DiscussionItem()
    {
    }

    public Guid MeetingId { get; private set; }
    public Guid? AgendaItemId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Summary { get; private set; }
    public DiscussionStatus Status { get; private set; } = DiscussionStatus.Open;

    public IReadOnlyCollection<DiscussionParticipant> Participants => _participants.AsReadOnly();

    public static DiscussionItem Create(
        Guid tenantId,
        Guid meetingId,
        string title,
        Guid createdById,
        DateTimeOffset createdAt,
        Guid? agendaItemId = null,
        string? summary = null)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Discussion title is required.");
        }

        var item = new DiscussionItem
        {
            Id = Guid.NewGuid(),
            MeetingId = meetingId,
            AgendaItemId = agendaItemId,
            Title = title.Trim(),
            Summary = summary?.Trim()
        };
        item.AssignTenant(tenantId);
        item.MarkAsCreated(createdById, createdAt);
        return item;
    }

    public void Update(string title, string? summary, DiscussionStatus status, Guid userId, DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Discussion title is required.");
        }

        Title = title.Trim();
        Summary = summary?.Trim();
        Status = status;
        MarkAsUpdated(userId, timestamp);
    }

    public void AddParticipant(Guid userId, Guid actorId, DateTimeOffset timestamp)
    {
        if (_participants.Any(p => p.UserId == userId))
        {
            return;
        }

        _participants.Add(DiscussionParticipant.Create(Id, TenantId, userId));
        MarkAsUpdated(actorId, timestamp);
    }

    public void RemoveParticipant(Guid userId, Guid actorId, DateTimeOffset timestamp)
    {
        var participant = _participants.FirstOrDefault(p => p.UserId == userId);
        if (participant is not null)
        {
            _participants.Remove(participant);
            MarkAsUpdated(actorId, timestamp);
        }
    }
}

public class DiscussionParticipant : BaseEntity
{
    private DiscussionParticipant()
    {
    }

    public Guid DiscussionItemId { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid UserId { get; private set; }

    public static DiscussionParticipant Create(Guid discussionItemId, Guid tenantId, Guid userId) =>
        new()
        {
            Id = Guid.NewGuid(),
            DiscussionItemId = discussionItemId,
            TenantId = tenantId,
            UserId = userId
        };
}

public class PendingDecision : TenantEntity
{
    private PendingDecision()
    {
    }

    public Guid MeetingId { get; private set; }
    public Guid? MinutesSectionId { get; private set; }
    public Guid? DiscussionItemId { get; private set; }
    public Guid? DecisionId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public PendingDecisionStatus Status { get; private set; } = PendingDecisionStatus.Draft;

    public static PendingDecision Create(
        Guid tenantId,
        Guid meetingId,
        string title,
        Guid createdById,
        DateTimeOffset createdAt,
        string? description = null,
        Guid? minutesSectionId = null,
        Guid? discussionItemId = null)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Pending decision title is required.");
        }

        var decision = new PendingDecision
        {
            Id = Guid.NewGuid(),
            MeetingId = meetingId,
            MinutesSectionId = minutesSectionId,
            DiscussionItemId = discussionItemId,
            Title = title.Trim(),
            Description = description?.Trim()
        };
        decision.AssignTenant(tenantId);
        decision.MarkAsCreated(createdById, createdAt);
        return decision;
    }

    public void MarkPending(Guid userId, DateTimeOffset timestamp)
    {
        Status = PendingDecisionStatus.Pending;
        MarkAsUpdated(userId, timestamp);
    }

    public void MarkConverted(Guid decisionId, Guid userId, DateTimeOffset timestamp)
    {
        DecisionId = decisionId;
        Status = PendingDecisionStatus.Pending;
        MarkAsUpdated(userId, timestamp);
    }
}

public class PendingActionItem : TenantEntity
{
    private PendingActionItem()
    {
    }

    public Guid MeetingId { get; private set; }
    public Guid? MinutesSectionId { get; private set; }
    public Guid? DecisionId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public Guid? ResponsibleUserId { get; private set; }
    public DateTimeOffset? DueDate { get; private set; }
    public MeetingPriority Priority { get; private set; } = MeetingPriority.Medium;
    public PendingActionItemStatus Status { get; private set; } = PendingActionItemStatus.Draft;
    public Guid? TaskId { get; private set; }

    public static PendingActionItem Create(
        Guid tenantId,
        Guid meetingId,
        string title,
        Guid createdById,
        DateTimeOffset createdAt,
        string? description = null,
        Guid? responsibleUserId = null,
        DateTimeOffset? dueDate = null,
        MeetingPriority priority = MeetingPriority.Medium,
        Guid? minutesSectionId = null,
        Guid? decisionId = null)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Pending action item title is required.");
        }

        var item = new PendingActionItem
        {
            Id = Guid.NewGuid(),
            MeetingId = meetingId,
            MinutesSectionId = minutesSectionId,
            DecisionId = decisionId,
            Title = title.Trim(),
            Description = description?.Trim(),
            ResponsibleUserId = responsibleUserId,
            DueDate = dueDate,
            Priority = priority
        };
        item.AssignTenant(tenantId);
        item.MarkAsCreated(createdById, createdAt);
        return item;
    }

    public void MarkPending(Guid userId, DateTimeOffset timestamp)
    {
        Status = PendingActionItemStatus.Pending;
        MarkAsUpdated(userId, timestamp);
    }

    public void MarkConverted(Guid taskId, Guid userId, DateTimeOffset timestamp)
    {
        TaskId = taskId;
        Status = PendingActionItemStatus.Pending;
        MarkAsUpdated(userId, timestamp);
    }
}

public class MeetingTimelineEvent : TenantEntity
{
    private MeetingTimelineEvent()
    {
    }

    public Guid MeetingId { get; private set; }
    public TimelineEventType EventType { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public DateTimeOffset OccurredAt { get; private set; }
    public Guid? RelatedEntityId { get; private set; }
    public Guid? ActorUserId { get; private set; }

    public static MeetingTimelineEvent Record(
        Guid tenantId,
        Guid meetingId,
        TimelineEventType eventType,
        string description,
        DateTimeOffset occurredAt,
        Guid? relatedEntityId = null,
        Guid? actorUserId = null,
        Guid? createdById = null,
        DateTimeOffset? createdAt = null)
    {
        var timelineEvent = new MeetingTimelineEvent
        {
            Id = Guid.NewGuid(),
            MeetingId = meetingId,
            EventType = eventType,
            Description = description.Trim(),
            OccurredAt = occurredAt,
            RelatedEntityId = relatedEntityId,
            ActorUserId = actorUserId
        };
        timelineEvent.AssignTenant(tenantId);
        timelineEvent.MarkAsCreated(createdById ?? actorUserId ?? Guid.Empty, createdAt ?? occurredAt);
        return timelineEvent;
    }
}
