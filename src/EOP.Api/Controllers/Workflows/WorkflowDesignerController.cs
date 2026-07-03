using EOP.Application.Workflows;
using EOP.Application.Workflows.Models;
using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Domain.Workflows.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Workflows;

[ApiController]
[Authorize]
[Route("api/workflows/designer")]
[Tags("Workflow Designer")]
public sealed class WorkflowDesignerController : ControllerBase
{
    private readonly IMediator _mediator;
    public WorkflowDesignerController(IMediator mediator) => _mediator = mediator;

    [HttpGet("canvas/{workflowVersionId:guid}")]
    [RequirePermission("workflows.designer.read")]
    public async Task<IActionResult> GetCanvas(Guid workflowVersionId, CancellationToken ct)
        => (await _mediator.Send(new GetWorkflowDesignerCanvasQuery(workflowVersionId), ct)).ToActionResult();

    [HttpPut("canvas/{workflowVersionId:guid}")]
    [RequirePermission("workflows.designer.edit")]
    public async Task<IActionResult> SaveCanvas(Guid workflowVersionId, [FromBody] SaveWorkflowDesignerCanvasRequest body, CancellationToken ct)
        => (await _mediator.Send(new SaveWorkflowDesignerCanvasCommand(workflowVersionId, body), ct)).ToActionResult();

    [HttpPost("canvas/{workflowVersionId:guid}/validate")]
    [RequirePermission("workflows.designer.read")]
    public async Task<IActionResult> Validate(Guid workflowVersionId, CancellationToken ct)
        => (await _mediator.Send(new ValidateWorkflowDesignerCanvasQuery(workflowVersionId), ct)).ToActionResult();

    [HttpGet("canvas/{workflowVersionId:guid}/snapshots")]
    [RequirePermission("workflows.designer.read")]
    public async Task<IActionResult> GetSnapshots(Guid workflowVersionId, CancellationToken ct)
        => (await _mediator.Send(new GetWorkflowDesignerSnapshotsQuery(workflowVersionId), ct)).ToActionResult();

    [HttpGet("snapshots/{snapshotId:guid}")]
    [RequirePermission("workflows.designer.read")]
    public async Task<IActionResult> GetSnapshot(Guid snapshotId, CancellationToken ct)
        => (await _mediator.Send(new GetWorkflowDesignerSnapshotByIdQuery(snapshotId), ct)).ToActionResult();

    [HttpGet("versions/compare")]
    [RequirePermission("workflows.designer.read")]
    public async Task<IActionResult> CompareVersions([FromQuery] Guid leftVersionId, [FromQuery] Guid rightVersionId, CancellationToken ct)
        => (await _mediator.Send(new CompareWorkflowVersionsQuery(leftVersionId, rightVersionId), ct)).ToActionResult();

    [HttpPost("versions/{workflowVersionId:guid}/archive")]
    [RequirePermission("workflows.designer.admin")]
    public async Task<IActionResult> ArchiveVersion(Guid workflowVersionId, CancellationToken ct)
        => (await _mediator.Send(new ArchiveWorkflowVersionCommand(workflowVersionId), ct)).ToActionResult();

    [HttpPost("{workflowDefinitionId:guid}/rollback")]
    [RequirePermission("workflows.designer.admin")]
    public async Task<IActionResult> Rollback(Guid workflowDefinitionId, [FromBody] RollbackWorkflowVersionRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new RollbackWorkflowVersionCommand(workflowDefinitionId, body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpGet("templates")]
    [RequirePermission("workflows.designer.read")]
    public async Task<IActionResult> GetTemplates([FromQuery] WorkflowTemplateScope? scope, CancellationToken ct)
        => (await _mediator.Send(new GetWorkflowDesignerTemplatesQuery(scope), ct)).ToActionResult();

    [HttpGet("library")]
    [RequirePermission("workflows.designer.read")]
    public async Task<IActionResult> GetLibrary(CancellationToken ct)
        => (await _mediator.Send(new GetWorkflowDesignerLibraryQuery(), ct)).ToActionResult();

    [HttpPost("templates")]
    [RequirePermission("workflows.designer.edit")]
    public async Task<IActionResult> CreateTemplate([FromBody] CreateWorkflowDesignerTemplateRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateWorkflowDesignerTemplateCommand(body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPost("templates/{templateId:guid}/clone")]
    [RequirePermission("workflows.designer.edit")]
    public async Task<IActionResult> CloneTemplate(Guid templateId, [FromBody] CloneWorkflowDesignerTemplateRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new CloneWorkflowDesignerTemplateCommand(templateId, body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPost("templates/import")]
    [RequirePermission("workflows.designer.edit")]
    public async Task<IActionResult> ImportTemplate([FromBody] ImportWorkflowDesignerTemplateRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new ImportWorkflowDesignerTemplateCommand(body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpGet("templates/{templateId:guid}/export")]
    [RequirePermission("workflows.designer.read")]
    public async Task<IActionResult> ExportTemplate(Guid templateId, CancellationToken ct)
        => (await _mediator.Send(new ExportWorkflowDesignerTemplateQuery(templateId), ct)).ToActionResult();

    [HttpPost("simulation")]
    [RequirePermission("workflows.designer.simulate")]
    public async Task<IActionResult> StartSimulation([FromBody] StartWorkflowSimulationRequest body, CancellationToken ct)
        => (await _mediator.Send(new StartWorkflowSimulationCommand(body), ct)).ToActionResult();

    [HttpGet("simulation/{sessionId:guid}")]
    [RequirePermission("workflows.designer.simulate")]
    public async Task<IActionResult> GetSimulation(Guid sessionId, CancellationToken ct)
        => (await _mediator.Send(new GetWorkflowSimulationQuery(sessionId), ct)).ToActionResult();

    [HttpPost("simulation/{sessionId:guid}/advance")]
    [RequirePermission("workflows.designer.simulate")]
    public async Task<IActionResult> AdvanceSimulation(Guid sessionId, CancellationToken ct)
        => (await _mediator.Send(new AdvanceWorkflowSimulationCommand(sessionId), ct)).ToActionResult();

    [HttpPost("simulation/{sessionId:guid}/cancel")]
    [RequirePermission("workflows.designer.simulate")]
    public async Task<IActionResult> CancelSimulation(Guid sessionId, CancellationToken ct)
        => (await _mediator.Send(new CancelWorkflowSimulationCommand(sessionId), ct)).ToActionResult();
}
