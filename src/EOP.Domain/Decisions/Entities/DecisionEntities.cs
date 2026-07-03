using EOP.Domain.Decisions.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Decisions.Entities;

public class Decision : TenantEntity
{
    private readonly List<DecisionStakeholder> _stakeholders = [];
    private readonly List<DecisionReviewCommitteeMember> _reviewCommittee = [];
    private readonly List<DecisionLinkedObject> _links = [];
    private readonly List<DecisionDocumentLink> _documents = [];
    private readonly List<DecisionStateTransition> _transitions = [];
    private readonly List<DecisionApprovalStep> _approvalSteps = [];
    private readonly List<DecisionApprovalRecord> _approvals = [];
    private readonly List<DecisionAuditEvent> _auditEvents = [];

    private Decision()
    {
    }

    public string Title { get; private set; } = string.Empty;
    public string? Summary { get; private set; }
    public string? BusinessJustification { get; private set; }
    public string? ExpectedBenefits { get; private set; }
    public string? Risks { get; private set; }
    public decimal? Cost { get; private set; }
    public decimal? Budget { get; private set; }
    public string? BusinessImpact { get; private set; }
    public string? TechnicalImpact { get; private set; }
    public DateTimeOffset? DueDate { get; private set; }
    public DateTimeOffset? ReviewDate { get; private set; }

    public DecisionStatus Status { get; private set; } = DecisionStatus.Draft;
    public DecisionPriority Priority { get; private set; } = DecisionPriority.Medium;
    public DecisionApprovalMode ApprovalMode { get; private set; } = DecisionApprovalMode.Single;

    public Guid OwnerUserId { get; private set; }
    public Guid? SponsorUserId { get; private set; }
    public Guid? ResponsibleDepartmentId { get; private set; }
    public Guid? CommitteeId { get; private set; }

    // Primary relationships (optional)
    public Guid? RelatedMeetingId { get; private set; }
    public Guid? RelatedAgendaItemId { get; private set; }
    public Guid? RelatedMinutesSectionId { get; private set; }
    public Guid? RelatedDiscussionItemId { get; private set; }

    public IReadOnlyCollection<DecisionStakeholder> Stakeholders => _stakeholders.AsReadOnly();
    public IReadOnlyCollection<DecisionReviewCommitteeMember> ReviewCommittee => _reviewCommittee.AsReadOnly();
    public IReadOnlyCollection<DecisionLinkedObject> Links => _links.AsReadOnly();
    public IReadOnlyCollection<DecisionDocumentLink> Documents => _documents.AsReadOnly();
    public IReadOnlyCollection<DecisionStateTransition> StateTransitions => _transitions.AsReadOnly();
    public IReadOnlyCollection<DecisionApprovalStep> ApprovalSteps => _approvalSteps.AsReadOnly();
    public IReadOnlyCollection<DecisionApprovalRecord> Approvals => _approvals.AsReadOnly();
    public IReadOnlyCollection<DecisionAuditEvent> AuditEvents => _auditEvents.AsReadOnly();

