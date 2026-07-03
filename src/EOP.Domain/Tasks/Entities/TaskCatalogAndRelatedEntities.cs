using EOP.Domain.Tasks.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Tasks.Entities;

public class WorkTaskType : TenantEntity
{
    private WorkTaskType()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; } = true;

    public static WorkTaskType Create(Guid tenantId, string name, string? description, Guid userId, DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Task type name is required.");
        }

        var entity = new WorkTaskType
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Description = description?.Trim()
        };
        entity.AssignTenant(tenantId);
        entity.MarkAsCreated(userId, timestamp);
        return entity;
    }

    public void Update(string name, string? description, bool isActive, Guid userId, DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Task type name is required.");
        }

        Name = name.Trim();
        Description = description?.Trim();
        IsActive = isActive;
        MarkAsUpdated(userId, timestamp);
    }
}

public class WorkTaskCategory : TenantEntity
{
    private WorkTaskCategory()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string? Color { get; private set; }
    public bool IsActive { get; private set; } = true;

    public static WorkTaskCategory Create(Guid tenantId, string name, string? description, string? color, Guid userId, DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Task category name is required.");
        }

        var entity = new WorkTaskCategory
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Description = description?.Trim(),
            Color = color?.Trim()
        };
        entity.AssignTenant(tenantId);
        entity.MarkAsCreated(userId, timestamp);
        return entity;
    }

    public void Update(string name, string? description, string? color, bool isActive, Guid userId, DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Task category name is required.");
        }

        Name = name.Trim();
        Description = description?.Trim();
        Color = color?.Trim();
        IsActive = isActive;
        MarkAsUpdated(userId, timestamp);
    }
}

public class WorkTaskTag : TenantEntity
{
    private WorkTaskTag()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string? Color { get; private set; }
    public bool IsActive { get; private set; } = true;

    public static WorkTaskTag Create(Guid tenantId, string name, string? color, Guid userId, DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Task tag name is required.");
        }

        var entity = new WorkTaskTag
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Color = color?.Trim()
        };
        entity.AssignTenant(tenantId);
        entity.MarkAsCreated(userId, timestamp);
        return entity;
    }

    public void Update(string name, string? color, bool isActive, Guid userId, DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Task tag name is required.");
        }

        Name = name.Trim();
        Color = color?.Trim();
        IsActive = isActive;
        MarkAsUpdated(userId, timestamp);
    }
}

public class WorkTaskTemplate : TenantEntity
{
    private WorkTaskTemplate()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public Guid? TypeId { get; private set; }
    public Guid? CategoryId { get; private set; }
    public WorkTaskPriority DefaultPriority { get; private set; } = WorkTaskPriority.Medium;
    public decimal? DefaultEstimatedHours { get; private set; }
    public string? ChecklistJson { get; private set; }
    public bool IsActive { get; private set; } = true;

    public static WorkTaskTemplate Create(
        Guid tenantId,
        string name,
        string? description,
        Guid? typeId,
        Guid? categoryId,
        WorkTaskPriority defaultPriority,
        decimal? defaultEstimatedHours,
        string? checklistJson,
        Guid userId,
        DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Task template name is required.");
        }

        var entity = new WorkTaskTemplate
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Description = description?.Trim(),
            TypeId = typeId,
            CategoryId = categoryId,
            DefaultPriority = defaultPriority,
            DefaultEstimatedHours = defaultEstimatedHours,
            ChecklistJson = checklistJson
        };
        entity.AssignTenant(tenantId);
        entity.MarkAsCreated(userId, timestamp);
        return entity;
    }

    public void Update(
        string name,
        string? description,
        Guid? typeId,
        Guid? categoryId,
        WorkTaskPriority defaultPriority,
        decimal? defaultEstimatedHours,
        string? checklistJson,
        bool isActive,
        Guid userId,
        DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Task template name is required.");
        }

        Name = name.Trim();
        Description = description?.Trim();
        TypeId = typeId;
        CategoryId = categoryId;
        DefaultPriority = defaultPriority;
        DefaultEstimatedHours = defaultEstimatedHours;
        ChecklistJson = checklistJson;
        IsActive = isActive;
        MarkAsUpdated(userId, timestamp);
    }
}

public class WorkTaskSlaPolicy : TenantEntity
{
    private WorkTaskSlaPolicy()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public int WarningHoursBeforeDue { get; private set; }
    public int EscalationHoursAfterDue { get; private set; }
    public bool IsActive { get; private set; } = true;

    public static WorkTaskSlaPolicy Create(
        Guid tenantId,
        string name,
        string? description,
        int warningHoursBeforeDue,
        int escalationHoursAfterDue,
        Guid userId,
        DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("SLA policy name is required.");
        }

        var entity = new WorkTaskSlaPolicy
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Description = description?.Trim(),
            WarningHoursBeforeDue = warningHoursBeforeDue,
            EscalationHoursAfterDue = escalationHoursAfterDue
        };
        entity.AssignTenant(tenantId);
        entity.MarkAsCreated(userId, timestamp);
        return entity;
    }

    public void Update(
        string name,
        string? description,
        int warningHoursBeforeDue,
        int escalationHoursAfterDue,
        bool isActive,
        Guid userId,
        DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("SLA policy name is required.");
        }

        Name = name.Trim();
        Description = description?.Trim();
        WarningHoursBeforeDue = warningHoursBeforeDue;
        EscalationHoursAfterDue = escalationHoursAfterDue;
        IsActive = isActive;
        MarkAsUpdated(userId, timestamp);
    }
}

