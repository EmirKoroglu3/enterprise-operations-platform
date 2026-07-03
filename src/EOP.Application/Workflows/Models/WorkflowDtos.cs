using EOP.Domain.Workflows.Enums;

namespace EOP.Application.Workflows.Models;

// Catalog

public sealed record WorkflowCategoryDto(Guid Id, string Name, string Code, string? Color, bool IsActive);

public sealed record WorkflowTemplateDto(
    Guid Id,
    string Name,
    string? Description,
    Guid? CategoryId,
    string? DefinitionJson,
    bool IsActive);

public sealed record CreateWorkflowTemplateRequest(
    string Name,
    string? Description = null,
    Guid? CategoryId = null,
    string? DefinitionJson = null);

public sealed record UpdateWorkflowTemplateRequest(
    string Name,
    string? Description,
    Guid? CategoryId,
    string? DefinitionJson,
    bool IsActive);

// Definitions & versions

public sealed record WorkflowDefinitionListItemDto(
    Guid Id,
    string Name,
    string Code,
    string? Description,
    Guid? CategoryId,
    bool IsActive,
    Guid? PublishedVersionId,
    DateTimeOffset CreatedAt);

public sealed record WorkflowDefinitionDetailDto(
    Guid Id,
    string Name,
    string Code,
    string? Description,
    Guid? CategoryId,
    bool IsActive,
    Guid? PublishedVersionId,
    IReadOnlyList<WorkflowVersionSummaryDto> Versions,
    DateTimeOffset CreatedAt);

public sealed record WorkflowVersionSummaryDto(
    Guid Id,
    int VersionNumber,
    WorkflowLifecycleState State,
    string? Changelog,
    bool IsActive,
    int NodeCount,
    int EdgeCount,
    DateTimeOffset CreatedAt);

public sealed record CreateWorkflowDefinitionRequest(
    string Name,
    string Code,
    string? Description = null,
    Guid? CategoryId = null);

public sealed record UpdateWorkflowDefinitionRequest(
    string Name,
    string Code,
    string? Description,
    Guid? CategoryId,
    bool IsActive);

public sealed record WorkflowVersionDetailDto(
    Guid Id,
    Guid WorkflowDefinitionId,
    int VersionNumber,
    WorkflowLifecycleState State,
    string? Changelog,
    bool IsActive,
    WorkflowDesignerFoundationDto Designer,
    IReadOnlyList<WorkflowNodeDto> Nodes,
    IReadOnlyList<WorkflowEdgeDto> Edges,
    DateTimeOffset CreatedAt);

// Designer foundation (explicitly NOT a visual designer)

public sealed record WorkflowDesignerFoundationDto(
    string SchemaVersion,
    string? Notes = null);

public sealed record WorkflowNodeDto(
    Guid Id,
    WorkflowNodeType NodeType,
    string Name,
    string? ConfigJson,
    bool IsActive,
    double? PositionX,
    double? PositionY,
    double? Width = null,
    double? Height = null);

public sealed record WorkflowEdgeDto(
    Guid Id,
    Guid FromNodeId,
    Guid ToNodeId,
    WorkflowEdgeType EdgeType,
    string? ConditionExpression);

public sealed record AddWorkflowNodeRequest(
    WorkflowNodeType NodeType,
    string Name,
    string? ConfigJson = null,
    double? PositionX = null,
    double? PositionY = null,
    double? Width = null,
    double? Height = null);

public sealed record AddWorkflowEdgeRequest(
    Guid FromNodeId,
    Guid ToNodeId,
    WorkflowEdgeType EdgeType = WorkflowEdgeType.Default,
    string? ConditionExpression = null);

// Search & dashboard

public sealed record WorkflowSearchFilter(
    Guid? CategoryId = null,
    bool? IsActive = null,
    WorkflowLifecycleState? PublishedState = null,
    string? Keywords = null);

public sealed record WorkflowDashboardDto(
    IReadOnlyList<WorkflowCountByRunStatusDto> InstancesByStatus,
    IReadOnlyList<WorkflowCountByLifecycleStateDto> VersionsByState,
    IReadOnlyList<WorkflowApprovalQueueItemDto> ApprovalQueue,
    IReadOnlyList<WorkflowInstanceListItemDto> RecentInstances);