    public static Decision CreateDraft(
        Guid tenantId,
        string title,
        Guid ownerUserId,
        Guid createdById,
        DateTimeOffset createdAt,
        DecisionPriority priority = DecisionPriority.Medium,
        DecisionApprovalMode approvalMode = DecisionApprovalMode.Single,
        Guid? sponsorUserId = null,
        Guid? responsibleDepartmentId = null,
        Guid? committeeId = null,
        Guid? relatedMeetingId = null,
        Guid? relatedAgendaItemId = null,
        Guid? relatedMinutesSectionId = null,
        Guid? relatedDiscussionItemId = null,
        string? summary = null)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Decision title is required.");
        }

        var decision = new Decision
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            OwnerUserId = ownerUserId,
            SponsorUserId = sponsorUserId,
            ResponsibleDepartmentId = responsibleDepartmentId,
            CommitteeId = committeeId,
            Priority = priority,
            ApprovalMode = approvalMode,
            RelatedMeetingId = relatedMeetingId,
            RelatedAgendaItemId = relatedAgendaItemId,
            RelatedMinutesSectionId = relatedMinutesSectionId,
            RelatedDiscussionItemId = relatedDiscussionItemId,
            Summary = string.IsNullOrWhiteSpace(summary) ? null : summary.Trim()
        };
        decision.AssignTenant(tenantId);
        decision.MarkAsCreated(createdById, createdAt);
        decision.AppendAudit(DecisionApprovalAction.Created, createdById, createdAt, "Decision created.");
        return decision;
    }

    public void UpdateDetails(
        string title,
        string? summary,
        DecisionPriority priority,
        Guid ownerUserId,
        Guid? sponsorUserId,
        Guid? responsibleDepartmentId,
        Guid? committeeId,
        string? businessJustification,
        string? expectedBenefits,
        string? risks,
        decimal? cost,
        decimal? budget,
        string? businessImpact,
        string? technicalImpact,
        DateTimeOffset? dueDate,
        DateTimeOffset? reviewDate,
        Guid userId,
        DateTimeOffset timestamp)
    {
        EnsureEditable();
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Decision title is required.");
        }

        Title = title.Trim();
        Summary = summary?.Trim();
        Priority = priority;
        OwnerUserId = ownerUserId;
        SponsorUserId = sponsorUserId;
        ResponsibleDepartmentId = responsibleDepartmentId;
        CommitteeId = committeeId;
        BusinessJustification = businessJustification?.Trim();
        ExpectedBenefits = expectedBenefits?.Trim();
        Risks = risks?.Trim();
        Cost = cost;
        Budget = budget;
        BusinessImpact = businessImpact?.Trim();
        TechnicalImpact = technicalImpact?.Trim();
        DueDate = dueDate;
        ReviewDate = reviewDate;

        MarkAsUpdated(userId, timestamp);
        AppendAudit(DecisionApprovalAction.Updated, userId, timestamp, "Decision updated.");
    }

    public void ConfigureApprovalMode(
        DecisionApprovalMode mode,
        IReadOnlyList<DecisionApprovalStepDefinition> steps,
        Guid userId,
        DateTimeOffset timestamp)
    {
        EnsureEditable();

        ApprovalMode = mode;
        _approvalSteps.Clear();
        _approvals.Clear();

        if (mode == DecisionApprovalMode.Single)
        {
            // no explicit steps required; approval can be direct
            MarkAsUpdated(userId, timestamp);
            AppendAudit(DecisionApprovalAction.Updated, userId, timestamp, "Approval mode set to Single.");
            return;
        }

        if (steps.Count == 0)
        {
            throw new DomainException("Approval steps are required for multi-level approval.");
        }

        foreach (var step in steps.OrderBy(s => s.Level).ThenBy(s => s.ParallelGroup))
        {
            _approvalSteps.Add(DecisionApprovalStep.Create(Id, TenantId, step.Level, step.ParallelGroup, step.ApproverUserId));
        }

        MarkAsUpdated(userId, timestamp);
        AppendAudit(DecisionApprovalAction.Updated, userId, timestamp, "Approval steps configured.");
    }

    public void Propose(Guid userId, DateTimeOffset timestamp)
    {
        if (Status != DecisionStatus.Draft)
        {
            throw new DomainException("Only a draft decision can be proposed.");
        }

        TransitionTo(DecisionStatus.Proposed, userId, timestamp, "Decision proposed.");
        AppendAudit(DecisionApprovalAction.Proposed, userId, timestamp, "Decision proposed.");
    }

    public void Approve(Guid approverUserId, DateTimeOffset timestamp, string? note = null)
    {
        if (Status != DecisionStatus.Proposed)
        {
            throw new DomainException("Only a proposed decision can be approved.");
        }

        RecordApproval(approverUserId, timestamp, isApproved: true, note);

        if (ApprovalMode == DecisionApprovalMode.Single)
        {
            TransitionTo(DecisionStatus.Approved, approverUserId, timestamp, "Decision approved.");
            AppendAudit(DecisionApprovalAction.Approved, approverUserId, timestamp, note ?? "Decision approved.");
            return;
        }

        if (AreAllRequiredStepsApproved())
        {
            TransitionTo(DecisionStatus.Approved, approverUserId, timestamp, "Decision approved.");
            AppendAudit(DecisionApprovalAction.Approved, approverUserId, timestamp, note ?? "Decision approved.");
        }
    }

    public void Reject(Guid approverUserId, DateTimeOffset timestamp, string reason)
    {
        if (Status != DecisionStatus.Proposed)
        {
            throw new DomainException("Only a proposed decision can be rejected.");
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new DomainException("Rejection reason is required.");
        }

        RecordApproval(approverUserId, timestamp, isApproved: false, reason.Trim());
        TransitionTo(DecisionStatus.Rejected, approverUserId, timestamp, "Decision rejected.");
        AppendAudit(DecisionApprovalAction.Rejected, approverUserId, timestamp, reason.Trim());
    }

    public void Cancel(Guid userId, DateTimeOffset timestamp, string reason)
    {
        if (Status is DecisionStatus.Archived)
        {
            throw new DomainException("Archived decision cannot be cancelled.");
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new DomainException("Cancellation reason is required.");
        }

        TransitionTo(DecisionStatus.Cancelled, userId, timestamp, "Decision cancelled.");
        AppendAudit(DecisionApprovalAction.Cancelled, userId, timestamp, reason.Trim());
    }

    public void Archive(Guid userId, DateTimeOffset timestamp)
    {
        if (Status is DecisionStatus.Draft)
        {
            throw new DomainException("Draft decision cannot be archived.");
        }

        TransitionTo(DecisionStatus.Archived, userId, timestamp, "Decision archived.");
        AppendAudit(DecisionApprovalAction.Archived, userId, timestamp, "Decision archived.");
    }

    public void MarkReviewed(Guid userId, DateTimeOffset timestamp, string? note = null)
    {
        if (Status != DecisionStatus.Approved)
        {
            throw new DomainException("Only an approved decision can be reviewed.");
        }

        AppendAudit(DecisionApprovalAction.Reviewed, userId, timestamp, note ?? "Decision reviewed.");
        MarkAsUpdated(userId, timestamp);
    }

    public void SetPrimaryLinks(
        Guid? meetingId,
        Guid? agendaItemId,
        Guid? minutesSectionId,
        Guid? discussionItemId,
        Guid userId,
        DateTimeOffset timestamp)
    {
        EnsureEditable();
        RelatedMeetingId = meetingId;
        RelatedAgendaItemId = agendaItemId;
        RelatedMinutesSectionId = minutesSectionId;
        RelatedDiscussionItemId = discussionItemId;
        MarkAsUpdated(userId, timestamp);
        AppendAudit(DecisionApprovalAction.Updated, userId, timestamp, "Primary links updated.");
    }

    public void AddStakeholder(Guid stakeholderUserId, Guid userId, DateTimeOffset timestamp)
    {
        if (_stakeholders.Any(s => s.UserId == stakeholderUserId))
        {
            return;
        }
        _stakeholders.Add(DecisionStakeholder.Create(Id, TenantId, stakeholderUserId));
        MarkAsUpdated(userId, timestamp);
    }

    public void RemoveStakeholder(Guid stakeholderUserId, Guid userId, DateTimeOffset timestamp)
    {
        var stakeholder = _stakeholders.FirstOrDefault(s => s.UserId == stakeholderUserId);
        if (stakeholder is not null)
        {
            _stakeholders.Remove(stakeholder);
            MarkAsUpdated(userId, timestamp);
        }
    }

    public void LinkObject(string objectType, Guid objectId, Guid userId, DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(objectType))
        {
            throw new DomainException("Linked object type is required.");
        }
        if (_links.Any(l => l.ObjectType == objectType.Trim() && l.ObjectId == objectId))
        {
            return;
        }
        _links.Add(DecisionLinkedObject.Create(Id, TenantId, objectType.Trim(), objectId));
        MarkAsUpdated(userId, timestamp);
    }

    public void UnlinkObject(string objectType, Guid objectId, Guid userId, DateTimeOffset timestamp)
    {
        var link = _links.FirstOrDefault(l => l.ObjectType == objectType && l.ObjectId == objectId);
        if (link is not null)
        {
            _links.Remove(link);
            MarkAsUpdated(userId, timestamp);
        }
    }

    public void LinkMeetingDocument(Guid meetingDocumentId, Guid userId, DateTimeOffset timestamp)
    {
        if (_documents.Any(d => d.MeetingDocumentId == meetingDocumentId))
        {
            return;
        }
        _documents.Add(DecisionDocumentLink.Create(Id, TenantId, meetingDocumentId));
        MarkAsUpdated(userId, timestamp);
    }

    private void EnsureEditable()
    {
        if (Status is DecisionStatus.Approved or DecisionStatus.Rejected or DecisionStatus.Cancelled or DecisionStatus.Archived)
        {
            throw new DomainException("Decision cannot be edited in its current state.");
        }
    }

    private void TransitionTo(DecisionStatus newStatus, Guid userId, DateTimeOffset timestamp, string reason)
    {
        if (Status == newStatus)
        {
            return;
        }

        var transition = DecisionStateTransition.Create(Id, TenantId, Status, newStatus, reason, userId, timestamp);
        _transitions.Add(transition);
        Status = newStatus;
        MarkAsUpdated(userId, timestamp);
    }

    private void RecordApproval(Guid approverUserId, DateTimeOffset timestamp, bool isApproved, string? note)
    {
        // prevent duplicate records by same approver while keeping history simple
        if (_approvals.Any(a => a.ApproverUserId == approverUserId && a.DecisionId == Id))
        {
            return;
        }

        if (ApprovalMode != DecisionApprovalMode.Single)
        {
            // must match at least one required step approver
            if (!_approvalSteps.Any(s => s.ApproverUserId == approverUserId))
            {
                throw new DomainException("User is not an approver for this decision.");
            }
        }

        _approvals.Add(DecisionApprovalRecord.Create(Id, TenantId, approverUserId, isApproved, note, timestamp));
        MarkAsUpdated(approverUserId, timestamp);
    }

    private bool AreAllRequiredStepsApproved()
    {
        if (_approvalSteps.Count == 0)
        {
            return false;
        }

        // If any rejection exists, treat as not approvable (status changes handle it)
        if (_approvals.Any(a => a.IsApproved == false))
        {
            return false;
        }

        if (ApprovalMode == DecisionApprovalMode.MultiLevelSequential)
        {
            var requiredApprovers = _approvalSteps.Select(s => s.ApproverUserId).Distinct().ToHashSet();
            var approvedApprovers = _approvals.Where(a => a.IsApproved).Select(a => a.ApproverUserId).Distinct().ToHashSet();
            return requiredApprovers.SetEquals(approvedApprovers);
        }

        // Parallel: each parallel group requires all its members; simplified as all steps approved
        var allApprovers = _approvalSteps.Select(s => s.ApproverUserId).Distinct().ToHashSet();
        var approved = _approvals.Where(a => a.IsApproved).Select(a => a.ApproverUserId).Distinct().ToHashSet();
        return allApprovers.SetEquals(approved);
    }

    private void AppendAudit(DecisionApprovalAction action, Guid actorUserId, DateTimeOffset occurredAt, string message)
    {
        _auditEvents.Add(DecisionAuditEvent.Create(Id, TenantId, action, actorUserId, occurredAt, message));
    }
}

