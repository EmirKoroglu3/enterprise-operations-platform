using System.Text.Json;
using EOP.Domain.Workflows.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Workflows.Entities;

public sealed class WorkflowCategory : TenantEntity
{
    private WorkflowCategory()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public string? Color { get; private set; }
    public bool IsActive { get; private set; } = true;

    public static WorkflowCategory Create(Guid tenantId, string name, string code, string? color, Guid userId, DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Workflow category name is required.");
        if (string.IsNullOrWhiteSpace(code)) throw new DomainException("Workflow category code is required.");

        var entity = new WorkflowCategory
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Code = code.Trim(),
            Color = color?.Trim()
        };
        entity.AssignTenant(tenantId);
        entity.MarkAsCreated(userId, timestamp);
        return entity;
    }

    public void Update(string name, string code, string? color, bool isActive, Guid userId, DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Workflow category name is required.");
        if (string.IsNullOrWhiteSpace(code)) throw new DomainException("Workflow category code is required.");

        Name = name.Trim();
        Code = code.Trim();
        Color = color?.Trim();
        IsActive = isActive;
        MarkAsUpdated(userId, timestamp);
    }
}

public sealed class WorkflowTemplate : TenantEntity
{
    private WorkflowTemplate()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public Guid? CategoryId { get; private set; }
    public string? DefinitionJson { get; private set; }
    public string? GraphJson { get; private set; }
    public WorkflowTemplateScope Scope { get; private set; } = WorkflowTemplateScope.Tenant;
    public Guid? CompanyId { get; private set; }
    public Guid? DepartmentId { get; private set; }
    public bool IsSystem { get; private set; }
    public Guid? SourceWorkflowDefinitionId { get; private set; }
    public bool IsActive { get; private set; } = true;

    public static WorkflowTemplate Create(
        Guid tenantId,
        string name,
        string? description,
        Guid? categoryId,
        string? definitionJson,
        string? graphJson,
        WorkflowTemplateScope scope,
        Guid? companyId,
        Guid? departmentId,
        bool isSystem,
        Guid? sourceWorkflowDefinitionId,
        Guid userId,
        DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Workflow template name is required.");

        var entity = new WorkflowTemplate
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Description = description?.Trim(),
            CategoryId = categoryId,
            DefinitionJson = definitionJson,
            GraphJson = graphJson,
            Scope = scope,
            CompanyId = companyId,
            DepartmentId = departmentId,
            IsSystem = isSystem,
            SourceWorkflowDefinitionId = sourceWorkflowDefinitionId
        };
        entity.AssignTenant(tenantId);
        entity.MarkAsCreated(userId, timestamp);
        return entity;
    }

    public void Update(
        string name,
        string? description,
        Guid? categoryId,
        string? definitionJson,
        string? graphJson,
        WorkflowTemplateScope scope,
        Guid? companyId,
        Guid? departmentId,
        bool isSystem,
        bool isActive,
        Guid userId,
        DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Workflow template name is required.");
        Name = name.Trim();
        Description = description?.Trim();
        CategoryId = categoryId;
        DefinitionJson = definitionJson;
        GraphJson = graphJson;
        Scope = scope;
        CompanyId = companyId;
        DepartmentId = departmentId;
        IsSystem = isSystem;
        IsActive = isActive;
        MarkAsUpdated(userId, timestamp);
    }
}

public sealed class WorkflowDefinition : TenantEntity
{
    private readonly List<WorkflowVersion> _versions = [];

    private WorkflowDefinition()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public Guid? CategoryId { get; private set; }
    public bool IsActive { get; private set; } = true;
    public Guid? PublishedVersionId { get; private set; }

    public IReadOnlyCollection<WorkflowVersion> Versions => _versions.AsReadOnly();

