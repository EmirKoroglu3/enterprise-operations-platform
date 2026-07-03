using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Application.Meetings.Attendance;
using EOP.Application.Meetings.Participants;
using EOP.Domain.Meetings.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Meetings;

[ApiController]
[Authorize]
[Route("api/meetings/{meetingId:guid}/participants")]
[Tags("Meetings - Participants")]
public sealed class MeetingParticipantsController : ControllerBase
{
    private readonly IMediator _mediator;

    public MeetingParticipantsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [RequirePermission("meetings.read")]
    public async Task<IActionResult> GetParticipants(Guid meetingId, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetParticipantsQuery(meetingId), cancellationToken)).ToActionResult();

    [HttpPost("users")]
    [RequirePermission("meetings.update")]
    public async Task<IActionResult> AddUserParticipant(Guid meetingId, [FromBody] AddUserBody body, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new AddUserParticipantCommand(meetingId, body.UserId, body.Role, body.AttendanceRequirement),
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPost("departments")]
    [RequirePermission("meetings.update")]
    public async Task<IActionResult> AddDepartmentParticipant(Guid meetingId, [FromBody] AddDepartmentBody body, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new AddDepartmentParticipantCommand(meetingId, body.DepartmentId, body.Role, body.AttendanceRequirement),
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPost("roles")]
    [RequirePermission("meetings.update")]
    public async Task<IActionResult> AddRoleParticipant(Guid meetingId, [FromBody] AddRoleBody body, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new AddRoleParticipantCommand(meetingId, body.RoleId, body.Role, body.AttendanceRequirement),
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPost("external")]
    [RequirePermission("meetings.update")]
    public async Task<IActionResult> AddExternalParticipant(Guid meetingId, [FromBody] AddExternalBody body, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new AddExternalParticipantCommand(meetingId, body.Email, body.Name, body.Role, body.AttendanceRequirement),
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpDelete("{participantId:guid}")]
    [RequirePermission("meetings.update")]
    public async Task<IActionResult> RemoveParticipant(Guid meetingId, Guid participantId, CancellationToken cancellationToken)
        => (await _mediator.Send(new RemoveParticipantCommand(meetingId, participantId), cancellationToken)).ToActionResult();

    [HttpPost("{participantId:guid}/respond")]
    [RequirePermission("meetings.read")]
    public async Task<IActionResult> RespondInvitation(Guid meetingId, Guid participantId, [FromBody] RespondBody body, CancellationToken cancellationToken)
        => (await _mediator.Send(new RespondInvitationCommand(meetingId, participantId, body.Status), cancellationToken)).ToActionResult();

    [HttpPost("{participantId:guid}/check-in")]
    [RequirePermission("meetings.read")]
    public async Task<IActionResult> CheckIn(Guid meetingId, Guid participantId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new CheckInCommand(meetingId, participantId), cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPost("{participantId:guid}/join")]
    [RequirePermission("meetings.read")]
    public async Task<IActionResult> Join(Guid meetingId, Guid participantId, CancellationToken cancellationToken)
        => (await _mediator.Send(new JoinMeetingCommand(meetingId, participantId), cancellationToken)).ToActionResult();

    [HttpPost("{participantId:guid}/leave")]
    [RequirePermission("meetings.read")]
    public async Task<IActionResult> Leave(Guid meetingId, Guid participantId, CancellationToken cancellationToken)
        => (await _mediator.Send(new LeaveMeetingCommand(meetingId, participantId), cancellationToken)).ToActionResult();

    public sealed record AddUserBody(Guid UserId, ParticipantRole Role = ParticipantRole.Participant, AttendanceRequirement AttendanceRequirement = AttendanceRequirement.Optional);
    public sealed record AddDepartmentBody(Guid DepartmentId, ParticipantRole Role = ParticipantRole.Participant, AttendanceRequirement AttendanceRequirement = AttendanceRequirement.Optional);
    public sealed record AddRoleBody(Guid RoleId, ParticipantRole Role = ParticipantRole.Participant, AttendanceRequirement AttendanceRequirement = AttendanceRequirement.Optional);
    public sealed record AddExternalBody(string Email, string? Name, ParticipantRole Role = ParticipantRole.Guest, AttendanceRequirement AttendanceRequirement = AttendanceRequirement.Optional);
    public sealed record RespondBody(InvitationStatus Status);
}
