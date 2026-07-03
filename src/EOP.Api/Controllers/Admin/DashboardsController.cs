using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Application.Administration.Dashboards.Commands;
using EOP.Application.Administration.Dashboards.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Admin;

[ApiController]
[Authorize]
[Route("api/admin/dashboards")]
public sealed class DashboardsController : ControllerBase
{
    private readonly IMediator _mediator;
    public DashboardsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [RequirePermission("admin.dashboard.manage")]
    public async Task<IActionResult> GetDashboards([FromQuery] Guid? userId, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetDashboardsQuery(userId), cancellationToken)).ToActionResult();

    [HttpGet("{dashboardId:guid}")]
    [RequirePermission("admin.dashboard.manage")]
    public async Task<IActionResult> GetDashboard(Guid dashboardId, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetDashboardByIdQuery(dashboardId), cancellationToken)).ToActionResult();

    [HttpPost]
    [RequirePermission("admin.dashboard.manage")]
    public async Task<IActionResult> CreateDashboard([FromBody] CreateDashboardCommand command, CancellationToken cancellationToken)
        => (await _mediator.Send(command, cancellationToken)).ToActionResult();

    [HttpPut("{dashboardId:guid}")]
    [RequirePermission("admin.dashboard.manage")]
    public async Task<IActionResult> UpdateDashboard(Guid dashboardId, [FromBody] UpdateDashboardBody body, CancellationToken cancellationToken)
        => (await _mediator.Send(new UpdateDashboardCommand(dashboardId, body.Name, body.IsDefault, body.LayoutJson), cancellationToken)).ToActionResult();

    [HttpDelete("{dashboardId:guid}")]
    [RequirePermission("admin.dashboard.manage")]
    public async Task<IActionResult> DeleteDashboard(Guid dashboardId, CancellationToken cancellationToken)
        => (await _mediator.Send(new DeleteDashboardCommand(dashboardId), cancellationToken)).ToActionResult();

    [HttpPost("{dashboardId:guid}/widgets")]
    [RequirePermission("admin.dashboard.manage")]
    public async Task<IActionResult> AddWidget(Guid dashboardId, [FromBody] AddWidgetBody body, CancellationToken cancellationToken)
        => (await _mediator.Send(new AddWidgetCommand(dashboardId, body.WidgetType, body.Title, body.ConfigurationJson, body.DisplayOrder), cancellationToken)).ToActionResult();

    [HttpPut("{dashboardId:guid}/widgets/{widgetId:guid}")]
    [RequirePermission("admin.dashboard.manage")]
    public async Task<IActionResult> UpdateWidget(Guid dashboardId, Guid widgetId, [FromBody] UpdateWidgetBody body, CancellationToken cancellationToken)
        => (await _mediator.Send(new UpdateWidgetCommand(dashboardId, widgetId, body.Title, body.ConfigurationJson, body.DisplayOrder), cancellationToken)).ToActionResult();

    [HttpDelete("{dashboardId:guid}/widgets/{widgetId:guid}")]
    [RequirePermission("admin.dashboard.manage")]
    public async Task<IActionResult> RemoveWidget(Guid dashboardId, Guid widgetId, CancellationToken cancellationToken)
        => (await _mediator.Send(new RemoveWidgetCommand(dashboardId, widgetId), cancellationToken)).ToActionResult();

    public sealed record AddWidgetBody(string WidgetType, string Title, string ConfigurationJson, int DisplayOrder);
    public sealed record UpdateDashboardBody(string Name, bool IsDefault, string LayoutJson);
    public sealed record UpdateWidgetBody(string Title, string ConfigurationJson, int DisplayOrder);
}
