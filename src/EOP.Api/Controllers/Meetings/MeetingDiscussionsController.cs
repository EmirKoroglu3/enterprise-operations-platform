using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Application.Meetings.AgendaMinutes;
using EOP.Domain.Meetings.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Meetings;

[ApiController]
[Authorize]
[Route("api/meetings/{meetingId:guid}/discussions")]
[Tags("Meetings - Discussions")]
public sealed class MeetingDiscussionsController : ControllerBase
{
    private readonly IMediator _mediator;
    public MeetingDiscussionsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [RequirePermission("meetings.agenda.read")]
    public async Task<IActionResult> Get(Guid meetingId, CancellationToken ct)
        => (await _mediator.Send(new GetDiscussionsQuery(meetingId), ct)).ToActionResult();

    [HttpPost]
    [RequirePermission("meetings.agenda.manage")]
    public async Task<IActionResult> Create(Guid meetingId, [FromBody] CreateDiscussionBody body, CancellationToken ct)
    {
        var result = await _mediator.Send(
            new CreateDiscussionCommand(meetingId, body.Title, body.Summary, body.AgendaItemId, body.ParticipantUserIds), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPut("{discussionId:guid}")]
    [RequirePermission("meetings.agenda.manage")]
    public async Task<IActionResult> Update(Guid meetingId, Guid discussionId, [FromBody] UpdateDiscussionBody body, CancellationToken ct)
        => (await _mediator.Send(
            new UpdateDiscussionCommand(meetingId, discussionId, body.Title, body.Summary, body.Status), ct)).ToActionResult();

    public sealed record CreateDiscussionBody(
        string Title, string? Summary, Guid? AgendaItemId, IReadOnlyList<Guid>? ParticipantUserIds);

    public sealed record UpdateDiscussionBody(string Title, string? Summary, DiscussionStatus Status);
}

[ApiController]
[Authorize]
[Route("api/meetings/{meetingId:guid}/timeline")]
[Tags("Meetings - Timeline")]
public sealed class MeetingTimelineController : ControllerBase
{
    private readonly IMediator _mediator;
    public MeetingTimelineController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [RequirePermission("meetings.agenda.read")]
    public async Task<IActionResult> Get(Guid meetingId, CancellationToken ct)
        => (await _mediator.Send(new GetTimelineQuery(meetingId), ct)).ToActionResult();
}
