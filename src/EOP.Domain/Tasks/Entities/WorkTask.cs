using EOP.Domain.Tasks.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Tasks.Entities;

public class WorkTask : TenantEntity
{
    private readonly List<WorkTaskAssignee> _assignees = [];
    private readonly List<WorkTaskTagAssignment> _tags = [];
    private readonly List<WorkTaskChecklistItem> _checklistItems = [];
    private readonly List<WorkTaskDependency> _dependencies = [];
    private readonly List<WorkTaskComment> _comments = [];
    private readonly List<WorkTaskAttachment> _attachments = [];
    private readonly List<WorkTaskLinkedObject> _links = [];
    private readonly List<WorkTaskDocumentLink> _documents = [];
    private readonly List<WorkTaskActivityEvent> _activityEvents = [];

    private WorkTask()
    {
    }

    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public WorkTaskStatus Status { get; private set; } = WorkTaskStatus.Draft;
    public WorkTaskPriority Priority { get; private set; } = WorkTaskPriority.Medium;
    public WorkTaskSource Source { get; private set; } = WorkTaskSource.Manual;

    public Guid? ParentTaskId { get; private set; }
    public Guid? TypeId { get; private set; }
    public Guid? CategoryId { get; private set; }
    public Guid? TemplateId { get; private set; }
    public Guid? KanbanColumnId { get; private set; }
    public int KanbanOrderIndex { get; private set; }

    public Guid? ResponsibleUserId { get; private set; }
    public Guid? ResponsibleDepartmentId { get; private set; }
    public Guid? ResponsibleTeamId { get; private set; }

    public DateTimeOffset? StartDate { get; private set; }
    public DateTimeOffset? DueDate { get; private set; }
    public decimal? PlannedHours { get; private set; }
    public decimal? EstimatedHours { get; private set; }
    public decimal? ActualHours { get; private set; }
    public decimal? RemainingHours { get; private set; }
    public int ProgressPercent { get; private set; }

    public Guid? SlaPolicyId { get; private set; }
    public bool IsOverdue { get; private set; }
    public SlaEscalationLevel EscalationLevel { get; private set; } = SlaEscalationLevel.None;
    public DateTimeOffset? ReminderDate { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }

    public Guid? RelatedMeetingId { get; private set; }
    public Guid? RelatedAgendaItemId { get; private set; }
    public Guid? RelatedMinutesSectionId { get; private set; }
    public Guid? RelatedDiscussionItemId { get; private set; }
    public Guid? RelatedDecisionId { get; private set; }
    public Guid? PendingActionItemId { get; private set; }

    public IReadOnlyCollection<WorkTaskAssignee> Assignees => _assignees.AsReadOnly();
    public IReadOnlyCollection<WorkTaskTagAssignment> Tags => _tags.AsReadOnly();
    public IReadOnlyCollection<WorkTaskChecklistItem> ChecklistItems => _checklistItems.AsReadOnly();
    public IReadOnlyCollection<WorkTaskDependency> Dependencies => _dependencies.AsReadOnly();
    public IReadOnlyCollection<WorkTaskComment> Comments => _comments.AsReadOnly();
    public IReadOnlyCollection<WorkTaskAttachment> Attachments => _attachments.AsReadOnly();
    public IReadOnlyCollection<WorkTaskLinkedObject> Links => _links.AsReadOnly();
    public IReadOnlyCollection<WorkTaskDocumentLink> Documents => _documents.AsReadOnly();
    public IReadOnlyCollection<WorkTaskActivityEvent> ActivityEvents => _activityEvents.AsReadOnly();