    public static WorkflowDefinition Create(
        Guid tenantId,
        string name,
        string code,
        string? description,
        Guid? categoryId,
        Guid userId,
        DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Workflow name is required.");
        if (string.IsNullOrWhiteSpace(code)) throw new DomainException("Workflow code is required.");

        var wf = new WorkflowDefinition
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Code = code.Trim(),
            Description = description?.Trim(),
            CategoryId = categoryId
        };
        wf.AssignTenant(tenantId);
        wf.MarkAsCreated(userId, timestamp);
        return wf;
    }

    public WorkflowVersion CreateDraftVersion(string? changelog, Guid userId, DateTimeOffset timestamp)
    {
        EnsureActive();
        var next = _versions.Count == 0 ? 1 : _versions.Max(v => v.VersionNumber) + 1;
        var version = WorkflowVersion.CreateDraft(TenantId, Id, next, changelog, userId, timestamp);
        _versions.Add(version);
        MarkAsUpdated(userId, timestamp);
        return version;
    }

    public void PublishVersion(Guid versionId, Guid userId, DateTimeOffset timestamp)
    {
        EnsureActive();
        var version = _versions.FirstOrDefault(v => v.Id == versionId)
            ?? throw new DomainException("Workflow version not found.");
        version.Publish(userId, timestamp);
        PublishedVersionId = versionId;
        MarkAsUpdated(userId, timestamp);
    }

    public void SetActive(bool isActive, Guid userId, DateTimeOffset timestamp)
    {
        IsActive = isActive;
        MarkAsUpdated(userId, timestamp);
    }

    public void Update(string name, string code, string? description, Guid? categoryId, bool isActive, Guid userId, DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Workflow name is required.");
        if (string.IsNullOrWhiteSpace(code)) throw new DomainException("Workflow code is required.");
        Name = name.Trim();
        Code = code.Trim();
        Description = description?.Trim();
        CategoryId = categoryId;
        IsActive = isActive;
        MarkAsUpdated(userId, timestamp);
    }

    private void EnsureActive()
    {
        if (!IsActive) throw new DomainException("Inactive workflow cannot be modified.");
    }
}

public sealed class WorkflowVersion : TenantEntity
{
    private readonly List<WorkflowNode> _nodes = [];
    private readonly List<WorkflowEdge> _edges = [];

    private WorkflowVersion()
    {
    }

    public Guid WorkflowDefinitionId { get; private set; }
    public int VersionNumber { get; private set; }
    public WorkflowLifecycleState State { get; private set; } = WorkflowLifecycleState.Draft;
    public string? Changelog { get; private set; }
    public bool IsActive { get; private set; } = true;

    public IReadOnlyCollection<WorkflowNode> Nodes => _nodes.AsReadOnly();
    public IReadOnlyCollection<WorkflowEdge> Edges => _edges.AsReadOnly();

    public static WorkflowVersion CreateDraft(
        Guid tenantId,
        Guid workflowDefinitionId,
        int versionNumber,
        string? changelog,
        Guid userId,
        DateTimeOffset timestamp)
    {
        var v = new WorkflowVersion
        {
            Id = Guid.NewGuid(),
            WorkflowDefinitionId = workflowDefinitionId,
            VersionNumber = versionNumber,
            State = WorkflowLifecycleState.Draft,
            Changelog = changelog?.Trim()
        };
        v.AssignTenant(tenantId);
        v.MarkAsCreated(userId, timestamp);
        return v;
    }

    public void Publish(Guid userId, DateTimeOffset timestamp)
    {
        if (State == WorkflowLifecycleState.Published) return;
        EnsureHasStartAndEnd();
        State = WorkflowLifecycleState.Published;
        MarkAsUpdated(userId, timestamp);
    }

    public void SetActive(bool isActive, Guid userId, DateTimeOffset timestamp)
    {
        IsActive = isActive;
        MarkAsUpdated(userId, timestamp);
    }

