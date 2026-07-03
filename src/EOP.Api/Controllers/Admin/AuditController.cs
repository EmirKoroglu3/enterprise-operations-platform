using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Application.Administration.Audit.Queries;
using EOP.Domain.Identity.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Admin;

[ApiController]
[Authorize]
[Route("api/admin/audit")]
public sealed class AuditController : ControllerBase
{
    private readonly IMediator _mediator;
    public AuditController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [RequirePermission("audit.logs.read")]
    public async Task<IActionResult> GetLogs([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] Guid? userId = null, [FromQuery] AuditAction? action = null, [FromQuery] string? entityType = null, [FromQuery] DateTimeOffset? from = null, [FromQuery] DateTimeOffset? to = null, [FromQuery] string? search = null, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetAuditLogsQuery(pageNumber, pageSize, userId, action, entityType, from, to, search), cancellationToken)).ToActionResult();

    [HttpGet("export")]
    [RequirePermission("audit.logs.export")]
    public async Task<IActionResult> Export([FromQuery] Guid? userId = null, [FromQuery] AuditAction? action = null, [FromQuery] string? entityType = null, [FromQuery] DateTimeOffset? from = null, [FromQuery] DateTimeOffset? to = null, [FromQuery] string? search = null, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new ExportAuditLogsQuery(userId, action, entityType, from, to, search), cancellationToken);
        if (result.IsFailure) return result.ToActionResult();
        return File(result.Value, "text/csv", "audit-logs.csv");
    }

    [HttpGet("users/{userId:guid}/activity")]
    [RequirePermission("audit.logs.read")]
    public async Task<IActionResult> GetUserActivity(Guid userId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetUserActivityQuery(userId, pageNumber, pageSize), cancellationToken)).ToActionResult();

    [HttpGet("{auditLogId:guid}")]
    [RequirePermission("audit.logs.read")]
    public async Task<IActionResult> GetLog(Guid auditLogId, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetAuditLogByIdQuery(auditLogId), cancellationToken)).ToActionResult();
}
