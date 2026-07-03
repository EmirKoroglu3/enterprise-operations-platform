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
[Route("api/meetings/{meetingId:guid}/minutes")]
[Tags("Meetings - Minutes")]
public sealed class MeetingMinutesController : ControllerBase
{
    private readonly IMediator _mediator;
    public MeetingMinutesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [RequirePermission("meetings.minutes.read")]
    public async Task<IActionResult> Get(Guid meetingId, CancellationToken ct)
        => (await _mediator.Send(new GetMinutesQuery(meetingId), ct)).ToActionResult();

    [HttpPost]
    [RequirePermission("meetings.minutes.manage")]
    public async Task<IActionResult> Ensure(Guid meetingId, CancellationToken ct)
    {
        var result = await _mediator.Send(new EnsureMinutesCommand(meetingId), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPost("sections")]
    [RequirePermission("meetings.minutes.manage")]
    public async Task<IActionResult> AddSection(Guid meetingId, [FromBody] CreateMinutesSectionBody body, CancellationToken ct)
    {
        var result = await _mediator.Send(
            new AddMinutesSectionCommand(meetingId, body.Title, body.ContentHtml, body.OrderIndex, body.AgendaItemId), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPut("sections/{sectionId:guid}")]
    [RequirePermission("meetings.minutes.manage")]
    public async Task<IActionResult> UpdateSection(Guid meetingId, Guid sectionId, [FromBody] UpdateMinutesSectionBody body, CancellationToken ct)
        => (await _mediator.Send(
            new UpdateMinutesSectionCommand(meetingId, sectionId, body.Title, body.ContentHtml, body.AgendaItemId), ct)).ToActionResult();

    [HttpDelete("sections/{sectionId:guid}")]
    [RequirePermission("meetings.minutes.manage")]
    public async Task<IActionResult> DeleteSection(Guid meetingId, Guid sectionId, CancellationToken ct)
        => (await _mediator.Send(new DeleteMinutesSectionCommand(meetingId, sectionId), ct)).ToActionResult();

    [HttpPost("auto-save")]
    [RequirePermission("meetings.minutes.manage")]
    public async Task<IActionResult> AutoSave(Guid meetingId, CancellationToken ct)
        => (await _mediator.Send(new AutoSaveMinutesCommand(meetingId), ct)).ToActionResult();

    [HttpPost("publish")]
    [RequirePermission("meetings.minutes.manage")]
    public async Task<IActionResult> Publish(Guid meetingId, CancellationToken ct)
        => (await _mediator.Send(new PublishMinutesCommand(meetingId), ct)).ToActionResult();

    [HttpGet("versions")]
    [RequirePermission("meetings.minutes.read")]
    public async Task<IActionResult> GetVersions(Guid meetingId, CancellationToken ct)
        => (await _mediator.Send(new GetMinutesVersionsQuery(meetingId), ct)).ToActionResult();

    [HttpPost("versions/{versionId:guid}/restore")]
    [RequirePermission("meetings.minutes.manage")]
    public async Task<IActionResult> RestoreVersion(Guid meetingId, Guid versionId, CancellationToken ct)
        => (await _mediator.Send(new RestoreMinutesVersionCommand(meetingId, versionId), ct)).ToActionResult();

    [HttpPost("sections/{sectionId:guid}/speaker-notes")]
    [RequirePermission("meetings.minutes.manage")]
    public async Task<IActionResult> AddSpeakerNote(Guid meetingId, Guid sectionId, [FromBody] AddSpeakerNoteBody body, CancellationToken ct)
    {
        var result = await _mediator.Send(
            new AddSpeakerNoteCommand(meetingId, sectionId, body.SpeakerUserId, body.Note, body.NotedAt), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPost("sections/{sectionId:guid}/comments")]
    [RequirePermission("meetings.minutes.manage")]
    public async Task<IActionResult> AddComment(Guid meetingId, Guid sectionId, [FromBody] AddMinutesCommentBody body, CancellationToken ct)
    {
        var result = await _mediator.Send(
            new AddMinutesCommentCommand(meetingId, sectionId, body.Content, body.MentionedUserId), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPost("pending-decisions")]
    [RequirePermission("meetings.minutes.manage")]
    public async Task<IActionResult> CreatePendingDecision(Guid meetingId, [FromBody] CreatePendingDecisionBody body, CancellationToken ct)
    {
        var result = await _mediator.Send(
            new CreatePendingDecisionCommand(meetingId, body.Title, body.Description, body.MinutesSectionId, body.DiscussionItemId), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpGet("pending-decisions")]
    [RequirePermission("meetings.minutes.read")]
    public async Task<IActionResult> GetPendingDecisions(Guid meetingId, CancellationToken ct)
        => (await _mediator.Send(new GetPendingDecisionsQuery(meetingId), ct)).ToActionResult();

    [HttpPost("pending-action-items")]
    [RequirePermission("meetings.minutes.manage")]
    public async Task<IActionResult> CreatePendingActionItem(Guid meetingId, [FromBody] CreatePendingActionItemBody body, CancellationToken ct)
    {
        var result = await _mediator.Send(
            new CreatePendingActionItemCommand(
                meetingId, body.Title, body.Description, body.ResponsibleUserId,
                body.DueDate, body.Priority, body.MinutesSectionId), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpGet("pending-action-items")]
    [RequirePermission("meetings.minutes.read")]
    public async Task<IActionResult> GetPendingActionItems(Guid meetingId, CancellationToken ct)
        => (await _mediator.Send(new GetPendingActionItemsQuery(meetingId), ct)).ToActionResult();

    public sealed record CreateMinutesSectionBody(string Title, string ContentHtml, int OrderIndex, Guid? AgendaItemId = null);
    public sealed record UpdateMinutesSectionBody(string Title, string ContentHtml, Guid? AgendaItemId);
    public sealed record AddSpeakerNoteBody(Guid SpeakerUserId, string Note, DateTimeOffset NotedAt);
    public sealed record AddMinutesCommentBody(string Content, Guid? MentionedUserId);
    public sealed record CreatePendingDecisionBody(string Title, string? Description, Guid? MinutesSectionId, Guid? DiscussionItemId);
    public sealed record CreatePendingActionItemBody(
        string Title, string? Description, Guid? ResponsibleUserId,
        DateTimeOffset? DueDate, MeetingPriority Priority, Guid? MinutesSectionId);
}