    public void Archive(Guid userId, DateTimeOffset timestamp)
    {
        if (State == WorkflowLifecycleState.Draft)
        {
            throw new DomainException("Draft versions cannot be archived. Publish or delete instead.");
        }

        State = WorkflowLifecycleState.Archived;
        MarkAsUpdated(userId, timestamp);
    }

    public WorkflowNode AddNode(
        WorkflowNodeType type,
        string name,
        string? configJson,
        double? positionX,
        double? positionY,
        double? width,
        double? height,
        Guid userId,
        DateTimeOffset timestamp)
    {
        EnsureDraft();
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Node name is required.");
        var node = WorkflowNode.Create(TenantId, Id, type, name, configJson, positionX, positionY, width, height, userId, timestamp);
        _nodes.Add(node);
        MarkAsUpdated(userId, timestamp);
        return node;
    }

    public WorkflowEdge AddEdge(Guid fromNodeId, Guid toNodeId, WorkflowEdgeType edgeType, string? conditionExpression, Guid userId, DateTimeOffset timestamp)
    {
        EnsureDraft();
        if (_nodes.All(n => n.Id != fromNodeId) || _nodes.All(n => n.Id != toNodeId))
        {
            throw new DomainException("Edge nodes must exist in this workflow version.");
        }

        var edge = WorkflowEdge.Create(TenantId, Id, fromNodeId, toNodeId, edgeType, conditionExpression, userId, timestamp);
        _edges.Add(edge);
        MarkAsUpdated(userId, timestamp);
        return edge;
    }

    public void RemoveNode(Guid nodeId, Guid userId, DateTimeOffset timestamp)
    {
        EnsureDraft();
        var node = _nodes.FirstOrDefault(n => n.Id == nodeId);
        if (node is null) return;
        _nodes.Remove(node);
        _edges.RemoveAll(e => e.FromNodeId == nodeId || e.ToNodeId == nodeId);
        MarkAsUpdated(userId, timestamp);
    }

    public void RemoveEdge(Guid edgeId, Guid userId, DateTimeOffset timestamp)
    {
        EnsureDraft();
        var edge = _edges.FirstOrDefault(e => e.Id == edgeId);
        if (edge is null) return;
        _edges.Remove(edge);
        MarkAsUpdated(userId, timestamp);
    }

    private void EnsureDraft()
    {
        if (State != WorkflowLifecycleState.Draft)
        {
            throw new DomainException("Only draft workflow versions can be modified.");
        }
    }

    private void EnsureHasStartAndEnd()
    {
        if (_nodes.All(n => n.NodeType != WorkflowNodeType.Start))
        {
            throw new DomainException("Workflow must have a Start node.");
        }

        if (_nodes.All(n => n.NodeType != WorkflowNodeType.End))
        {
            throw new DomainException("Workflow must have an End node.");
        }
    }
}

public sealed class WorkflowNode : TenantEntity
{
    private WorkflowNode()
    {
    }