public class WorkTaskKanbanColumn : TenantEntity
{
    private WorkTaskKanbanColumn()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public WorkTaskStatus? MappedStatus { get; private set; }
    public int OrderIndex { get; private set; }
    public string? SwimlaneKey { get; private set; }
    public bool IsActive { get; private set; } = true;

    public static WorkTaskKanbanColumn Create(
        Guid tenantId,
        string name,
        WorkTaskStatus? mappedStatus,
        int orderIndex,
        string? swimlaneKey,
        Guid userId,
        DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Kanban column name is required.");
        }

        var entity = new WorkTaskKanbanColumn
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            MappedStatus = mappedStatus,
            OrderIndex = orderIndex,
            SwimlaneKey = swimlaneKey?.Trim()
        };
        entity.AssignTenant(tenantId);
        entity.MarkAsCreated(userId, timestamp);
        return entity;
    }

    public void Update(string name, WorkTaskStatus? mappedStatus, int orderIndex, string? swimlaneKey, bool isActive, Guid userId, DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Kanban column name is required.");
        }

        Name = name.Trim();
        MappedStatus = mappedStatus;
        OrderIndex = orderIndex;
        SwimlaneKey = swimlaneKey?.Trim();
        IsActive = isActive;
        MarkAsUpdated(userId, timestamp);
    }
}

public class WorkTaskAssignee : TenantEntity
{
    private WorkTaskAssignee()
    {
    }

    public Guid TaskId { get; private set; }
    public Guid UserId { get; private set; }
    public WorkTaskAssigneeRole Role { get; private set; }

    public static WorkTaskAssignee Create(Guid taskId, Guid tenantId, Guid userId, WorkTaskAssigneeRole role)
    {
        var entity = new WorkTaskAssignee
        {
            Id = Guid.NewGuid(),
            TaskId = taskId,
            UserId = userId,
            Role = role
        };
        entity.AssignTenant(tenantId);
        return entity;
    }
}

public class WorkTaskTagAssignment : TenantEntity
{
    private WorkTaskTagAssignment()
    {
    }

    public Guid TaskId { get; private set; }
    public Guid TagId { get; private set; }

    public static WorkTaskTagAssignment Create(Guid taskId, Guid tenantId, Guid tagId)
    {
        var entity = new WorkTaskTagAssignment
        {
            Id = Guid.NewGuid(),
            TaskId = taskId,
            TagId = tagId
        };
        entity.AssignTenant(tenantId);
        return entity;
    }
}

public class WorkTaskChecklistItem : TenantEntity
{
    private WorkTaskChecklistItem()
    {
    }

    public Guid TaskId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public bool IsCompleted { get; private set; }
    public int OrderIndex { get; private set; }

    public static WorkTaskChecklistItem Create(Guid tenantId, Guid taskId, string title, int orderIndex, Guid userId, DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Checklist item title is required.");
        }

        var entity = new WorkTaskChecklistItem
        {
            Id = Guid.NewGuid(),
            TaskId = taskId,
            Title = title.Trim(),
            OrderIndex = orderIndex
        };
        entity.AssignTenant(tenantId);
        entity.MarkAsCreated(userId, timestamp);
        return entity;
    }

    public void Toggle(bool isCompleted, Guid userId, DateTimeOffset timestamp)
    {
        IsCompleted = isCompleted;
        MarkAsUpdated(userId, timestamp);
    }

    public void UpdateTitle(string title, int orderIndex, Guid userId, DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Checklist item title is required.");
        }

        Title = title.Trim();
        OrderIndex = orderIndex;
        MarkAsUpdated(userId, timestamp);
    }
}

public class WorkTaskDependency : TenantEntity
{
    private WorkTaskDependency()
    {
    }

    public Guid TaskId { get; private set; }
    public Guid RelatedTaskId { get; private set; }
    public WorkTaskDependencyType DependencyType { get; private set; }

    public static WorkTaskDependency Create(Guid taskId, Guid tenantId, Guid relatedTaskId, WorkTaskDependencyType dependencyType)
    {
        var entity = new WorkTaskDependency
        {
            Id = Guid.NewGuid(),
            TaskId = taskId,
            RelatedTaskId = relatedTaskId,
            DependencyType = dependencyType
        };
        entity.AssignTenant(tenantId);
        return entity;
    }
}

public class WorkTaskComment : TenantEntity
{
    private WorkTaskComment()
    {
    }

    public Guid TaskId { get; private set; }
    public string Content { get; private set; } = string.Empty;
    public Guid? MentionedUserId { get; private set; }

    public static WorkTaskComment Create(Guid tenantId, Guid taskId, string content, Guid? mentionedUserId, Guid userId, DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            throw new DomainException("Comment content is required.");
        }