public sealed record DecisionApprovalStepDefinition(int Level, int ParallelGroup, Guid ApproverUserId);

public class DecisionType : TenantEntity
{
    private DecisionType()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public bool IsActive { get; private set; } = true;

    public static DecisionType Create(Guid tenantId, string name, string code, Guid createdById, DateTimeOffset createdAt)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Decision type name is required.");
        if (string.IsNullOrWhiteSpace(code)) throw new DomainException("Decision type code is required.");
        var type = new DecisionType { Id = Guid.NewGuid(), Name = name.Trim(), Code = code.Trim(), IsActive = true };
        type.AssignTenant(tenantId);
        type.MarkAsCreated(createdById, createdAt);
        return type;
    }

    public void Update(string name, string code, bool isActive, Guid userId, DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Decision type name is required.");
        if (string.IsNullOrWhiteSpace(code)) throw new DomainException("Decision type code is required.");
        Name = name.Trim();
        Code = code.Trim();
        IsActive = isActive;
        MarkAsUpdated(userId, timestamp);
    }
}

public class DecisionCategory : TenantEntity
{
    private DecisionCategory()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public string? Color { get; private set; }
    public bool IsActive { get; private set; } = true;

    public static DecisionCategory Create(Guid tenantId, string name, string code, Guid createdById, DateTimeOffset createdAt, string? color = null)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Decision category name is required.");
        if (string.IsNullOrWhiteSpace(code)) throw new DomainException("Decision category code is required.");
        var category = new DecisionCategory { Id = Guid.NewGuid(), Name = name.Trim(), Code = code.Trim(), Color = color?.Trim(), IsActive = true };
        category.AssignTenant(tenantId);
        category.MarkAsCreated(createdById, createdAt);
        return category;
    }

    public void Update(string name, string code, string? color, bool isActive, Guid userId, DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Decision category name is required.");
        if (string.IsNullOrWhiteSpace(code)) throw new DomainException("Decision category code is required.");
        Name = name.Trim();
        Code = code.Trim();
        Color = color?.Trim();
        IsActive = isActive;
        MarkAsUpdated(userId, timestamp);
    }
}

