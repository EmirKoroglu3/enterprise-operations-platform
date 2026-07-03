using EOP.Domain.Workflows.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Workflows.Entities;

public sealed class WorkflowDesignerSnapshot : TenantEntity
{
    private WorkflowDesignerSnapshot()
    {
    }

    public Guid WorkflowVersionId { get; private set; }
    public Guid UserId { get; private set; }
    public int RevisionNumber { get; private set; }
    public string GraphJson { get; private set; } = string.Empty;
    public string? ChangeSummary { get; private set; }
    public bool IsAutoSave { get; private set; }

    public static WorkflowDesignerSnapshot Create(
        Guid tenantId,
        Guid workflowVersionId,
        Guid userId,
        int revisionNumber,
        string graphJson,
        bool isAutoSave,
        string? changeSummary,
        DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(graphJson)) throw new DomainException("Designer graph JSON is required.");

        var entity = new WorkflowDesignerSnapshot
        {
            Id = Guid.NewGuid(),
            WorkflowVersionId = workflowVersionId,
            UserId = userId,
            RevisionNumber = revisionNumber,
            GraphJson = graphJson,
            IsAutoSave = isAutoSave,
            ChangeSummary = changeSummary?.Trim()
        };
        entity.AssignTenant(tenantId);
        entity.MarkAsCreated(userId, timestamp);
        return entity;
    }
}

public sealed class WorkflowSimulationSession : TenantEntity
{
    private WorkflowSimulationSession()
    {
    }

    public Guid WorkflowVersionId { get; private set; }
    public Guid UserId { get; private set; }
    public WorkflowSimulationStatus Status { get; private set; } = WorkflowSimulationStatus.Pending;
    public int CurrentStepIndex { get; private set; }
    public string TimelineJson { get; private set; } = "[]";
    public DateTimeOffset? StartedAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }

    public static WorkflowSimulationSession Create(
        Guid tenantId,
        Guid workflowVersionId,
        Guid userId,
        string timelineJson,
        DateTimeOffset timestamp)
    {
        var entity = new WorkflowSimulationSession
        {
            Id = Guid.NewGuid(),
            WorkflowVersionId = workflowVersionId,
            UserId = userId,
            TimelineJson = timelineJson,
            Status = WorkflowSimulationStatus.Running,
            CurrentStepIndex = 0,
            StartedAt = timestamp
        };
        entity.AssignTenant(tenantId);
        entity.MarkAsCreated(userId, timestamp);
        return entity;
    }

    public void AdvanceStep(int stepIndex, Guid userId, DateTimeOffset timestamp)
    {
        CurrentStepIndex = stepIndex;
        MarkAsUpdated(userId, timestamp);
    }

    public void Complete(Guid userId, DateTimeOffset timestamp)
    {
        Status = WorkflowSimulationStatus.Completed;
        CompletedAt = timestamp;
        MarkAsUpdated(userId, timestamp);
    }

    public void Cancel(Guid userId, DateTimeOffset timestamp)
    {
        Status = WorkflowSimulationStatus.Cancelled;
        CompletedAt = timestamp;
        MarkAsUpdated(userId, timestamp);
    }
}
