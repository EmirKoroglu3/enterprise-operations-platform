using EOP.Application.Workflows.Models;
using EOP.Domain.Workflows.Enums;
using EOP.SharedKernel.Results;

namespace EOP.Application.Workflows;

public interface IWorkflowDesignerService
{
    Task<Result<WorkflowDesignerCanvasDto>> GetCanvasAsync(Guid workflowVersionId, CancellationToken ct = default);

    Task<Result<WorkflowDesignerCanvasDto>> SaveCanvasAsync(Guid workflowVersionId, SaveWorkflowDesignerCanvasRequest request, CancellationToken ct = default);

    Task<Result> UpdateNodeAsync(Guid workflowVersionId, Guid nodeId, UpdateWorkflowDesignerNodeRequest request, CancellationToken ct = default);

    Task<Result<WorkflowDesignerValidationResultDto>> ValidateCanvasAsync(Guid workflowVersionId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<WorkflowDesignerSnapshotDto>>> GetSnapshotsAsync(Guid workflowVersionId, CancellationToken ct = default);

    Task<Result<WorkflowDesignerSnapshotDetailDto>> GetSnapshotByIdAsync(Guid snapshotId, CancellationToken ct = default);

    Task<Result<WorkflowVersionDiffDto>> CompareVersionsAsync(Guid leftVersionId, Guid rightVersionId, CancellationToken ct = default);

    Task<Result> ArchiveVersionAsync(Guid workflowVersionId, CancellationToken ct = default);

    Task<Result<Guid>> RollbackVersionAsync(Guid workflowDefinitionId, RollbackWorkflowVersionRequest request, CancellationToken ct = default);

    Task<Result<IReadOnlyList<WorkflowDesignerTemplateDto>>> GetDesignerTemplatesAsync(WorkflowTemplateScope? scope = null, CancellationToken ct = default);

    Task<Result<IReadOnlyList<WorkflowDesignerLibraryItemDto>>> GetLibraryAsync(CancellationToken ct = default);

    Task<Result<Guid>> CreateDesignerTemplateAsync(CreateWorkflowDesignerTemplateRequest request, CancellationToken ct = default);

    Task<Result<Guid>> CloneDesignerTemplateAsync(Guid templateId, CloneWorkflowDesignerTemplateRequest request, CancellationToken ct = default);

    Task<Result<Guid>> ImportDesignerTemplateAsync(ImportWorkflowDesignerTemplateRequest request, CancellationToken ct = default);

    Task<Result<ExportWorkflowDesignerTemplateDto>> ExportDesignerTemplateAsync(Guid templateId, CancellationToken ct = default);

    Task<Result<WorkflowSimulationSessionDto>> StartSimulationAsync(StartWorkflowSimulationRequest request, CancellationToken ct = default);

    Task<Result<WorkflowSimulationSessionDto>> GetSimulationAsync(Guid sessionId, CancellationToken ct = default);

    Task<Result<WorkflowSimulationSessionDto>> AdvanceSimulationAsync(Guid sessionId, CancellationToken ct = default);

    Task<Result> CancelSimulationAsync(Guid sessionId, CancellationToken ct = default);
}
