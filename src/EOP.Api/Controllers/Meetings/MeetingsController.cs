using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Application.Common.Models;
using EOP.Application.Meetings.Commands;
using EOP.Application.Meetings.Documents;
using EOP.Application.Meetings.Models;
using EOP.Application.Meetings.Queries;
using EOP.Domain.Meetings.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Meetings;

[ApiController]
[Authorize]
[Route("api/meetings")]
[Tags("Meetings")]
public sealed class MeetingsController : ControllerBase
{
    private readonly IMediator _mediator;

    public MeetingsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [RequirePermission("meetings.read")]
    [ProducesResponseType(typeof(PaginatedList<MeetingListItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetMeetings(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        [FromQuery] MeetingStatus? status = null,
        [FromQuery] DateTimeOffset? startFrom = null,
        [FromQuery] DateTimeOffset? startTo = null,
        [FromQuery] MeetingListSort sort = MeetingListSort.StartAtDesc,
        CancellationToken cancellationToken = default)
        => (await _mediator.Send(
            new GetMeetingsQuery(pageNumber, pageSize, search, status, startFrom, startTo, sort),
            cancellationToken)).ToActionResult();

    [HttpGet("{meetingId:guid}", Name = "GetMeeting")]
    [RequirePermission("meetings.read")]
    public async Task<IActionResult> GetMeeting(Guid meetingId, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetMeetingByIdQuery(meetingId), cancellationToken)).ToActionResult();

    [HttpPost]
    [RequirePermission("meetings.create")]
    public async Task<IActionResult> CreateMeeting([FromBody] CreateMeetingBody body, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new CreateMeetingCommand(
                body.Title,
                body.StartAt,
                body.EndAt,
                body.Description,
                body.DepartmentId,
                body.CompanyId,
                body.MeetingTypeId,
                body.CategoryId,
                body.TemplateId,
                body.Format,
                body.Scope,
                body.Priority,
                body.MeetingRoomId,
                body.Capacity,
                body.OnlineMeetingUrl,
                body.TimeZone,
                body.LabelIds),
            cancellationToken);

        return result.ToCreatedResult("GetMeeting", new { meetingId = result.IsSuccess ? result.Value : Guid.Empty });
    }

    [HttpPut("{meetingId:guid}")]
    [RequirePermission("meetings.update")]
    public async Task<IActionResult> UpdateMeeting(Guid meetingId, [FromBody] UpdateMeetingBody body, CancellationToken cancellationToken)
        => (await _mediator.Send(
            new UpdateMeetingCommand(
                meetingId,
                body.Title,
                body.StartAt,
                body.EndAt,
                body.Description,
                body.TimeZone,
                body.Format,
                body.Scope,
                body.Priority,
                body.MeetingTypeId,
                body.CategoryId,
                body.MeetingRoomId,
                body.Capacity,
                body.OnlineMeetingUrl,
                body.DepartmentId,
                body.CompanyId,
                body.LabelIds),
            cancellationToken)).ToActionResult();

    [HttpDelete("{meetingId:guid}")]
    [RequirePermission("meetings.delete")]
    public async Task<IActionResult> DeleteMeeting(Guid meetingId, CancellationToken cancellationToken)
        => (await _mediator.Send(new DeleteMeetingCommand(meetingId), cancellationToken)).ToActionResult();

    [HttpPost("{meetingId:guid}/publish")]
    [RequirePermission("meetings.publish")]
    public async Task<IActionResult> PublishMeeting(Guid meetingId, CancellationToken cancellationToken)
        => (await _mediator.Send(new PublishMeetingCommand(meetingId), cancellationToken)).ToActionResult();

    [HttpPost("{meetingId:guid}/cancel")]
    [RequirePermission("meetings.update")]
    public async Task<IActionResult> CancelMeeting(Guid meetingId, [FromBody] CancelMeetingBody body, CancellationToken cancellationToken)
        => (await _mediator.Send(new CancelMeetingCommand(meetingId, body.Reason), cancellationToken)).ToActionResult();

    [HttpPost("{meetingId:guid}/reschedule")]
    [RequirePermission("meetings.update")]
    public async Task<IActionResult> RescheduleMeeting(Guid meetingId, [FromBody] RescheduleMeetingBody body, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new RescheduleMeetingCommand(meetingId, body.NewStartAt, body.NewEndAt), cancellationToken);
        return result.ToCreatedResult("GetMeeting", new { meetingId = result.IsSuccess ? result.Value : Guid.Empty });
    }

    [HttpGet("{meetingId:guid}/documents")]
    [RequirePermission("meetings.read")]
    public async Task<IActionResult> GetDocuments(Guid meetingId, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetDocumentsQuery(meetingId), cancellationToken)).ToActionResult();

    [HttpPost("{meetingId:guid}/documents")]
    [RequirePermission("meetings.update")]
    public async Task<IActionResult> AddDocument(Guid meetingId, [FromBody] AddDocumentBody body, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new AddDocumentCommand(
                meetingId,
                body.DocumentType,
                body.FileName,
                body.ContentType,
                body.SizeInBytes,
                body.StorageKey,
                body.StoredFileId),
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpDelete("{meetingId:guid}/documents/{documentId:guid}")]
    [RequirePermission("meetings.update")]
    public async Task<IActionResult> RemoveDocument(Guid meetingId, Guid documentId, CancellationToken cancellationToken)
        => (await _mediator.Send(new RemoveDocumentCommand(meetingId, documentId), cancellationToken)).ToActionResult();

    public sealed record AddDocumentBody(
        MeetingDocumentType DocumentType,
        string FileName,
        string ContentType,
        long SizeInBytes,
        string StorageKey,
        Guid? StoredFileId = null);

    public sealed record CreateMeetingBody(
        string Title,
        DateTimeOffset StartAt,
        DateTimeOffset EndAt,
        string? Description = null,
        Guid? DepartmentId = null,
        Guid? CompanyId = null,
        Guid? MeetingTypeId = null,
        Guid? CategoryId = null,
        Guid? TemplateId = null,
        MeetingFormat Format = MeetingFormat.Online,
        MeetingScope Scope = MeetingScope.Internal,
        MeetingPriority Priority = MeetingPriority.Medium,
        Guid? MeetingRoomId = null,
        int? Capacity = null,
        string? OnlineMeetingUrl = null,
        string TimeZone = "UTC",
        IReadOnlyList<Guid>? LabelIds = null);

    public sealed record UpdateMeetingBody(
        string Title,
        DateTimeOffset StartAt,
        DateTimeOffset EndAt,
        string? Description,
        string TimeZone,
        MeetingFormat Format,
        MeetingScope Scope,
        MeetingPriority Priority,
        Guid? MeetingTypeId,
        Guid? CategoryId,
        Guid? MeetingRoomId,
        int? Capacity,
        string? OnlineMeetingUrl,
        Guid? DepartmentId,
        Guid? CompanyId,
        IReadOnlyList<Guid>? LabelIds = null);

    public sealed record CancelMeetingBody(string? Reason);
    public sealed record RescheduleMeetingBody(DateTimeOffset NewStartAt, DateTimeOffset NewEndAt);
}
