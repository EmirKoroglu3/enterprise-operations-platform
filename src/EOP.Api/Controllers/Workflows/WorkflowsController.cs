using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Application.Administration.Common;
using EOP.Application.Workflows;
using EOP.Application.Workflows.Models;
using EOP.Domain.Workflows.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Workflows;

[ApiController]
[Authorize]
[Route("api/workflows")]
[Tags("Workflows")]
public sealed class WorkflowsController : ControllerBase
{
    private readonly IMediator _mediator;
    public WorkflowsController(IMediator mediator) => _mediator = mediator;

    // Definitions

    [HttpGet]
    [RequirePermission("workflows.read")]
    public async Task<IActionResult> Search(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] Guid? categoryId = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] WorkflowLifecycleState? publishedState = null,
        [FromQuery] string? keywords = null,
        CancellationToken ct = default)
    {
        var pagination = new PaginationRequest(pageNumber, pageSize);
        var filter = new WorkflowSearchFilter(categoryId, isActive, publishedState, keywords);
        return (await _mediator.Send(new SearchWorkflowDefinitionsQuery(pagination, filter), ct)).ToActionResult();
    }

    [HttpGet("{workflowDefinitionId:guid}")]
    [RequirePermission("workflows.read")]
    public async Task<IActionResult> GetById(Guid workflowDefinitionId, CancellationToken ct)
        => (await _mediator.Send(new GetWorkflowDefinitionByIdQuery(workflowDefinitionId), ct)).ToActionResult();

    [HttpPost]
    [RequirePermission("workflows.manage")]
    public async Task<IActionResult> Create([FromBody] CreateWorkflowDefinitionRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateWorkflowDefinitionCommand(body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPut("{workflowDefinitionId:guid}")]
    [RequirePermission("workflows.manage")]
    public async Task<IActionResult> Update(Guid workflowDefinitionId, [FromBody] UpdateWorkflowDefinitionRequest body, CancellationToken ct)
        => (await _mediator.Send(new UpdateWorkflowDefinitionCommand(workflowDefinitionId, body), ct)).ToActionResult();

    [HttpDelete("{workflowDefinitionId:guid}")]
    [RequirePermission("workflows.manage")]
    public async Task<IActionResult> Delete(Guid workflowDefinitionId, CancellationToken ct)
        => (await _mediator.Send(new DeleteWorkflowDefinitionCommand(workflowDefinitionId), ct)).ToActionResult();

    [HttpPost("{workflowDefinitionId:guid}/activate")]
    [RequirePermission("workflows.manage")]
    public async Task<IActionResult> Activate(Guid workflowDefinitionId, CancellationToken ct)
        => (await _mediator.Send(new ActivateWorkflowDefinitionCommand(workflowDefinitionId), ct)).ToActionResult();

    [HttpPost("{workflowDefinitionId:guid}/deactivate")]
    [RequirePermission("workflows.manage")]
    public async Task<IActionResult> Deactivate(Guid workflowDefinitionId, CancellationToken ct)
        => (await _mediator.Send(new DeactivateWorkflowDefinitionCommand(workflowDefinitionId), ct)).ToActionResult();

    // Versions

    [HttpGet("versions/{workflowVersionId:guid}")]
    [RequirePermission("workflows.read")]
    public async Task<IActionResult> GetVersionById(Guid workflowVersionId, CancellationToken ct)
        => (await _mediator.Send(new GetWorkflowVersionByIdQuery(workflowVersionId), ct)).ToActionResult();

    [HttpPost("{workflowDefinitionId:guid}/versions/draft")]
    [RequirePermission("workflows.manage")]
    public async Task<IActionResult> CreateDraftVersion(Guid workflowDefinitionId, [FromBody] CreateDraftBody? body, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateWorkflowDraftVersionCommand(workflowDefinitionId, body?.Changelog), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPost("{workflowDefinitionId:guid}/versions/{workflowVersionId:guid}/publish")]
    [RequirePermission("workflows.manage")]
    public async Task<IActionResult> PublishVersion(Guid workflowDefinitionId, Guid workflowVersionId, CancellationToken ct)
        => (await _mediator.Send(new PublishWorkflowVersionCommand(workflowDefinitionId, workflowVersionId), ct)).ToActionResult();

    [HttpPost("{workflowDefinitionId:guid}/unpublish")]
    [RequirePermission("workflows.manage")]
    public async Task<IActionResult> Unpublish(Guid workflowDefinitionId, CancellationToken ct)
        => (await _mediator.Send(new UnpublishWorkflowDefinitionCommand(workflowDefinitionId), ct)).ToActionResult();

    [HttpPost("versions/{workflowVersionId:guid}/activate")]
    [RequirePermission("workflows.manage")]
    public async Task<IActionResult> ActivateVersion(Guid workflowVersionId, CancellationToken ct)
        => (await _mediator.Send(new ActivateWorkflowVersionCommand(workflowVersionId), ct)).ToActionResult();

    [HttpPost("versions/{workflowVersionId:guid}/deactivate")]
    [RequirePermission("workflows.manage")]
    public async Task<IActionResult> DeactivateVersion(Guid workflowVersionId, CancellationToken ct)
        => (await _mediator.Send(new DeactivateWorkflowVersionCommand(workflowVersionId), ct)).ToActionResult();

    // Graph editing (designer foundation only)

    [HttpPost("versions/{workflowVersionId:guid}/nodes")]
    [RequirePermission("workflows.manage")]
    public async Task<IActionResult> AddNode(Guid workflowVersionId, [FromBody] AddWorkflowNodeRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new AddWorkflowNodeCommand(workflowVersionId, body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpDelete("versions/{workflowVersionId:guid}/nodes/{nodeId:guid}")]
    [RequirePermission("workflows.manage")]
    public async Task<IActionResult> RemoveNode(Guid workflowVersionId, Guid nodeId, CancellationToken ct)
        => (await _mediator.Send(new RemoveWorkflowNodeCommand(workflowVersionId, nodeId), ct)).ToActionResult();

    [HttpPost("versions/{workflowVersionId:guid}/edges")]
    [RequirePermission("workflows.manage")]
    public async Task<IActionResult> AddEdge(Guid workflowVersionId, [FromBody] AddWorkflowEdgeRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new AddWorkflowEdgeCommand(workflowVersionId, body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpDelete("versions/{workflowVersionId:guid}/edges/{edgeId:guid}")]
    [RequirePermission("workflows.manage")]
    public async Task<IActionResult> RemoveEdge(Guid workflowVersionId, Guid edgeId, CancellationToken ct)
        => (await _mediator.Send(new RemoveWorkflowEdgeCommand(workflowVersionId, edgeId), ct)).ToActionResult();

    // Execution

    [HttpPost("instances")]
    [RequirePermission("workflows.execute")]
    public async Task<IActionResult> StartInstance([FromBody] StartWorkflowInstanceRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new StartWorkflowInstanceCommand(body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpGet("instances/{workflowInstanceId:guid}")]
    [RequirePermission("workflows.read")]
    public async Task<IActionResult> GetInstanceById(Guid workflowInstanceId, CancellationToken ct)
        => (await _mediator.Send(new GetWorkflowInstanceByIdQuery(workflowInstanceId), ct)).ToActionResult();

    [HttpPost("instances/{workflowInstanceId:guid}/pause")]
    [RequirePermission("workflows.execute")]
    public async Task<IActionResult> Pause(Guid workflowInstanceId, CancellationToken ct)
        => (await _mediator.Send(new PauseWorkflowInstanceCommand(workflowInstanceId), ct)).ToActionResult();

    [HttpPost("instances/{workflowInstanceId:guid}/resume")]
    [RequirePermission("workflows.execute")]
    public async Task<IActionResult> Resume(Guid workflowInstanceId, CancellationToken ct)
        => (await _mediator.Send(new ResumeWorkflowInstanceCommand(workflowInstanceId), ct)).ToActionResult();

    [HttpPost("instances/{workflowInstanceId:guid}/cancel")]
    [RequirePermission("workflows.execute")]
    public async Task<IActionResult> Cancel(Guid workflowInstanceId, [FromBody] CancelBody body, CancellationToken ct)
        => (await _mediator.Send(new CancelWorkflowInstanceCommand(workflowInstanceId, body.Reason), ct)).ToActionResult();

    [HttpPost("instances/{workflowInstanceId:guid}/complete")]
    [RequirePermission("workflows.execute")]
    public async Task<IActionResult> Complete(Guid workflowInstanceId, CancellationToken ct)
        => (await _mediator.Send(new CompleteWorkflowInstanceCommand(workflowInstanceId), ct)).ToActionResult();

    // Approvals

    [HttpGet("approvals/queue")]
    [RequirePermission("workflows.read")]
    public async Task<IActionResult> ApprovalQueue([FromQuery] Guid? assigneeUserId = null, CancellationToken ct = default)
        => (await _mediator.Send(new GetWorkflowApprovalQueueQuery(assigneeUserId), ct)).ToActionResult();

    [HttpPost("instances/{workflowInstanceId:guid}/approvals/{approvalRequestId:guid}/approve")]
    [RequirePermission("workflows.approve")]
    public async Task<IActionResult> Approve(Guid workflowInstanceId, Guid approvalRequestId, [FromBody] ApproveWorkflowRequest body, CancellationToken ct)
        => (await _mediator.Send(new ApproveWorkflowApprovalCommand(workflowInstanceId, approvalRequestId, body), ct)).ToActionResult();

    [HttpPost("instances/{workflowInstanceId:guid}/approvals/{approvalRequestId:guid}/reject")]
    [RequirePermission("workflows.approve")]
    public async Task<IActionResult> Reject(Guid workflowInstanceId, Guid approvalRequestId, [FromBody] RejectWorkflowRequest body, CancellationToken ct)
        => (await _mediator.Send(new RejectWorkflowApprovalCommand(workflowInstanceId, approvalRequestId, body), ct)).ToActionResult();

    // Conditions

    [HttpPost("conditions/evaluate")]
    [RequirePermission("workflows.manage")]
    public async Task<IActionResult> EvaluateCondition([FromBody] WorkflowConditionEvaluationRequest body, CancellationToken ct)
        => (await _mediator.Send(new EvaluateWorkflowConditionCommand(body), ct)).ToActionResult();

    // Dashboard

    [HttpGet("dashboard")]
    [RequirePermission("workflows.read")]
    public async Task<IActionResult> Dashboard(CancellationToken ct)
        => (await _mediator.Send(new GetWorkflowDashboardQuery(), ct)).ToActionResult();

    // Catalog

    [HttpGet("catalog/categories")]
    [RequirePermission("workflows.read")]
    public async Task<IActionResult> GetCategories(CancellationToken ct)
        => (await _mediator.Send(new GetWorkflowCategoriesQuery(), ct)).ToActionResult();

    [HttpPost("catalog/categories")]
    [RequirePermission("workflows.manage")]
    public async Task<IActionResult> CreateCategory([FromBody] UpsertCategoryBody body, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateWorkflowCategoryCommand(body.Name, body.Code, body.Color), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPut("catalog/categories/{categoryId:guid}")]
    [RequirePermission("workflows.manage")]
    public async Task<IActionResult> UpdateCategory(Guid categoryId, [FromBody] UpsertCategoryBody body, CancellationToken ct)
        => (await _mediator.Send(new UpdateWorkflowCategoryCommand(categoryId, body.Name, body.Code, body.Color, body.IsActive), ct)).ToActionResult();

    [HttpDelete("catalog/categories/{categoryId:guid}")]
    [RequirePermission("workflows.manage")]
    public async Task<IActionResult> DeleteCategory(Guid categoryId, CancellationToken ct)
        => (await _mediator.Send(new DeleteWorkflowCategoryCommand(categoryId), ct)).ToActionResult();

    [HttpGet("catalog/templates")]
    [RequirePermission("workflows.read")]
    public async Task<IActionResult> GetTemplates(CancellationToken ct)
        => (await _mediator.Send(new GetWorkflowTemplatesQuery(), ct)).ToActionResult();

    [HttpPost("catalog/templates")]
    [RequirePermission("workflows.manage")]
    public async Task<IActionResult> CreateTemplate([FromBody] CreateWorkflowTemplateRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateWorkflowTemplateCommand(body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPut("catalog/templates/{templateId:guid}")]
    [RequirePermission("workflows.manage")]
    public async Task<IActionResult> UpdateTemplate(Guid templateId, [FromBody] UpdateWorkflowTemplateRequest body, CancellationToken ct)
        => (await _mediator.Send(new UpdateWorkflowTemplateCommand(templateId, body), ct)).ToActionResult();

    [HttpDelete("catalog/templates/{templateId:guid}")]
    [RequirePermission("workflows.manage")]
    public async Task<IActionResult> DeleteTemplate(Guid templateId, CancellationToken ct)
        => (await _mediator.Send(new DeleteWorkflowTemplateCommand(templateId), ct)).ToActionResult();

    public sealed record CancelBody(string Reason);
    public sealed record CreateDraftBody(string? Changelog);
    public sealed record UpsertCategoryBody(string Name, string Code, string? Color, bool IsActive = true);
}