public sealed record WorkflowCountByRunStatusDto(WorkflowRunStatus Status, int Count);
public sealed record WorkflowCountByLifecycleStateDto(WorkflowLifecycleState State, int Count);

// Generic attachment model (business object linking)

public sealed record WorkflowAttachedObjectLinkDto(
    string ObjectType,
    Guid ObjectId,
    string? ExternalReference = null);

// Run instances & history

public sealed record StartWorkflowInstanceRequest(
    Guid WorkflowDefinitionId,
    Guid? WorkflowVersionId,
    WorkflowAttachedObjectLinkDto PrimaryLink,
    IReadOnlyList<WorkflowAttachedObjectLinkDto>? AdditionalLinks = null,
    string? VariablesJson = null);

public sealed record WorkflowInstanceListItemDto(
    Guid Id,
    Guid WorkflowDefinitionId,
    Guid WorkflowVersionId,
    WorkflowRunStatus Status,
    Guid? CurrentNodeId,
    Guid? PreviousNodeId,
    Guid? NextNodeId,
    WorkflowAttachedObjectLinkDto PrimaryLink,
    DateTimeOffset CreatedAt);

public sealed record WorkflowInstanceDetailDto(
    Guid Id,
    Guid WorkflowDefinitionId,
    Guid WorkflowVersionId,
    WorkflowRunStatus Status,
    Guid? CurrentNodeId,
    Guid? PreviousNodeId,
    Guid? NextNodeId,
    string? VariablesJson,
    IReadOnlyList<WorkflowAttachedObjectLinkDto> LinkedObjects,
    IReadOnlyList<WorkflowStepExecutionDto> Steps,
    IReadOnlyList<WorkflowExecutionEventDto> Events,
    IReadOnlyList<WorkflowApprovalRequestDto> Approvals,
    DateTimeOffset CreatedAt);

public sealed record WorkflowStepExecutionDto(
    Guid Id,
    Guid NodeId,
    DateTimeOffset EnteredAt,
    Guid EnteredByUserId,
    DateTimeOffset? ExitedAt,
    Guid? ExitedByUserId,
    string? Note);

public sealed record WorkflowExecutionEventDto(
    Guid Id,
    WorkflowEventType EventType,
    Guid ActorUserId,
    DateTimeOffset OccurredAt,
    string Message);

// Approvals

public sealed record WorkflowApprovalRequestDto(
    Guid Id,
    Guid WorkflowInstanceId,
    Guid NodeId,
    WorkflowApprovalMode Mode,
    WorkflowApprovalDecision Decision,
    DateTimeOffset? DueAt,
    Guid? DepartmentId,
    Guid? RoleId,
    IReadOnlyList<WorkflowApprovalAssigneeDto> Assignees,
    IReadOnlyList<WorkflowApprovalRecordDto> Records,
    DateTimeOffset CreatedAt);

public sealed record WorkflowApprovalAssigneeDto(Guid UserId);
public sealed record WorkflowApprovalRecordDto(Guid ApproverUserId, bool IsApproved, string? Note, DateTimeOffset OccurredAt);

public sealed record WorkflowApprovalQueueItemDto(
    Guid ApprovalRequestId,
    Guid WorkflowInstanceId,
    Guid WorkflowDefinitionId,
    Guid WorkflowVersionId,
    Guid NodeId,
    WorkflowApprovalMode Mode,
    DateTimeOffset? DueAt,
    WorkflowAttachedObjectLinkDto PrimaryLink,
    DateTimeOffset CreatedAt);

public sealed record ApproveWorkflowRequest(
    Guid ApproverUserId,
    string? Note = null);

public sealed record RejectWorkflowRequest(
    Guid ApproverUserId,
    string Reason);

// Condition evaluation

public sealed record WorkflowConditionEvaluationRequest(
    string Expression,
    WorkflowAttachedObjectLinkDto? ContextObject = null,
    string? VariablesJson = null);

public sealed record WorkflowConditionEvaluationResultDto(
    bool IsMatch,
    string? Details = null);