    public Guid WorkflowVersionId { get; private set; }
    public WorkflowNodeType NodeType { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? ConfigJson { get; private set; }
    public double? PositionX { get; private set; }
    public double? PositionY { get; private set; }
    public double? Width { get; private set; }
    public double? Height { get; private set; }
    public bool IsActive { get; private set; } = true;

    public static WorkflowNode Create(
        Guid tenantId,
        Guid workflowVersionId,
        WorkflowNodeType nodeType,
        string name,
        string? configJson,
        double? positionX,
        double? positionY,
        double? width,
        double? height,
        Guid userId,
        DateTimeOffset timestamp)
    {
        var node = new WorkflowNode
        {
            Id = Guid.NewGuid(),
            WorkflowVersionId = workflowVersionId,
            NodeType = nodeType,
            Name = name.Trim(),
            ConfigJson = NormalizeJsonOrNull(configJson),
            PositionX = positionX,
            PositionY = positionY,
            Width = width,
            Height = height
        };
        node.AssignTenant(tenantId);
        node.MarkAsCreated(userId, timestamp);
        return node;
    }

    public T? GetConfig<T>()
        => ConfigJson is null ? default : JsonSerializer.Deserialize<T>(ConfigJson);

    public void Update(string name, string? configJson, bool isActive, Guid userId, DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Node name is required.");
        Name = name.Trim();
        ConfigJson = NormalizeJsonOrNull(configJson);
        IsActive = isActive;
        MarkAsUpdated(userId, timestamp);
    }

    public void UpdateLayout(double? positionX, double? positionY, double? width, double? height, Guid userId, DateTimeOffset timestamp)
    {
        PositionX = positionX;
        PositionY = positionY;
        Width = width;
        Height = height;
        MarkAsUpdated(userId, timestamp);
    }

    private static string? NormalizeJsonOrNull(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return null;
        using var doc = JsonDocument.Parse(json);
        return JsonSerializer.Serialize(doc.RootElement);
    }
}

public sealed class WorkflowEdge : TenantEntity
{
    private WorkflowEdge()
    {
    }

    public Guid WorkflowVersionId { get; private set; }
    public Guid FromNodeId { get; private set; }
    public Guid ToNodeId { get; private set; }
    public WorkflowEdgeType EdgeType { get; private set; } = WorkflowEdgeType.Default;
    public string? ConditionExpression { get; private set; }

    public static WorkflowEdge Create(
        Guid tenantId,
        Guid workflowVersionId,
        Guid fromNodeId,
        Guid toNodeId,
        WorkflowEdgeType edgeType,
        string? conditionExpression,
        Guid userId,
        DateTimeOffset timestamp)
    {
        var edge = new WorkflowEdge
        {
            Id = Guid.NewGuid(),
            WorkflowVersionId = workflowVersionId,
            FromNodeId = fromNodeId,
            ToNodeId = toNodeId,
            EdgeType = edgeType,
            ConditionExpression = conditionExpression?.Trim()
        };
        edge.AssignTenant(tenantId);
        edge.MarkAsCreated(userId, timestamp);
        return edge;
    }
}

public sealed class WorkflowLinkedObject : TenantEntity
{
    private WorkflowLinkedObject()
    {
    }

    public Guid WorkflowInstanceId { get; private set; }
    public WorkflowAttachedObjectType ObjectType { get; private set; }
    public Guid ObjectId { get; private set; }
    public string? ExternalReference { get; private set; }

    public static WorkflowLinkedObject Create(Guid tenantId, Guid instanceId, WorkflowAttachedObjectType objectType, Guid objectId, string? externalReference)
    {
        var link = new WorkflowLinkedObject
        {
            Id = Guid.NewGuid(),
            WorkflowInstanceId = instanceId,
            ObjectType = objectType,
            ObjectId = objectId,
            ExternalReference = externalReference?.Trim()
        };
        link.AssignTenant(tenantId);
        return link;
    }
}

public sealed class WorkflowInstance : TenantEntity
{
    private readonly List<WorkflowLinkedObject> _linkedObjects = [];
    private readonly List<WorkflowExecutionEvent> _events = [];
    private readonly List<WorkflowStepExecution> _steps = [];
    private readonly List<WorkflowApprovalRequest> _approvals = [];

    private WorkflowInstance()
    {
    }

    public Guid WorkflowDefinitionId { get; private set; }
    public Guid WorkflowVersionId { get; private set; }
    public WorkflowRunStatus Status { get; private set; } = WorkflowRunStatus.NotStarted;
    public Guid? CurrentNodeId { get; private set; }
    public Guid? PreviousNodeId { get; private set; }
    public Guid? NextNodeId { get; private set; }
    public string? VariablesJson { get; private set; }

