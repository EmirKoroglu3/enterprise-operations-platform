using EOP.Application.Analytics;
using EOP.Application.Analytics.Models;
using EOP.Application.Administration.Common;
using EOP.Api.Authorization;
using EOP.Api.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Analytics;

[ApiController]
[Authorize]
[Route("api/analytics")]
[Tags("Analytics")]
public sealed class AnalyticsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AnalyticsController(IMediator mediator) => _mediator = mediator;

    [HttpGet("executive")]
    [RequirePermission("analytics.executive")]
    public async Task<IActionResult> GetExecutive([FromQuery] AnalyticsGlobalFilter? filter, CancellationToken ct)
        => (await _mediator.Send(new GetExecutiveDashboardQuery(filter), ct)).ToActionResult();

    [HttpGet("personal")]
    [RequirePermission("analytics.read")]
    public async Task<IActionResult> GetPersonal([FromQuery] AnalyticsGlobalFilter? filter, CancellationToken ct)
        => (await _mediator.Send(new GetPersonalDashboardQuery(filter), ct)).ToActionResult();

    [HttpGet("departments/{departmentId:guid?}")]
    [RequirePermission("analytics.department")]
    public async Task<IActionResult> GetDepartment(Guid? departmentId, [FromQuery] AnalyticsGlobalFilter? filter, CancellationToken ct)
        => (await _mediator.Send(new GetDepartmentDashboardQuery(departmentId, filter), ct)).ToActionResult();

    [HttpGet("kpis")]
    [RequirePermission("analytics.read")]
    public async Task<IActionResult> GetKpis([FromQuery] AnalyticsGlobalFilter? filter, CancellationToken ct)
        => (await _mediator.Send(new GetAnalyticsKpisQuery(filter), ct)).ToActionResult();

    [HttpGet("widgets/catalog")]
    [RequirePermission("analytics.read")]
    public async Task<IActionResult> GetWidgetCatalog(CancellationToken ct)
        => (await _mediator.Send(new GetAnalyticsWidgetCatalogQuery(), ct)).ToActionResult();

    [HttpGet("widgets/layout")]
    [RequirePermission("analytics.read")]
    public async Task<IActionResult> GetWidgetLayout([FromQuery] Guid? dashboardId, CancellationToken ct)
        => (await _mediator.Send(new GetAnalyticsWidgetLayoutQuery(dashboardId), ct)).ToActionResult();

    [HttpPut("widgets/layout")]
    [RequirePermission("analytics.manage")]
    public async Task<IActionResult> SaveWidgetLayout([FromBody] SaveAnalyticsLayoutRequest body, CancellationToken ct)
        => (await _mediator.Send(new SaveAnalyticsWidgetLayoutCommand(body), ct)).ToActionResult();

    [HttpPost("reports/export")]
    [RequirePermission("analytics.export")]
    public async Task<IActionResult> ExportReport([FromBody] AnalyticsExportRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new ExportAnalyticsReportCommand(body), ct);
        if (!result.IsSuccess) return result.ToActionResult();
        return File(result.Value!.Content, result.Value.ContentType, result.Value.FileName);
    }

    [HttpPost("reports/scheduled")]
    [RequirePermission("analytics.manage")]
    public async Task<IActionResult> CreateScheduledReport([FromBody] CreateScheduledReportRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateScheduledAnalyticsReportCommand(body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpGet("reports/scheduled")]
    [RequirePermission("analytics.manage")]
    public async Task<IActionResult> SearchScheduledReports([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => (await _mediator.Send(new SearchScheduledAnalyticsReportsQuery(new PaginationRequest(pageNumber, pageSize)), ct)).ToActionResult();

    [HttpGet("search")]
    [RequirePermission("analytics.read")]
    public async Task<IActionResult> Search([FromQuery] string q, CancellationToken ct)
        => (await _mediator.Send(new SearchAnalyticsQuery(q), ct)).ToActionResult();

    [HttpPost("cache/invalidate")]
    [RequirePermission("analytics.manage")]
    public async Task<IActionResult> InvalidateCache(CancellationToken ct)
        => (await _mediator.Send(new InvalidateAnalyticsCacheCommand(), ct)).ToActionResult();
}
