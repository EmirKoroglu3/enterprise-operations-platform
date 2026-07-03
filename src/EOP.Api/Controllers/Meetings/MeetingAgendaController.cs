using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Application.Meetings.AgendaMinutes;
using EOP.Application.Meetings.AgendaMinutes.Models;
using EOP.Domain.Meetings.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Meetings;

[ApiController]
[Authorize]
[Route("api/meetings/{meetingId:guid}/agenda")]
[Tags("Meetings - Agenda")]
public sealed class MeetingAgendaController : ControllerBase
{
    private readonly IMediator _mediator;

    public MeetingAgendaController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [RequirePermission("meetings.agenda.read")]
    public async Task<IActionResult> GetItems(Guid meetingId, CancellationToken ct)
        => (await _mediator.Send(new GetAgendaItemsQuery(meetingId), ct)).ToActionResult();

    [HttpGet("{itemId:guid}")]
    [RequirePermission("meetings.agenda.read")]
    public async Task<IActionResult> GetItem(Guid meetingId, Guid itemId, CancellationToken ct)
        => (await _mediator.Send(new GetAgendaItemByIdQuery(meetingId, itemId), ct)).ToActionResult();

    [HttpPost]
    [RequirePermission("meetings.agenda.manage")]
    public async Task<IActionResult> CreateItem(Guid meetingId, [FromBody] CreateAgendaItemBody body, CancellationToken ct)
    {
        var result = await _mediator.Send(
            new CreateAgendaItemCommand(
                meetingId, body.Title, body.OrderIndex, body.Notes, body.EstimatedDurationMinutes,
                body.ParentAgendaItemId, body.DepartmentId, body.CategoryId, body.IsPrivate,
                body.TagIds, body.PrivateViewerUserIds),
            ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPut("{itemId:guid}")]
    [RequirePermission("meetings.agenda.manage")]
    public async Task<IActionResult> UpdateItem(Guid meetingId, Guid itemId, [FromBody] UpdateAgendaItemBody body, CancellationToken ct)
        => (await _mediator.Send(
            new UpdateAgendaItemCommand(
                meetingId, itemId, body.Title, body.Notes, body.EstimatedDurationMinutes,
                body.OwnerUserId, body.DepartmentId, body.CategoryId, body.IsPrivate,
                body.TagIds, body.PrivateViewerUserIds),
            ct)).ToActionResult();

    [HttpDelete("{itemId:guid}")]
    [RequirePermission("meetings.agenda.manage")]
    public async Task<IActionResult> DeleteItem(Guid meetingId, Guid itemId, CancellationToken ct)
        => (await _mediator.Send(new DeleteAgendaItemCommand(meetingId, itemId), ct)).ToActionResult();

    [HttpPost("reorder")]
    [RequirePermission("meetings.agenda.manage")]
    public async Task<IActionResult> Reorder(Guid meetingId, [FromBody] ReorderAgendaItemsRequest body, CancellationToken ct)
        => (await _mediator.Send(new ReorderAgendaItemsCommand(meetingId, body.Items), ct)).ToActionResult();

    [HttpPost("{itemId:guid}/start")]
    [RequirePermission("meetings.agenda.manage")]
    public async Task<IActionResult> StartItem(Guid meetingId, Guid itemId, CancellationToken ct)
        => (await _mediator.Send(new StartAgendaItemCommand(meetingId, itemId), ct)).ToActionResult();

    [HttpPost("{itemId:guid}/finish")]
    [RequirePermission("meetings.agenda.manage")]
    public async Task<IActionResult> FinishItem(Guid meetingId, Guid itemId, [FromBody] FinishAgendaItemBody? body, CancellationToken ct)
        => (await _mediator.Send(new FinishAgendaItemCommand(meetingId, itemId, body?.ActualDurationMinutes), ct)).ToActionResult();

    [HttpGet("catalog/categories")]
    [RequirePermission("meetings.agenda.read")]
    public async Task<IActionResult> GetCategories(CancellationToken ct)
        => (await _mediator.Send(new GetAgendaCategoriesQuery(), ct)).ToActionResult();

    [HttpGet("catalog/tags")]
    [RequirePermission("meetings.agenda.read")]
    public async Task<IActionResult> GetTags(CancellationToken ct)
        => (await _mediator.Send(new GetAgendaTagsQuery(), ct)).ToActionResult();

    [HttpGet("catalog/templates")]
    [RequirePermission("meetings.agenda.read")]
    public async Task<IActionResult> GetTemplates(CancellationToken ct)
        => (await _mediator.Send(new GetAgendaTemplatesQuery(), ct)).ToActionResult();

    [HttpPost("catalog/templates/{templateId:guid}/apply")]
    [RequirePermission("meetings.agenda.manage")]
    public async Task<IActionResult> ApplyTemplate(Guid meetingId, Guid templateId, CancellationToken ct)
    {
        var result = await _mediator.Send(new ApplyAgendaTemplateCommand(meetingId, templateId), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    public sealed record CreateAgendaItemBody(
        string Title, int OrderIndex, string? Notes = null, int EstimatedDurationMinutes = 15,
        Guid? ParentAgendaItemId = null, Guid? DepartmentId = null, Guid? CategoryId = null,
        bool IsPrivate = false, IReadOnlyList<Guid>? TagIds = null, IReadOnlyList<Guid>? PrivateViewerUserIds = null);

    public sealed record UpdateAgendaItemBody(
        string Title, string? Notes, int EstimatedDurationMinutes, Guid OwnerUserId,
        Guid? DepartmentId, Guid? CategoryId, bool IsPrivate,
        IReadOnlyList<Guid>? TagIds = null, IReadOnlyList<Guid>? PrivateViewerUserIds = null);

    public sealed record FinishAgendaItemBody(int? ActualDurationMinutes);
}
