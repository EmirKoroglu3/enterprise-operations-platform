using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Application.Administration.NotificationTemplates.Commands;
using EOP.Application.Administration.NotificationTemplates.Queries;
using EOP.Domain.Administration.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Admin;

[ApiController]
[Authorize]
[Route("api/admin/notification-templates")]
public sealed class NotificationTemplatesController : ControllerBase
{
    private readonly IMediator _mediator;
    public NotificationTemplatesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [RequirePermission("admin.notifications.manage")]
    public async Task<IActionResult> GetTemplates([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] NotificationTemplateType? type = null, [FromQuery] string? search = null, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetNotificationTemplatesQuery(pageNumber, pageSize, type, search), cancellationToken)).ToActionResult();

    [HttpGet("{templateId:guid}")]
    [RequirePermission("admin.notifications.manage")]
    public async Task<IActionResult> GetTemplate(Guid templateId, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetNotificationTemplateByIdQuery(templateId), cancellationToken)).ToActionResult();

    [HttpPost]
    [RequirePermission("admin.notifications.manage")]
    public async Task<IActionResult> CreateTemplate([FromBody] CreateNotificationTemplateCommand command, CancellationToken cancellationToken)
        => (await _mediator.Send(command, cancellationToken)).ToActionResult();

    [HttpPut("{templateId:guid}")]
    [RequirePermission("admin.notifications.manage")]
    public async Task<IActionResult> UpdateTemplate(Guid templateId, [FromBody] UpdateTemplateBody body, CancellationToken cancellationToken)
        => (await _mediator.Send(new UpdateNotificationTemplateCommand(templateId, body.Name, body.Subject, body.Body, body.IsActive), cancellationToken)).ToActionResult();

    [HttpDelete("{templateId:guid}")]
    [RequirePermission("admin.notifications.manage")]
    public async Task<IActionResult> DeleteTemplate(Guid templateId, CancellationToken cancellationToken)
        => (await _mediator.Send(new DeleteNotificationTemplateCommand(templateId), cancellationToken)).ToActionResult();

    public sealed record UpdateTemplateBody(string Name, string Subject, string Body, bool IsActive);
}