    public static WorkTask Create(
        Guid tenantId,
        string title,
        Guid createdById,
        DateTimeOffset createdAt,
        WorkTaskSource source = WorkTaskSource.Manual,
        WorkTaskPriority priority = WorkTaskPriority.Medium,
        Guid? responsibleUserId = null,
        Guid? responsibleDepartmentId = null,
        Guid? responsibleTeamId = null,
        Guid? parentTaskId = null,
        Guid? typeId = null,
        Guid? categoryId = null,
        Guid? relatedMeetingId = null,
        Guid? relatedAgendaItemId = null,
        Guid? relatedMinutesSectionId = null,
        Guid? relatedDiscussionItemId = null,
        Guid? relatedDecisionId = null,
        Guid? pendingActionItemId = null,
        string? description = null,
        DateTimeOffset? dueDate = null)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Task title is required.");
        }

        var task = new WorkTask
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Description = description?.Trim(),
            Source = source,
            Priority = priority,
            ResponsibleUserId = responsibleUserId,
            ResponsibleDepartmentId = responsibleDepartmentId,
            ResponsibleTeamId = responsibleTeamId,
            ParentTaskId = parentTaskId,
            TypeId = typeId,
            CategoryId = categoryId,
            RelatedMeetingId = relatedMeetingId,
            RelatedAgendaItemId = relatedAgendaItemId,
            RelatedMinutesSectionId = relatedMinutesSectionId,
            RelatedDiscussionItemId = relatedDiscussionItemId,
            RelatedDecisionId = relatedDecisionId,
            PendingActionItemId = pendingActionItemId,
            DueDate = dueDate,
            Status = WorkTaskStatus.Todo
        };
        task.AssignTenant(tenantId);
        task.MarkAsCreated(createdById, createdAt);
        task.RecordActivity(WorkTaskActivityType.Created, createdById, createdAt, "Task created.");
        return task;
    }

    public void UpdateDetails(
        string title,
        string? description,
        WorkTaskPriority priority,
        Guid? typeId,
        Guid? categoryId,
        Guid? responsibleUserId,
        Guid? responsibleDepartmentId,
        Guid? responsibleTeamId,
        DateTimeOffset? startDate,
        DateTimeOffset? dueDate,
        decimal? plannedHours,
        decimal? estimatedHours,
        decimal? actualHours,
        decimal? remainingHours,
        int progressPercent,
        Guid userId,
        DateTimeOffset timestamp)
    {
        EnsureEditable();
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Task title is required.");
        }

        Title = title.Trim();
        Description = description?.Trim();
        Priority = priority;
        TypeId = typeId;
        CategoryId = categoryId;
        ResponsibleUserId = responsibleUserId;
        ResponsibleDepartmentId = responsibleDepartmentId;
        ResponsibleTeamId = responsibleTeamId;
        StartDate = startDate;
        DueDate = dueDate;
        PlannedHours = plannedHours;
        EstimatedHours = estimatedHours;
        ActualHours = actualHours;
        RemainingHours = remainingHours;
        ProgressPercent = Math.Clamp(progressPercent, 0, 100);

        UpdateOverdueFlag(timestamp);
        MarkAsUpdated(userId, timestamp);
        RecordActivity(WorkTaskActivityType.Updated, userId, timestamp, "Task updated.");
    }

    public void SetStatus(WorkTaskStatus status, Guid userId, DateTimeOffset timestamp)
    {
        if (Status == status)
        {
            return;
        }

        var previous = Status;
        Status = status;

        if (status == WorkTaskStatus.Done)
        {
            CompletedAt = timestamp;
            ProgressPercent = 100;
            RecordActivity(WorkTaskActivityType.Completed, userId, timestamp, "Task completed.");
        }
        else if (previous == WorkTaskStatus.Done)
        {
            CompletedAt = null;
            RecordActivity(WorkTaskActivityType.Reopened, userId, timestamp, "Task reopened.");
        }
        else
        {
            RecordActivity(WorkTaskActivityType.StatusChanged, userId, timestamp, $"Status changed from {previous} to {status}.");
        }

        MarkAsUpdated(userId, timestamp);
    }

    public void SetKanbanPosition(Guid? columnId, int orderIndex, Guid userId, DateTimeOffset timestamp)
    {
        KanbanColumnId = columnId;
        KanbanOrderIndex = orderIndex;
        MarkAsUpdated(userId, timestamp);
    }

    public void AssignUser(Guid userId, WorkTaskAssigneeRole role, Guid actorId, DateTimeOffset timestamp)
    {
        if (_assignees.Any(a => a.UserId == userId && a.Role == role))
        {
            return;
        }

        _assignees.Add(WorkTaskAssignee.Create(Id, TenantId, userId, role));
        MarkAsUpdated(actorId, timestamp);
        RecordActivity(WorkTaskActivityType.Assigned, actorId, timestamp, $"User assigned as {role}.");
    }

    public void UnassignUser(Guid userId, WorkTaskAssigneeRole role, Guid actorId, DateTimeOffset timestamp)
    {
        var assignee = _assignees.FirstOrDefault(a => a.UserId == userId && a.Role == role);
        if (assignee is not null)
        {
            _assignees.Remove(assignee);
            MarkAsUpdated(actorId, timestamp);
        }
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
            if (_tags.All(t => t.TagId != tagId))
            {
                _tags.Add(WorkTaskTagAssignment.Create(Id, TenantId, tagId));
            }
        }

        if (removable.Count > 0 || desired.Count > 0)
        {
            MarkAsUpdated(userId, timestamp);
        }
    }

    public WorkTaskChecklistItem AddChecklistItem(string title, int orderIndex, Guid userId, DateTimeOffset timestamp)
    {
        var item = WorkTaskChecklistItem.Create(TenantId, Id, title, orderIndex, userId, timestamp);
        _checklistItems.Add(item);
        MarkAsUpdated(userId, timestamp);
        return item;
    }

    public void AddDependency(Guid relatedTaskId, WorkTaskDependencyType dependencyType, Guid userId, DateTimeOffset timestamp)
    {
        if (relatedTaskId == Id)
        {
            throw new DomainException("Task cannot depend on itself.");
        }

        if (_dependencies.Any(d => d.RelatedTaskId == relatedTaskId && d.DependencyType == dependencyType))
        {
            return;
        }

        _dependencies.Add(WorkTaskDependency.Create(Id, TenantId, relatedTaskId, dependencyType));
        MarkAsUpdated(userId, timestamp);
    }

    public WorkTaskComment AddComment(string content, Guid? mentionedUserId, Guid userId, DateTimeOffset timestamp)
    {
        var comment = WorkTaskComment.Create(TenantId, Id, content, mentionedUserId, userId, timestamp);
        _comments.Add(comment);
        MarkAsUpdated(userId, timestamp);
        RecordActivity(WorkTaskActivityType.Commented, userId, timestamp, "Comment added.");
        return comment;
    }

    public WorkTaskAttachment AddAttachment(string name, string? url, string? storageKey, Guid userId, DateTimeOffset timestamp)
    {
        var attachment = WorkTaskAttachment.Create(TenantId, Id, name, url, storageKey, userId, timestamp);
        _attachments.Add(attachment);
        MarkAsUpdated(userId, timestamp);
        RecordActivity(WorkTaskActivityType.AttachmentAdded, userId, timestamp, $"Attachment added: {name}");
        return attachment;
    }

    public void LinkObject(string objectType, Guid objectId, Guid userId, DateTimeOffset timestamp)
    {
        if (_links.Any(l => l.ObjectType == objectType && l.ObjectId == objectId))
        {
            return;
        }

        _links.Add(WorkTaskLinkedObject.Create(Id, TenantId, objectType, objectId));
        MarkAsUpdated(userId, timestamp);
    }

    public void LinkDocument(Guid meetingDocumentId, Guid userId, DateTimeOffset timestamp)
    {
        if (_documents.Any(d => d.MeetingDocumentId == meetingDocumentId))
        {
            return;
        }

        _documents.Add(WorkTaskDocumentLink.Create(Id, TenantId, meetingDocumentId));
        MarkAsUpdated(userId, timestamp);
    }

    public void ApplySlaPolicy(Guid? slaPolicyId, DateTimeOffset? reminderDate, Guid userId, DateTimeOffset timestamp)
    {
        SlaPolicyId = slaPolicyId;
        ReminderDate = reminderDate;
        MarkAsUpdated(userId, timestamp);
    }

    public void EvaluateSla(DateTimeOffset now, Guid? actorUserId)
    {
        if (DueDate is null || Status is WorkTaskStatus.Done or WorkTaskStatus.Cancelled)
        {
            IsOverdue = false;
            EscalationLevel = SlaEscalationLevel.None;
            return;
        }

        IsOverdue = now > DueDate.Value;
        if (IsOverdue)
        {
            EscalationLevel = SlaEscalationLevel.Escalated;
        }
        else if (ReminderDate.HasValue && now >= ReminderDate.Value)
        {
            EscalationLevel = SlaEscalationLevel.Warning;
        }
        else
        {
            EscalationLevel = SlaEscalationLevel.None;
        }

        if (actorUserId.HasValue)
        {
            MarkAsUpdated(actorUserId.Value, now);
        }
    }

    public void MarkDeleted(Guid userId, DateTimeOffset timestamp)
    {
        RecordActivity(WorkTaskActivityType.Deleted, userId, timestamp, "Task deleted.");
        SoftDelete(userId, timestamp);
    }

    private void UpdateOverdueFlag(DateTimeOffset timestamp)
    {
        if (DueDate.HasValue && Status is not WorkTaskStatus.Done and not WorkTaskStatus.Cancelled)
        {
            IsOverdue = timestamp > DueDate.Value;
        }
    }

    private void EnsureEditable()
    {
        if (Status is WorkTaskStatus.Cancelled)
        {
            throw new DomainException("Cancelled task cannot be edited.");
        }
    }

    private void RecordActivity(WorkTaskActivityType activityType, Guid actorUserId, DateTimeOffset occurredAt, string message)
    {
        _activityEvents.Add(WorkTaskActivityEvent.Create(Id, TenantId, activityType, actorUserId, occurredAt, message));
    }
}