public class DecisionStakeholder : BaseEntity
{
    private DecisionStakeholder()
    {
    }

    public Guid DecisionId { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid UserId { get; private set; }

    public static DecisionStakeholder Create(Guid decisionId, Guid tenantId, Guid userId) =>
        new()
        {
            Id = Guid.NewGuid(),
            DecisionId = decisionId,
            TenantId = tenantId,
            UserId = userId
        };
}

public class DecisionReviewCommitteeMember : BaseEntity
{
    private DecisionReviewCommitteeMember()
    {
    }

    public Guid DecisionId { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid UserId { get; private set; }

    public static DecisionReviewCommitteeMember Create(Guid decisionId, Guid tenantId, Guid userId) =>
        new()
        {
            Id = Guid.NewGuid(),
            DecisionId = decisionId,
            TenantId = tenantId,
            UserId = userId
        };
}

public class DecisionLinkedObject : BaseEntity
{
    private DecisionLinkedObject()
    {
    }

    public Guid DecisionId { get; private set; }
    public Guid TenantId { get; private set; }
    public string ObjectType { get; private set; } = string.Empty;
    public Guid ObjectId { get; private set; }

    public static DecisionLinkedObject Create(Guid decisionId, Guid tenantId, string objectType, Guid objectId) =>
        new()
        {
            Id = Guid.NewGuid(),
            DecisionId = decisionId,
            TenantId = tenantId,
            ObjectType = objectType,
            ObjectId = objectId
        };
}

public class DecisionDocumentLink : BaseEntity
{
    private DecisionDocumentLink()
    {
    }

