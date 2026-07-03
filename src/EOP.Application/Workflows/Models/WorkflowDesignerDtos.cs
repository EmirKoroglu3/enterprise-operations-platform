using EOP.Domain.Workflows.Enums;

namespace EOP.Application.Workflows.Models;

public sealed record WorkflowDesignerCanvasDto(
    Guid WorkflowVersionId,
    Guid WorkflowDefinitionId,
    int VersionNumber,
    WorkflowLifecycleState State,
    string SchemaVersion,
    IReadOnlyList<WorkflowDesignerNodeDto> Nodes,
    IReadOnlyList<WorkflowDesignerEdgeDto> Edges,
    WorkflowDesignerViewportDto? Viewport);

public sealed record WorkflowDesignerNodeDto(
    Guid Id,
    string DesignerNodeId,
    WorkflowNodeType NodeType,
    string Label,
    string? ConfigJson,
    double PositionX,
    double PositionY,
    double Width,
    double Height);

public sealed record WorkflowDesignerEdgeDto(
    Guid Id,
    string DesignerEdgeId,
    Guid SourceNodeId,
    Guid TargetNodeId,
    WorkflowEdgeType EdgeType,
    string? ConditionExpression);

public sealed record WorkflowDesignerViewportDto(double X, double Y, double Zoom);

public sealed record SaveWorkflowDesignerCanvasRequest(
    IReadOnlyList<WorkflowDesignerNodeDto> Nodes,
    IReadOnlyList<WorkflowDesignerEdgeDto> Edges,
    WorkflowDesignerViewportDto? Viewport,
    bool IsAutoSave = false,
    string? ChangeSummary = null);

public sealed record UpdateWorkflowDesignerNodeRequest(
    string Name,
    string? ConfigJson,
    double? PositionX,
    double? PositionY,
    double? Width,
    double? Height,
    bool IsActive = true);

public sealed record WorkflowDesignerValidationResultDto(
    bool IsValid,
    IReadOnlyList<WorkflowDesignerValidationIssueDto> Issues);

public sealed record WorkflowDesignerValidationIssueDto(
    string Code,
    string Message,
    string Severity,
    Guid? NodeId = null,
    Guid? EdgeId = null);

public sealed record WorkflowDesignerSnapshotDto(
    Guid Id,
    int RevisionNumber,
    bool IsAutoSave,
    string? ChangeSummary,
    DateTimeOffset CreatedAt);

public sealed record WorkflowDesignerSnapshotDetailDto(
    Guid Id,
    int RevisionNumber,
    string GraphJson,
    bool IsAutoSave,
    string? ChangeSummary,
    DateTimeOffset CreatedAt);

public sealed record WorkflowVersionDiffDto(
    Guid LeftVersionId,
    Guid RightVersionId,
    IReadOnlyList<WorkflowVersionDiffItemDto> NodeChanges,
    IReadOnlyList<WorkflowVersionDiffItemDto> EdgeChanges);

public sealed record WorkflowVersionDiffItemDto(
    string ChangeType,
    string EntityKind,
    Guid? EntityId,
    string? Summary);

public sealed record WorkflowDesignerTemplateDto(
    Guid Id,
    string Name,
    string? Description,
    WorkflowTemplateScope Scope,
    Guid? CategoryId,
    Guid? CompanyId,
    Guid? DepartmentId,
    bool IsSystem,
    bool IsActive,
    Guid? SourceWorkflowDefinitionId,
    DateTimeOffset CreatedAt);

public sealed record CreateWorkflowDesignerTemplateRequest(
    string Name,
    string? Description,
    WorkflowTemplateScope Scope,
    Guid? CategoryId = null,
    Guid? CompanyId = null,
    Guid? DepartmentId = null,
    Guid? SourceWorkflowVersionId = null);

public sealed record CloneWorkflowDesignerTemplateRequest(
    string Name,
    WorkflowTemplateScope? Scope = null);

public sealed record ImportWorkflowDesignerTemplateRequest(
    string Name,
    string GraphJson,
    WorkflowTemplateScope Scope,
    Guid? CategoryId = null);

public sealed record ExportWorkflowDesignerTemplateDto(
    Guid TemplateId,
    string Name,
    string GraphJson,
    string SchemaVersion);

public sealed record StartWorkflowSimulationRequest(
    Guid WorkflowVersionId,
    IReadOnlyDictionary<string, string>? Variables = null);

public sealed record WorkflowSimulationSessionDto(
    Guid Id,
    Guid WorkflowVersionId,
    WorkflowSimulationStatus Status,
    int CurrentStepIndex,
    IReadOnlyList<WorkflowSimulationStepDto> Timeline,
    DateTimeOffset? StartedAt,
    DateTimeOffset? CompletedAt);

public sealed record WorkflowSimulationStepDto(
    int StepIndex,
    Guid NodeId,
    WorkflowNodeType NodeType,
    string NodeName,
    string Action,
    DateTimeOffset SimulatedAt);

public sealed record WorkflowDesignerLibraryItemDto(
    Guid Id,
    string Name,
    string? Description,
    WorkflowTemplateScope Scope,
    string? CategoryName,
    bool IsSystem,
    DateTimeOffset CreatedAt);

public sealed record RollbackWorkflowVersionRequest(
    Guid SourceVersionId,
    string? Changelog = null);

public sealed record BatchDesignerGraphRequest(
    IReadOnlyList<AddWorkflowNodeRequest> NodesToAdd,
    IReadOnlyList<UpdateDesignerNodeBatchItem> NodesToUpdate,
    IReadOnlyList<Guid> NodeIdsToRemove,
    IReadOnlyList<AddWorkflowEdgeRequest> EdgesToAdd,
    IReadOnlyList<Guid> EdgeIdsToRemove);

public sealed record UpdateDesignerNodeBatchItem(
    Guid NodeId,
    UpdateWorkflowDesignerNodeRequest Update);