    public IReadOnlyCollection<WorkflowLinkedObject> LinkedObjects => _linkedObjects.AsReadOnly();
    public IReadOnlyCollection<WorkflowExecutionEvent> Events => _events.AsReadOnly();
    public IReadOnlyCollection<WorkflowStepExecution> Steps => _steps.AsReadOnly();
    public IReadOnlyCollection<WorkflowApprovalRequest> Approvals => _approvals.AsReadOnly();

    public static WorkflowInstance Create(
        Guid tenantId,
        Guid workflowDefinitionId,
        Guid workflowVersionId,
        WorkflowLinkedObject primaryLink,
        string? variablesJson,
        Guid userId,
        DateTimeOffset timestamp)
    {
        var instance = new WorkflowInstance
        {
            Id = Guid.NewGuid(),
            WorkflowDefinitionId = workflowDefinitionId,
            WorkflowVersionId = workflowVersionId,
            VariablesJson = NormalizeJsonOrNull(variablesJson)
        };
        instance.AssignTenant(tenantId);
        instance.MarkAsCreated(userId, timestamp);
        instance._linkedObjects.Add(
            WorkflowLinkedObject.Create(
                tenantId,
                instance.Id,
                primaryLink.ObjectType,
                primaryLink.ObjectId,
                primaryLink.ExternalReference));
        instance.AppendEvent(WorkflowEventType.Started, userId, timestamp, "Workflow instance created.");
        return instance;
    }

    public void AddLink(WorkflowAttachedObjectType objectType, Guid objectId, string? externalReference, Guid userId, DateTimeOffset timestamp)
    {
        if (_linkedObjects.Any(l => l.ObjectType == objectType && l.ObjectId == objectId)) return;
        _linkedObjects.Add(WorkflowLinkedObject.Create(TenantId, Id, objectType, objectId, externalReference));
        MarkAsUpdated(userId, timestamp);
    }

    public void Start(Guid startNodeId, Guid? nextNodeId, Guid userId, DateTimeOffset timestamp)
    {
        if (Status != WorkflowRunStatus.NotStarted)
        {
            throw new DomainException("Workflow instance has already started.");
        }

        Status = WorkflowRunStatus.Running;
        CurrentNodeId = startNodeId;
        NextNodeId = nextNodeId;
        PreviousNodeId = null;
        AppendEvent(WorkflowEventType.Started, userId, timestamp, "Workflow started.");
        MarkAsUpdated(userId, timestamp);
    }

    public void Pause(Guid userId, DateTimeOffset timestamp)
    {
        if (Status != WorkflowRunStatus.Running) return;
        Status = WorkflowRunStatus.Paused;
        AppendEvent(WorkflowEventType.Paused, userId, timestamp, "Workflow paused.");
        MarkAsUpdated(userId, timestamp);
    }

    public void Resume(Guid userId, DateTimeOffset timestamp)
    {
        if (Status != WorkflowRunStatus.Paused) return;
        Status = WorkflowRunStatus.Running;
        AppendEvent(WorkflowEventType.Resumed, userId, timestamp, "Workflow resumed.");
        MarkAsUpdated(userId, timestamp);
    }

    public void Cancel(string reason, Guid userId, DateTimeOffset timestamp)
    {
        if (Status is WorkflowRunStatus.Completed or WorkflowRunStatus.Cancelled) return;
        Status = WorkflowRunStatus.Cancelled;
        AppendEvent(WorkflowEventType.Cancelled, userId, timestamp, reason);
        MarkAsUpdated(userId, timestamp);
    }

    public void Complete(Guid userId, DateTimeOffset timestamp)
    {
        if (Status is WorkflowRunStatus.Completed or WorkflowRunStatus.Cancelled) return;
        Status = WorkflowRunStatus.Completed;
        AppendEvent(WorkflowEventType.Completed, userId, timestamp, "Workflow completed.");
        MarkAsUpdated(userId, timestamp);
    }