    public Guid DecisionId { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid MeetingDocumentId { get; private set; }

    public static DecisionDocumentLink Create(Guid decisionId, Guid tenantId, Guid meetingDocumentId) =>
        new()
        {
            Id = Guid.NewGuid(),
            DecisionId = decisionId,
            TenantId = tenantId,
            MeetingDocumentId = meetingDocumentId
        };
}

public class DecisionStateTransition : BaseEntity
{
    private DecisionStateTransition()
    {
    }

    public Guid DecisionId { get; private set; }
    public Guid TenantId { get; private set; }
    public DecisionStatus FromStatus { get; private set; }
    public DecisionStatus ToStatus { get; private set; }
    public string Reason { get; private set; } = string.Empty;
    public Guid ActorUserId { get; private set; }
    public DateTimeOffset OccurredAt { get; private set; }

    public static DecisionStateTransition Create(
        Guid decisionId,
        Guid tenantId,
        DecisionStatus from,
        DecisionStatus to,
        string reason,
        Guid actorUserId,
        DateTimeOffset occurredAt) =>
        new()
        {
            Id = Guid.NewGuid(),
            DecisionId = decisionId,
            TenantId = tenantId,
            FromStatus = from,
            ToStatus = to,
            Reason = reason,
            ActorUserId = actorUserId,
            OccurredAt = occurredAt
        };
}

public class DecisionApprovalStep : BaseEntity
{
    private DecisionApprovalStep()
    {
    }