        var entity = new WorkTaskComment
        {
            Id = Guid.NewGuid(),
            TaskId = taskId,
            Content = content.Trim(),
            MentionedUserId = mentionedUserId
        };
        entity.AssignTenant(tenantId);
        entity.MarkAsCreated(userId, timestamp);
        return entity;
    }
}

public class WorkTaskAttachment : TenantEntity
{
    private WorkTaskAttachment()
    {
    }

    public Guid TaskId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Url { get; private set; }
    public string? StorageKey { get; private set; }

    public static WorkTaskAttachment Create(Guid tenantId, Guid taskId, string name, string? url, string? storageKey, Guid userId, DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Attachment name is required.");
        }

        var entity = new WorkTaskAttachment
        {
            Id = Guid.NewGuid(),
            TaskId = taskId,
            Name = name.Trim(),
            Url = url?.Trim(),
            StorageKey = storageKey?.Trim()
        };
        entity.AssignTenant(tenantId);
        entity.MarkAsCreated(userId, timestamp);
        return entity;
    }
}

public class WorkTaskLinkedObject : TenantEntity
{
    private WorkTaskLinkedObject()
    {
    }

    public Guid TaskId { get; private set; }
    public string ObjectType { get; private set; } = string.Empty;
    public Guid ObjectId { get; private set; }

    public static WorkTaskLinkedObject Create(Guid taskId, Guid tenantId, string objectType, Guid objectId)
    {
        var entity = new WorkTaskLinkedObject
        {
            Id = Guid.NewGuid(),
            TaskId = taskId,
            ObjectType = objectType.Trim(),
            ObjectId = objectId
        };
        entity.AssignTenant(tenantId);
        return entity;
    }
}

public class WorkTaskDocumentLink : TenantEntity
{
    private WorkTaskDocumentLink()
    {
    }

    public Guid TaskId { get; private set; }
    public Guid MeetingDocumentId { get; private set; }

    public static WorkTaskDocumentLink Create(Guid taskId, Guid tenantId, Guid meetingDocumentId)
    {
        var entity = new WorkTaskDocumentLink
        {
            Id = Guid.NewGuid(),
            TaskId = taskId,
            MeetingDocumentId = meetingDocumentId
        };
        entity.AssignTenant(tenantId);
        return entity;
    }
}

public class WorkTaskActivityEvent : TenantEntity
{
    private WorkTaskActivityEvent()
    {
    }

    public Guid TaskId { get; private set; }
    public WorkTaskActivityType ActivityType { get; private set; }
    public Guid ActorUserId { get; private set; }
    public DateTimeOffset OccurredAt { get; private set; }
    public string Message { get; private set; } = string.Empty;

    public static WorkTaskActivityEvent Create(
        Guid taskId,
        Guid tenantId,
        WorkTaskActivityType activityType,
        Guid actorUserId,
        DateTimeOffset occurredAt,
        string message)
    {
        var entity = new WorkTaskActivityEvent
        {
            Id = Guid.NewGuid(),
            TaskId = taskId,
            ActivityType = activityType,
            ActorUserId = actorUserId,
            OccurredAt = occurredAt,
            Message = message.Trim()
        };
        entity.AssignTenant(tenantId);
        return entity;
    }
}

public class WorkTaskChangeHistory : TenantEntity
{
    private WorkTaskChangeHistory()
    {
    }

    public Guid TaskId { get; private set; }
    public string FieldName { get; private set; } = string.Empty;
    public string? OldValue { get; private set; }
    public string? NewValue { get; private set; }
    public Guid ChangedByUserId { get; private set; }
    public DateTimeOffset ChangedAt { get; private set; }

    public static WorkTaskChangeHistory Create(
        Guid tenantId,
        Guid taskId,
        string fieldName,
        string? oldValue,
        string? newValue,
        Guid changedByUserId,
        DateTimeOffset changedAt)
    {
        var entity = new WorkTaskChangeHistory
        {
            Id = Guid.NewGuid(),
            TaskId = taskId,
            FieldName = fieldName.Trim(),
            OldValue = oldValue,
            NewValue = newValue,
            ChangedByUserId = changedByUserId,
            ChangedAt = changedAt
        };
        entity.AssignTenant(tenantId);
        return entity;
    }
}

/// <summary>
/// Integration point for future Workflow Engine (Phase 9+).
/// </summary>
public class WorkTaskWorkflowIntegrationPoint : TenantEntity
{
    private WorkTaskWorkflowIntegrationPoint()
    {
    }

    public Guid TaskId { get; private set; }
    public string IntegrationKey { get; private set; } = string.Empty;
    public string? PayloadJson { get; private set; }
    public bool IsEnabled { get; private set; } = true;

    public static WorkTaskWorkflowIntegrationPoint Create(Guid tenantId, Guid taskId, string integrationKey, string? payloadJson)
    {
        var entity = new WorkTaskWorkflowIntegrationPoint
        {
            Id = Guid.NewGuid(),
            TaskId = taskId,
            IntegrationKey = integrationKey.Trim(),
            PayloadJson = payloadJson
        };
        entity.AssignTenant(tenantId);
        return entity;
    }
}