    public WorkflowStepExecution EnterStep(Guid nodeId, Guid userId, DateTimeOffset timestamp)
    {
        var step = WorkflowStepExecution.Enter(TenantId, Id, nodeId, userId, timestamp);
        _steps.Add(step);
        PreviousNodeId = CurrentNodeId;
        CurrentNodeId = nodeId;
        AppendEvent(WorkflowEventType.StepEntered, userId, timestamp, $"Entered node {nodeId}");
        MarkAsUpdated(userId, timestamp);
        return step;
    }

    public void ExitStep(Guid stepExecutionId, Guid userId, DateTimeOffset timestamp, string? note = null)
    {
        var step = _steps.FirstOrDefault(s => s.Id == stepExecutionId) ?? throw new DomainException("Step execution not found.");
        step.Exit(userId, timestamp, note);
        AppendEvent(WorkflowEventType.StepExited, userId, timestamp, note ?? "Step exited.");
        MarkAsUpdated(userId, timestamp);
    }

    public WorkflowApprovalRequest CreateApproval(
        Guid nodeId,
        WorkflowApprovalMode mode,
        IReadOnlyList<Guid> userApproverIds,
        Guid? departmentId,
        Guid? roleId,
        DateTimeOffset? dueAt,
        Guid createdByUserId,
        DateTimeOffset timestamp)
    {
        var approval = WorkflowApprovalRequest.Create(
            TenantId,
            Id,
            nodeId,
            mode,
            userApproverIds,
            departmentId,
            roleId,
            dueAt,
            createdByUserId,
            timestamp);
        _approvals.Add(approval);
        AppendEvent(WorkflowEventType.Assigned, createdByUserId, timestamp, "Approval assigned.");
        MarkAsUpdated(createdByUserId, timestamp);
        return approval;
    }

    private void AppendEvent(WorkflowEventType type, Guid actorUserId, DateTimeOffset occurredAt, string message)
    {
        _events.Add(WorkflowExecutionEvent.Create(TenantId, Id, type, actorUserId, occurredAt, message));
    }

    private static string? NormalizeJsonOrNull(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return null;
        using var doc = JsonDocument.Parse(json);
        return JsonSerializer.Serialize(doc.RootElement);
    }
}

public sealed class WorkflowStepExecution : TenantEntity
{
    private WorkflowStepExecution()
    {
    }

    public Guid WorkflowInstanceId { get; private set; }
    public Guid NodeId { get; private set; }
    public DateTimeOffset EnteredAt { get; private set; }
    public Guid EnteredByUserId { get; private set; }
    public DateTimeOffset? ExitedAt { get; private set; }
    public Guid? ExitedByUserId { get; private set; }
    public string? Note { get; private set; }

    public static WorkflowStepExecution Enter(Guid tenantId, Guid instanceId, Guid nodeId, Guid userId, DateTimeOffset timestamp)
    {
        var step = new WorkflowStepExecution
        {
            Id = Guid.NewGuid(),
            WorkflowInstanceId = instanceId,
            NodeId = nodeId,
            EnteredAt = timestamp,
            EnteredByUserId = userId
        };
        step.AssignTenant(tenantId);
        step.MarkAsCreated(userId, timestamp);
        return step;
    }

    public void Exit(Guid userId, DateTimeOffset timestamp, string? note)
    {
        if (ExitedAt.HasValue) return;
        ExitedAt = timestamp;
        ExitedByUserId = userId;
        Note = note?.Trim();
        MarkAsUpdated(userId, timestamp);
    }
}

public sealed class WorkflowExecutionEvent : TenantEntity
{
    private WorkflowExecutionEvent()
    {
    }

    public Guid WorkflowInstanceId { get; private set; }
    public WorkflowEventType EventType { get; private set; }
    public Guid ActorUserId { get; private set; }
    public DateTimeOffset OccurredAt { get; private set; }
    public string Message { get; private set; } = string.Empty;

