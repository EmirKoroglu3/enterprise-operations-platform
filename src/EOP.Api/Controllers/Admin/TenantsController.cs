using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Application.Administration.Tenants.Commands;
using EOP.Application.Administration.Tenants.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Admin;

[ApiController]
[Authorize]
[Route("api/admin/tenants")]
public sealed class TenantsController : ControllerBase
{
    private readonly IMediator _mediator;
    public TenantsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [RequirePermission("platform.tenants.manage")]
    public async Task<IActionResult> GetTenants([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetTenantsQuery(pageNumber, pageSize, search), cancellationToken)).ToActionResult();

    [HttpGet("calendars")]
    [RequirePermission("platform.tenants.manage")]
    public async Task<IActionResult> GetCalendars([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetBusinessCalendarsQuery(pageNumber, pageSize), cancellationToken)).ToActionResult();

    [HttpGet("calendars/{calendarId:guid}")]
    [RequirePermission("platform.tenants.manage")]
    public async Task<IActionResult> GetCalendar(Guid calendarId, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetBusinessCalendarByIdQuery(calendarId), cancellationToken)).ToActionResult();

    [HttpPost("calendars")]
    [RequirePermission("platform.tenants.manage")]
    public async Task<IActionResult> CreateCalendar([FromBody] CreateBusinessCalendarCommand command, CancellationToken cancellationToken)
        => (await _mediator.Send(command, cancellationToken)).ToActionResult();

    [HttpPut("calendars/{calendarId:guid}")]
    [RequirePermission("platform.tenants.manage")]
    public async Task<IActionResult> UpdateCalendar(Guid calendarId, [FromBody] UpdateBusinessCalendarBody body, CancellationToken cancellationToken)
        => (await _mediator.Send(new UpdateBusinessCalendarCommand(calendarId, body.TimeZone, body.WorkingDays, body.WorkDayStart, body.WorkDayEnd), cancellationToken)).ToActionResult();

    [HttpDelete("calendars/{calendarId:guid}")]
    [RequirePermission("platform.tenants.manage")]
    public async Task<IActionResult> DeleteCalendar(Guid calendarId, CancellationToken cancellationToken)
        => (await _mediator.Send(new DeleteBusinessCalendarCommand(calendarId), cancellationToken)).ToActionResult();

    [HttpGet("{tenantId:guid}")]
    [RequirePermission("platform.tenants.manage")]
    public async Task<IActionResult> GetTenant(Guid tenantId, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetTenantByIdQuery(tenantId), cancellationToken)).ToActionResult();

    [HttpPost]
    [RequirePermission("platform.tenants.manage")]
    public async Task<IActionResult> CreateTenant([FromBody] CreateTenantCommand command, CancellationToken cancellationToken)
        => (await _mediator.Send(command, cancellationToken)).ToActionResult();

    [HttpPut("{tenantId:guid}")]
    [RequirePermission("platform.tenants.manage")]
    public async Task<IActionResult> UpdateTenant(Guid tenantId, [FromBody] UpdateTenantBody body, CancellationToken cancellationToken)
        => (await _mediator.Send(new UpdateTenantCommand(tenantId, body.Name, body.Configuration), cancellationToken)).ToActionResult();

    [HttpDelete("{tenantId:guid}")]
    [RequirePermission("platform.tenants.manage")]
    public async Task<IActionResult> DeleteTenant(Guid tenantId, CancellationToken cancellationToken)
        => (await _mediator.Send(new DeleteTenantCommand(tenantId), cancellationToken)).ToActionResult();

    [HttpPost("{tenantId:guid}/suspend")]
    [RequirePermission("platform.tenants.manage")]
    public async Task<IActionResult> SuspendTenant(Guid tenantId, CancellationToken cancellationToken)
        => (await _mediator.Send(new SuspendTenantCommand(tenantId), cancellationToken)).ToActionResult();

    [HttpPost("{tenantId:guid}/activate")]
    [RequirePermission("platform.tenants.manage")]
    public async Task<IActionResult> ActivateTenant(Guid tenantId, CancellationToken cancellationToken)
        => (await _mediator.Send(new ActivateTenantCommand(tenantId), cancellationToken)).ToActionResult();

    public sealed record UpdateTenantBody(string Name, IReadOnlyDictionary<string, string>? Configuration);
    public sealed record UpdateBusinessCalendarBody(string TimeZone, string WorkingDays, TimeOnly WorkDayStart, TimeOnly WorkDayEnd);
}
