using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Application.Meetings.AgendaMinutes;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Meetings;

[ApiController]
[Authorize]
[Route("api/meetings/{meetingId:guid}/session")]
[Tags("Meetings - Live Session")]
public sealed class MeetingSessionController : ControllerBase
{
    private readonly IMediator _mediator;
    public MeetingSessionController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [RequirePermission("meetings.agenda.read")]
    public async Task<IActionResult> Get(Guid meetingId, CancellationToken ct)
        => (await _mediator.Send(new GetSessionQuery(meetingId), ct)).ToActionResult();

    [HttpPost("start")]
    [RequirePermission("meetings.session.manage")]
    public async Task<IActionResult> Start(Guid meetingId, CancellationToken ct)
    {
        var result = await _mediator.Send(new StartSessionCommand(meetingId), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPost("pause")]
    [RequirePermission("meetings.session.manage")]
    public async Task<IActionResult> Pause(Guid meetingId, CancellationToken ct)
        => (await _mediator.Send(new PauseSessionCommand(meetingId), ct)).ToActionResult();

    [HttpPost("resume")]
    [RequirePermission("meetings.session.manage")]
    public async Task<IActionResult> Resume(Guid meetingId, CancellationToken ct)
        => (await _mediator.Send(new ResumeSessionCommand(meetingId), ct)).ToActionResult();

    [HttpPost("finish")]
    [RequirePermission("meetings.session.manage")]
    public async Task<IActionResult> Finish(Guid meetingId, CancellationToken ct)
        => (await _mediator.Send(new FinishSessionCommand(meetingId), ct)).ToActionResult();
}