    public static WorkflowExecutionEvent Create(Guid tenantId, Guid instanceId, WorkflowEventType eventType, Guid actorUserId, DateTimeOffset occurredAt, string message)
    {
        var e = new WorkflowExecutionEvent
        {
            Id = Guid.NewGuid(),
            WorkflowInstanceId = instanceId,
            EventType = eventType,
            ActorUserId = actorUserId,
            OccurredAt = occurredAt,
            Message = message.Trim()
        };
        e.AssignTenant(tenantId);
        e.MarkAsCreated(actorUserId, occurredAt);
        return e;
    }
}

public sealed class WorkflowApprovalRequest : TenantEntity
{
    private readonly List<WorkflowApprovalRecord> _records = [];
    private readonly List<WorkflowApprovalAssignee> _assignees = [];

    private WorkflowApprovalRequest()
    {
    }

    public Guid WorkflowInstanceId { get; private set; }
    public Guid NodeId { get; private set; }
    public WorkflowApprovalMode Mode { get; private set; }
    public WorkflowApprovalDecision Decision { get; private set; } = WorkflowApprovalDecision.Pending;
    public DateTimeOffset? DueAt { get; private set; }
    public Guid? DepartmentId { get; private set; }
    public Guid? RoleId { get; private set; }

    public IReadOnlyCollection<WorkflowApprovalAssignee> Assignees => _assignees.AsReadOnly();
    public IReadOnlyCollection<WorkflowApprovalRecord> Records => _records.AsReadOnly();

    public static WorkflowApprovalRequest Create(
        Guid tenantId,
        Guid instanceId,
        Guid nodeId,
        WorkflowApprovalMode mode,
        IReadOnlyList<Guid> userApproverIds,
        Guid? departmentId,
        Guid? roleId,
        DateTimeOffset? dueAt,
        Guid createdByUserId,
        DateTimeOffset timestamp)
    {
        if (mode == WorkflowApprovalMode.UserBased && (userApproverIds.Count == 0))
        {
            throw new DomainException("User-based approval requires approver users.");
        }

        var req = new WorkflowApprovalRequest
        {
            Id = Guid.NewGuid(),
            WorkflowInstanceId = instanceId,
            NodeId = nodeId,
            Mode = mode,
            DueAt = dueAt,
            DepartmentId = departmentId,
            RoleId = roleId
        };
        req.AssignTenant(tenantId);
        req.MarkAsCreated(createdByUserId, timestamp);

        foreach (var userId in userApproverIds.Distinct())
        {
            req._assignees.Add(WorkflowApprovalAssignee.Create(tenantId, req.Id, userId));
        }

        return req;
    }

    public WorkflowApprovalRecord Approve(Guid approverUserId, string? note, Guid actorUserId, DateTimeOffset timestamp)
    {
        EnsurePending();
        EnsureApprover(approverUserId);
        var record = WorkflowApprovalRecord.Create(TenantId, Id, approverUserId, true, note, timestamp);
        _records.Add(record);
        ApplyDecisionIfSatisfied(timestamp);
        MarkAsUpdated(actorUserId, timestamp);
        return record;
    }

    public WorkflowApprovalRecord Reject(Guid approverUserId, string reason, Guid actorUserId, DateTimeOffset timestamp)
    {
        EnsurePending();
        EnsureApprover(approverUserId);
        if (string.IsNullOrWhiteSpace(reason)) throw new DomainException("Rejection reason is required.");
        var record = WorkflowApprovalRecord.Create(TenantId, Id, approverUserId, false, reason, timestamp);
        _records.Add(record);
        Decision = WorkflowApprovalDecision.Rejected;
        MarkAsUpdated(actorUserId, timestamp);
        return record;
    }

    public void AutoApprove(string? note, Guid actorUserId, DateTimeOffset timestamp)
    {
        EnsurePending();
        Decision = WorkflowApprovalDecision.AutoApproved;
        _records.Add(WorkflowApprovalRecord.Create(TenantId, Id, actorUserId, true, note ?? "Auto-approved.", timestamp));
        MarkAsUpdated(actorUserId, timestamp);
    }