    public Guid DecisionId { get; private set; }
    public Guid TenantId { get; private set; }
    public int Level { get; private set; }
    public int ParallelGroup { get; private set; }
    public Guid ApproverUserId { get; private set; }

    public static DecisionApprovalStep Create(Guid decisionId, Guid tenantId, int level, int parallelGroup, Guid approverUserId)
    {
        if (level <= 0) throw new DomainException("Approval level must be positive.");
        if (parallelGroup < 0) throw new DomainException("Parallel group cannot be negative.");
        return new DecisionApprovalStep
        {
            Id = Guid.NewGuid(),
            DecisionId = decisionId,
            TenantId = tenantId,
            Level = level,
            ParallelGroup = parallelGroup,
            ApproverUserId = approverUserId
        };
    }
}

public class DecisionApprovalRecord : BaseEntity
{
    private DecisionApprovalRecord()
    {
    }

    public Guid DecisionId { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid ApproverUserId { get; private set; }
    public bool IsApproved { get; private set; }
    public string? Note { get; private set; }
    public DateTimeOffset OccurredAt { get; private set; }

    public static DecisionApprovalRecord Create(
        Guid decisionId,
        Guid tenantId,
        Guid approverUserId,
        bool isApproved,
        string? note,
        DateTimeOffset occurredAt) =>
        new()
        {
            Id = Guid.NewGuid(),
            DecisionId = decisionId,
            TenantId = tenantId,
            ApproverUserId = approverUserId,
            IsApproved = isApproved,
            Note = note?.Trim(),
            OccurredAt = occurredAt
        };
}

public class DecisionAuditEvent : BaseEntity
{
    private DecisionAuditEvent()
    {
    }

    public Guid DecisionId { get; private set; }
    public Guid TenantId { get; private set; }
    public DecisionApprovalAction Action { get; private set; }
    public Guid ActorUserId { get; private set; }
    public DateTimeOffset OccurredAt { get; private set; }
    public string Message { get; private set; } = string.Empty;

    public static DecisionAuditEvent Create(
        Guid decisionId,
        Guid tenantId,
        DecisionApprovalAction action,
        Guid actorUserId,
        DateTimeOffset occurredAt,
        string message) =>
        new()
        {
            Id = Guid.NewGuid(),
            DecisionId = decisionId,
            TenantId = tenantId,
            Action = action,
            ActorUserId = actorUserId,
            OccurredAt = occurredAt,
            Message = message.Trim()
        };
}

