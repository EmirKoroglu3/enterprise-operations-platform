using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Application.Meetings.Catalog;
using EOP.Application.Meetings.Catalog.Commands;
using EOP.Domain.Meetings.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Meetings;

[ApiController]
[Authorize]
[Route("api/meetings/catalog")]
[Tags("Meetings - Catalog")]
public sealed class MeetingCatalogController : ControllerBase
{
    private readonly IMediator _mediator;

    public MeetingCatalogController(IMediator mediator) => _mediator = mediator;

    [HttpGet("types")]
    [RequirePermission("meetings.read")]
    public async Task<IActionResult> GetTypes([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetMeetingTypesQuery(pageNumber, pageSize), cancellationToken)).ToActionResult();

    [HttpGet("types/{typeId:guid}")]
    [RequirePermission("meetings.read")]
    public async Task<IActionResult> GetType(Guid typeId, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetMeetingTypeByIdQuery(typeId), cancellationToken)).ToActionResult();

    [HttpPost("types")]
    [RequirePermission("meetings.manage")]
    public async Task<IActionResult> CreateType([FromBody] CreateMeetingTypeCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.IsSuccess ? CreatedAtAction(nameof(GetType), new { typeId = result.Value }, result.Value) : result.ToActionResult();
    }

    [HttpPut("types/{typeId:guid}")]
    [RequirePermission("meetings.manage")]
    public async Task<IActionResult> UpdateType(Guid typeId, [FromBody] UpdateTypeBody body, CancellationToken cancellationToken)
        => (await _mediator.Send(new UpdateMeetingTypeCommand(typeId, body.Name, body.Description, body.IsActive), cancellationToken)).ToActionResult();

    [HttpDelete("types/{typeId:guid}")]
    [RequirePermission("meetings.manage")]
    public async Task<IActionResult> DeleteType(Guid typeId, CancellationToken cancellationToken)
        => (await _mediator.Send(new DeleteMeetingTypeCommand(typeId), cancellationToken)).ToActionResult();

    [HttpGet("categories")]
    [RequirePermission("meetings.read")]
    public async Task<IActionResult> GetCategories([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetMeetingCategoriesQuery(pageNumber, pageSize), cancellationToken)).ToActionResult();

    [HttpGet("categories/{categoryId:guid}")]
    [RequirePermission("meetings.read")]
    public async Task<IActionResult> GetCategory(Guid categoryId, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetMeetingCategoryByIdQuery(categoryId), cancellationToken)).ToActionResult();

    [HttpPost("categories")]
    [RequirePermission("meetings.manage")]
    public async Task<IActionResult> CreateCategory([FromBody] CreateMeetingCategoryCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.IsSuccess ? CreatedAtAction(nameof(GetCategory), new { categoryId = result.Value }, result.Value) : result.ToActionResult();
    }

    [HttpPut("categories/{categoryId:guid}")]
    [RequirePermission("meetings.manage")]
    public async Task<IActionResult> UpdateCategory(Guid categoryId, [FromBody] UpdateCategoryBody body, CancellationToken cancellationToken)
        => (await _mediator.Send(new UpdateMeetingCategoryCommand(categoryId, body.Name, body.Color, body.IsActive), cancellationToken)).ToActionResult();

    [HttpDelete("categories/{categoryId:guid}")]
    [RequirePermission("meetings.manage")]
    public async Task<IActionResult> DeleteCategory(Guid categoryId, CancellationToken cancellationToken)
        => (await _mediator.Send(new DeleteMeetingCategoryCommand(categoryId), cancellationToken)).ToActionResult();

    [HttpGet("labels")]
    [RequirePermission("meetings.read")]
    public async Task<IActionResult> GetLabels([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetMeetingLabelsQuery(pageNumber, pageSize), cancellationToken)).ToActionResult();

    [HttpGet("labels/{labelId:guid}")]
    [RequirePermission("meetings.read")]
    public async Task<IActionResult> GetLabel(Guid labelId, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetMeetingLabelByIdQuery(labelId), cancellationToken)).ToActionResult();

    [HttpPost("labels")]
    [RequirePermission("meetings.manage")]
    public async Task<IActionResult> CreateLabel([FromBody] CreateMeetingLabelCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.IsSuccess ? CreatedAtAction(nameof(GetLabel), new { labelId = result.Value }, result.Value) : result.ToActionResult();
    }

    [HttpPut("labels/{labelId:guid}")]
    [RequirePermission("meetings.manage")]
    public async Task<IActionResult> UpdateLabel(Guid labelId, [FromBody] UpdateLabelBody body, CancellationToken cancellationToken)
        => (await _mediator.Send(new UpdateMeetingLabelCommand(labelId, body.Name, body.Color), cancellationToken)).ToActionResult();

    [HttpDelete("labels/{labelId:guid}")]
    [RequirePermission("meetings.manage")]
    public async Task<IActionResult> DeleteLabel(Guid labelId, CancellationToken cancellationToken)
        => (await _mediator.Send(new DeleteMeetingLabelCommand(labelId), cancellationToken)).ToActionResult();

    [HttpGet("templates")]
    [RequirePermission("meetings.read")]
    public async Task<IActionResult> GetTemplates([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetMeetingTemplatesQuery(pageNumber, pageSize), cancellationToken)).ToActionResult();

    [HttpGet("templates/{templateId:guid}")]
    [RequirePermission("meetings.read")]
    public async Task<IActionResult> GetTemplate(Guid templateId, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetMeetingTemplateByIdQuery(templateId), cancellationToken)).ToActionResult();

    [HttpPost("templates")]
    [RequirePermission("meetings.manage")]
    public async Task<IActionResult> CreateTemplate([FromBody] CreateMeetingTemplateCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.IsSuccess ? CreatedAtAction(nameof(GetTemplate), new { templateId = result.Value }, result.Value) : result.ToActionResult();
    }

    [HttpPut("templates/{templateId:guid}")]
    [RequirePermission("meetings.manage")]
    public async Task<IActionResult> UpdateTemplate(Guid templateId, [FromBody] UpdateTemplateBody body, CancellationToken cancellationToken)
        => (await _mediator.Send(
            new UpdateMeetingTemplateCommand(
                templateId,
                body.Name,
                body.Description,
                body.MeetingTypeId,
                body.CategoryId,
                body.DefaultFormat,
                body.DefaultScope,
                body.DefaultPriority,
                body.DefaultDurationMinutes,
                body.IsActive),
            cancellationToken)).ToActionResult();

    [HttpDelete("templates/{templateId:guid}")]
    [RequirePermission("meetings.manage")]
    public async Task<IActionResult> DeleteTemplate(Guid templateId, CancellationToken cancellationToken)
        => (await _mediator.Send(new DeleteMeetingTemplateCommand(templateId), cancellationToken)).ToActionResult();

    [HttpGet("rooms")]
    [RequirePermission("meetings.read")]
    public async Task<IActionResult> GetRooms([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetMeetingRoomsQuery(pageNumber, pageSize), cancellationToken)).ToActionResult();

    [HttpGet("rooms/{roomId:guid}")]
    [RequirePermission("meetings.read")]
    public async Task<IActionResult> GetRoom(Guid roomId, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetMeetingRoomByIdQuery(roomId), cancellationToken)).ToActionResult();

    [HttpPost("rooms")]
    [RequirePermission("meetings.manage")]
    public async Task<IActionResult> CreateRoom([FromBody] CreateMeetingRoomCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.IsSuccess ? CreatedAtAction(nameof(GetRoom), new { roomId = result.Value }, result.Value) : result.ToActionResult();
    }

    [HttpPut("rooms/{roomId:guid}")]
    [RequirePermission("meetings.manage")]
    public async Task<IActionResult> UpdateRoom(Guid roomId, [FromBody] UpdateRoomBody body, CancellationToken cancellationToken)
        => (await _mediator.Send(new UpdateMeetingRoomCommand(roomId, body.Name, body.Location, body.Capacity, body.IsActive), cancellationToken)).ToActionResult();

    [HttpDelete("rooms/{roomId:guid}")]
    [RequirePermission("meetings.manage")]
    public async Task<IActionResult> DeleteRoom(Guid roomId, CancellationToken cancellationToken)
        => (await _mediator.Send(new DeleteMeetingRoomCommand(roomId), cancellationToken)).ToActionResult();

    public sealed record UpdateTypeBody(string Name, string? Description, bool IsActive);
    public sealed record UpdateCategoryBody(string Name, string? Color, bool IsActive);
    public sealed record UpdateLabelBody(string Name, string Color);
    public sealed record UpdateTemplateBody(
        string Name,
        string? Description,
        Guid? MeetingTypeId,
        Guid? CategoryId,
        MeetingFormat DefaultFormat,
        MeetingScope DefaultScope,
        MeetingPriority DefaultPriority,
        int DefaultDurationMinutes,
        bool IsActive);
    public sealed record UpdateRoomBody(string Name, string? Location, int Capacity, bool IsActive);
}