    public void AutoReject(string reason, Guid actorUserId, DateTimeOffset timestamp)
    {
        EnsurePending();
        Decision = WorkflowApprovalDecision.AutoRejected;
        _records.Add(WorkflowApprovalRecord.Create(TenantId, Id, actorUserId, false, reason, timestamp));
        MarkAsUpdated(actorUserId, timestamp);
    }

    private void ApplyDecisionIfSatisfied(DateTimeOffset timestamp)
    {
        if (Decision != WorkflowApprovalDecision.Pending) return;

        var totalAssignees = _assignees.Count;
        var approvals = _records.Count(r => r.IsApproved);
        var rejections = _records.Count(r => !r.IsApproved);

        switch (Mode)
        {
            case WorkflowApprovalMode.Single:
            case WorkflowApprovalMode.Sequential:
            case WorkflowApprovalMode.Parallel:
            case WorkflowApprovalMode.UserBased:
            case WorkflowApprovalMode.RoleBased:
            case WorkflowApprovalMode.Department:
                if (approvals > 0) Decision = WorkflowApprovalDecision.Approved;
                break;

            case WorkflowApprovalMode.Unanimous:
                if (totalAssignees > 0 && approvals >= totalAssignees) Decision = WorkflowApprovalDecision.Approved;
                if (rejections > 0) Decision = WorkflowApprovalDecision.Rejected;
                break;

            case WorkflowApprovalMode.Majority:
                if (totalAssignees > 0 && approvals > totalAssignees / 2) Decision = WorkflowApprovalDecision.Approved;
                if (totalAssignees > 0 && rejections > totalAssignees / 2) Decision = WorkflowApprovalDecision.Rejected;
                break;
        }
    }

    private void EnsurePending()
    {
        if (Decision != WorkflowApprovalDecision.Pending)
        {
            throw new DomainException("Approval request is already decided.");
        }
    }

    private void EnsureApprover(Guid userId)
    {
        if (_assignees.Count == 0) return; // department/role will be resolved by engine
        if (_assignees.All(a => a.UserId != userId))
        {
            throw new DomainException("User is not an approver for this request.");
        }
    }
}

public sealed class WorkflowApprovalAssignee : TenantEntity
{
    private WorkflowApprovalAssignee()
    {
    }

    public Guid WorkflowApprovalRequestId { get; private set; }
    public Guid UserId { get; private set; }

    public static WorkflowApprovalAssignee Create(Guid tenantId, Guid requestId, Guid userId)
    {
        var a = new WorkflowApprovalAssignee
        {
            Id = Guid.NewGuid(),
            WorkflowApprovalRequestId = requestId,
            UserId = userId
        };
        a.AssignTenant(tenantId);
        return a;
    }
}

public sealed class WorkflowApprovalRecord : TenantEntity
{
    private WorkflowApprovalRecord()
    {
    }

    public Guid WorkflowApprovalRequestId { get; private set; }
    public Guid ApproverUserId { get; private set; }
    public bool IsApproved { get; private set; }
    public string? Note { get; private set; }
    public DateTimeOffset OccurredAt { get; private set; }

    public static WorkflowApprovalRecord Create(Guid tenantId, Guid requestId, Guid approverUserId, bool isApproved, string? note, DateTimeOffset occurredAt)
    {
        var r = new WorkflowApprovalRecord
        {
            Id = Guid.NewGuid(),
            WorkflowApprovalRequestId = requestId,
            ApproverUserId = approverUserId,
            IsApproved = isApproved,
            Note = note?.Trim(),
            OccurredAt = occurredAt
        };
        r.AssignTenant(tenantId);
        r.MarkAsCreated(approverUserId, occurredAt);
        return r;
    }
}

