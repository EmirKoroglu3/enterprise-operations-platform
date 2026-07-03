using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Application.Administration.Common;
using EOP.Application.Decisions;
using EOP.Application.Decisions.Models;
using EOP.Domain.Decisions.Enums;
using EOP.Domain.Meetings.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Decisions;

[ApiController]
[Authorize]
[Route("api/decisions")]
[Tags("Decisions")]
public sealed class DecisionsController : ControllerBase
{
    private readonly IMediator _mediator;
    public DecisionsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [RequirePermission("decisions.read")]
    public async Task<IActionResult> Search(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] DecisionStatus? status = null,
        [FromQuery] Guid? ownerUserId = null,
        [FromQuery] Guid? meetingId = null,
        [FromQuery] Guid? departmentId = null,
        [FromQuery] DecisionPriority? priority = null,
        [FromQuery] DateTimeOffset? from = null,
        [FromQuery] DateTimeOffset? to = null,
        [FromQuery] string? keywords = null,
        CancellationToken ct = default)
    {
        var pagination = new PaginationRequest(pageNumber, pageSize);
        var filter = new DecisionSearchFilter(status, ownerUserId, meetingId, departmentId, CategoryId: null, priority, from, to, keywords);
        return (await _mediator.Send(new SearchDecisionsQuery(pagination, filter), ct)).ToActionResult();
    }

    [HttpGet("{decisionId:guid}")]
    [RequirePermission("decisions.read")]
    public async Task<IActionResult> GetById(Guid decisionId, CancellationToken ct)
        => (await _mediator.Send(new GetDecisionByIdQuery(decisionId), ct)).ToActionResult();

    [HttpPost]
    [RequirePermission("decisions.manage")]
    public async Task<IActionResult> Create([FromBody] CreateDecisionRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateDecisionCommand(body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPut("{decisionId:guid}")]
    [RequirePermission("decisions.manage")]
    public async Task<IActionResult> Update(Guid decisionId, [FromBody] UpdateDecisionRequest body, CancellationToken ct)
        => (await _mediator.Send(new UpdateDecisionCommand(decisionId, body), ct)).ToActionResult();

    [HttpDelete("{decisionId:guid}")]
    [RequirePermission("decisions.manage")]
    public async Task<IActionResult> Delete(Guid decisionId, CancellationToken ct)
        => (await _mediator.Send(new DeleteDecisionCommand(decisionId), ct)).ToActionResult();

    [HttpPost("from-pending/{pendingDecisionId:guid}")]
    [RequirePermission("decisions.manage")]
    public async Task<IActionResult> ConvertPending(Guid pendingDecisionId, CancellationToken ct)
    {
        var result = await _mediator.Send(new ConvertPendingDecisionCommand(pendingDecisionId), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPost("{decisionId:guid}/approval/configure")]
    [RequirePermission("decisions.manage")]
    public async Task<IActionResult> ConfigureApproval(Guid decisionId, [FromBody] ConfigureDecisionApprovalRequest body, CancellationToken ct)
        => (await _mediator.Send(new ConfigureDecisionApprovalCommand(decisionId, body), ct)).ToActionResult();

    [HttpPost("{decisionId:guid}/lifecycle/propose")]
    [RequirePermission("decisions.manage")]
    public async Task<IActionResult> Propose(Guid decisionId, CancellationToken ct)
        => (await _mediator.Send(new ProposeDecisionCommand(decisionId), ct)).ToActionResult();

    [HttpPost("{decisionId:guid}/lifecycle/approve")]
    [RequirePermission("decisions.approve")]
    public async Task<IActionResult> Approve(Guid decisionId, [FromBody] ApproveBody? body, CancellationToken ct)
        => (await _mediator.Send(new ApproveDecisionCommand(decisionId, body?.Note), ct)).ToActionResult();

    [HttpPost("{decisionId:guid}/lifecycle/reject")]
    [RequirePermission("decisions.approve")]
    public async Task<IActionResult> Reject(Guid decisionId, [FromBody] RejectBody body, CancellationToken ct)
        => (await _mediator.Send(new RejectDecisionCommand(decisionId, body.Reason), ct)).ToActionResult();

    [HttpPost("{decisionId:guid}/lifecycle/cancel")]
    [RequirePermission("decisions.approve")]
    public async Task<IActionResult> Cancel(Guid decisionId, [FromBody] CancelBody body, CancellationToken ct)
        => (await _mediator.Send(new CancelDecisionCommand(decisionId, body.Reason), ct)).ToActionResult();

    [HttpPost("{decisionId:guid}/lifecycle/archive")]
    [RequirePermission("decisions.manage")]
    public async Task<IActionResult> Archive(Guid decisionId, CancellationToken ct)
        => (await _mediator.Send(new ArchiveDecisionCommand(decisionId), ct)).ToActionResult();

    [HttpPost("{decisionId:guid}/stakeholders/{userId:guid}")]
    [RequirePermission("decisions.manage")]
    public async Task<IActionResult> AddStakeholder(Guid decisionId, Guid userId, CancellationToken ct)
        => (await _mediator.Send(new AddDecisionStakeholderCommand(decisionId, userId), ct)).ToActionResult();

    [HttpDelete("{decisionId:guid}/stakeholders/{userId:guid}")]
    [RequirePermission("decisions.manage")]
    public async Task<IActionResult> RemoveStakeholder(Guid decisionId, Guid userId, CancellationToken ct)
        => (await _mediator.Send(new RemoveDecisionStakeholderCommand(decisionId, userId), ct)).ToActionResult();

    [HttpPost("{decisionId:guid}/documents/meeting/{meetingDocumentId:guid}")]
    [RequirePermission("decisions.manage")]
    public async Task<IActionResult> LinkMeetingDocument(Guid decisionId, Guid meetingDocumentId, CancellationToken ct)
        => (await _mediator.Send(new LinkDecisionMeetingDocumentCommand(decisionId, meetingDocumentId), ct)).ToActionResult();

    [HttpPost("{decisionId:guid}/links")]
    [RequirePermission("decisions.manage")]
    public async Task<IActionResult> LinkObject(Guid decisionId, [FromBody] LinkObjectBody body, CancellationToken ct)
        => (await _mediator.Send(new LinkDecisionObjectCommand(decisionId, body.ObjectType, body.ObjectId), ct)).ToActionResult();

    [HttpDelete("{decisionId:guid}/links")]
    [RequirePermission("decisions.manage")]
    public async Task<IActionResult> UnlinkObject(Guid decisionId, [FromBody] LinkObjectBody body, CancellationToken ct)
        => (await _mediator.Send(new UnlinkDecisionObjectCommand(decisionId, body.ObjectType, body.ObjectId), ct)).ToActionResult();

    [HttpPost("{decisionId:guid}/pending-action-items")]
    [RequirePermission("decisions.manage")]
    public async Task<IActionResult> CreatePendingActionItem(Guid decisionId, [FromBody] CreatePendingActionItemBody body, CancellationToken ct)
    {
        var result = await _mediator.Send(
            new CreateDecisionPendingActionItemCommand(
                decisionId,
                body.Title,
                body.Description,
                body.ResponsibleUserId,
                body.DueDate,
                body.Priority),
            ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpGet("dashboard")]
    [RequirePermission("decisions.read")]
    public async Task<IActionResult> Dashboard(CancellationToken ct)
        => (await _mediator.Send(new GetDecisionDashboardQuery(), ct)).ToActionResult();

    [HttpGet("catalog/types")]
    [RequirePermission("decisions.read")]
    public async Task<IActionResult> GetTypes(CancellationToken ct)
        => (await _mediator.Send(new GetDecisionTypesQuery(), ct)).ToActionResult();

    [HttpPost("catalog/types")]
    [RequirePermission("decisions.manage")]
    public async Task<IActionResult> CreateType([FromBody] UpsertCatalogItemBody body, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateDecisionTypeCommand(body.Name, body.Code), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPut("catalog/types/{typeId:guid}")]
    [RequirePermission("decisions.manage")]
    public async Task<IActionResult> UpdateType(Guid typeId, [FromBody] UpsertCatalogItemBody body, CancellationToken ct)
        => (await _mediator.Send(new UpdateDecisionTypeCommand(typeId, body.Name, body.Code, body.IsActive), ct)).ToActionResult();

    [HttpDelete("catalog/types/{typeId:guid}")]
    [RequirePermission("decisions.manage")]
    public async Task<IActionResult> DeleteType(Guid typeId, CancellationToken ct)
        => (await _mediator.Send(new DeleteDecisionTypeCommand(typeId), ct)).ToActionResult();

    [HttpGet("catalog/categories")]
    [RequirePermission("decisions.read")]
    public async Task<IActionResult> GetCategories(CancellationToken ct)
        => (await _mediator.Send(new GetDecisionCategoriesQuery(), ct)).ToActionResult();

    [HttpPost("catalog/categories")]
    [RequirePermission("decisions.manage")]
    public async Task<IActionResult> CreateCategory([FromBody] UpsertCategoryBody body, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateDecisionCategoryCommand(body.Name, body.Code, body.Color), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPut("catalog/categories/{categoryId:guid}")]
    [RequirePermission("decisions.manage")]
    public async Task<IActionResult> UpdateCategory(Guid categoryId, [FromBody] UpsertCategoryBody body, CancellationToken ct)
        => (await _mediator.Send(new UpdateDecisionCategoryCommand(categoryId, body.Name, body.Code, body.Color, body.IsActive), ct)).ToActionResult();

    [HttpDelete("catalog/categories/{categoryId:guid}")]
    [RequirePermission("decisions.manage")]
    public async Task<IActionResult> DeleteCategory(Guid categoryId, CancellationToken ct)
        => (await _mediator.Send(new DeleteDecisionCategoryCommand(categoryId), ct)).ToActionResult();

    public sealed record ApproveBody(string? Note);
    public sealed record RejectBody(string Reason);
    public sealed record CancelBody(string Reason);
    public sealed record LinkObjectBody(string ObjectType, Guid ObjectId);
    public sealed record CreatePendingActionItemBody(
        string Title,
        string? Description,
        Guid? ResponsibleUserId,
        DateTimeOffset? DueDate,
        MeetingPriority Priority);

    public sealed record UpsertCatalogItemBody(string Name, string Code, bool IsActive = true);
    public sealed record UpsertCategoryBody(string Name, string Code, string? Color, bool IsActive = true);
}

