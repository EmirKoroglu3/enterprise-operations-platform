using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Application.Workflows.Models;
using EOP.SharedKernel.Results;

namespace EOP.Application.Workflows;

public interface IWorkflowService
{
    // Definitions

    Task<Result<PaginatedList<WorkflowDefinitionListItemDto>>> SearchDefinitionsAsync(
        PaginationRequest pagination,
        WorkflowSearchFilter filter,
        CancellationToken ct = default);

    Task<Result<WorkflowDefinitionDetailDto>> GetDefinitionByIdAsync(Guid workflowDefinitionId, CancellationToken ct = default);

    Task<Result<Guid>> CreateDefinitionAsync(CreateWorkflowDefinitionRequest request, CancellationToken ct = default);

    Task<Result> UpdateDefinitionAsync(Guid workflowDefinitionId, UpdateWorkflowDefinitionRequest request, CancellationToken ct = default);

    Task<Result> DeleteDefinitionAsync(Guid workflowDefinitionId, CancellationToken ct = default);

    Task<Result> ActivateDefinitionAsync(Guid workflowDefinitionId, CancellationToken ct = default);

    Task<Result> DeactivateDefinitionAsync(Guid workflowDefinitionId, CancellationToken ct = default);

    // Versions

    Task<Result<WorkflowVersionDetailDto>> GetVersionByIdAsync(Guid workflowVersionId, CancellationToken ct = default);

    Task<Result<Guid>> CreateDraftVersionAsync(Guid workflowDefinitionId, string? changelog, CancellationToken ct = default);

    Task<Result> PublishVersionAsync(Guid workflowDefinitionId, Guid workflowVersionId, CancellationToken ct = default);

    Task<Result> UnpublishDefinitionAsync(Guid workflowDefinitionId, CancellationToken ct = default);

    Task<Result> ActivateVersionAsync(Guid workflowVersionId, CancellationToken ct = default);

    Task<Result> DeactivateVersionAsync(Guid workflowVersionId, CancellationToken ct = default);

    // Graph editing (no visual designer implementation)

    Task<Result<Guid>> AddNodeAsync(Guid workflowVersionId, AddWorkflowNodeRequest request, CancellationToken ct = default);

    Task<Result> RemoveNodeAsync(Guid workflowVersionId, Guid nodeId, CancellationToken ct = default);

    Task<Result<Guid>> AddEdgeAsync(Guid workflowVersionId, AddWorkflowEdgeRequest request, CancellationToken ct = default);

    Task<Result> RemoveEdgeAsync(Guid workflowVersionId, Guid edgeId, CancellationToken ct = default);

    // Run instances

    Task<Result<Guid>> StartInstanceAsync(StartWorkflowInstanceRequest request, CancellationToken ct = default);

    Task<Result<WorkflowInstanceDetailDto>> GetInstanceByIdAsync(Guid workflowInstanceId, CancellationToken ct = default);

    Task<Result> PauseInstanceAsync(Guid workflowInstanceId, CancellationToken ct = default);

    Task<Result> ResumeInstanceAsync(Guid workflowInstanceId, CancellationToken ct = default);

    Task<Result> CancelInstanceAsync(Guid workflowInstanceId, string reason, CancellationToken ct = default);

    Task<Result> CompleteInstanceAsync(Guid workflowInstanceId, CancellationToken ct = default);

    // Approvals

    Task<Result<IReadOnlyList<WorkflowApprovalQueueItemDto>>> GetApprovalQueueAsync(Guid? assigneeUserId = null, CancellationToken ct = default);

    Task<Result> ApproveAsync(Guid workflowInstanceId, Guid approvalRequestId, ApproveWorkflowRequest request, CancellationToken ct = default);

    Task<Result> RejectAsync(Guid workflowInstanceId, Guid approvalRequestId, RejectWorkflowRequest request, CancellationToken ct = default);

    // Conditions

    Task<Result<WorkflowConditionEvaluationResultDto>> EvaluateConditionAsync(
        WorkflowConditionEvaluationRequest request,
        CancellationToken ct = default);

    // Dashboard / widgets

    Task<Result<WorkflowDashboardDto>> GetDashboardAsync(CancellationToken ct = default);

    // Catalog

    Task<Result<IReadOnlyList<WorkflowCategoryDto>>> GetCategoriesAsync(CancellationToken ct = default);

    Task<Result<Guid>> CreateCategoryAsync(string name, string code, string? color, CancellationToken ct = default);

    Task<Result> UpdateCategoryAsync(Guid categoryId, string name, string code, string? color, bool isActive, CancellationToken ct = default);

    Task<Result> DeleteCategoryAsync(Guid categoryId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<WorkflowTemplateDto>>> GetTemplatesAsync(CancellationToken ct = default);

    Task<Result<Guid>> CreateTemplateAsync(CreateWorkflowTemplateRequest request, CancellationToken ct = default);

    Task<Result> UpdateTemplateAsync(Guid templateId, UpdateWorkflowTemplateRequest request, CancellationToken ct = default);

    Task<Result> DeleteTemplateAsync(Guid templateId, CancellationToken ct = default);
}

