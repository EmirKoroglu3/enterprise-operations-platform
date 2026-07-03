using EOP.Application.Administration.Common;
using EOP.Application.Search;
using EOP.Application.Search.Models;
using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.BuildingBlocks.Search;
using EOP.Domain.Search.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Search;

[ApiController]
[Authorize]
[Route("api/search")]
[Tags("Search")]
public sealed class SearchController : ControllerBase
{
    private readonly IMediator _mediator;

    public SearchController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [RequirePermission("search.read")]
    public async Task<IActionResult> Search(
        [FromQuery] string q,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
        => (await _mediator.Send(new GlobalSearchQuery(new GlobalSearchRequest(q, PageNumber: pageNumber, PageSize: pageSize)), ct)).ToActionResult();

    [HttpPost("advanced")]
    [RequirePermission("search.advanced")]
    public async Task<IActionResult> AdvancedSearch([FromBody] AdvancedSearchRequest body, CancellationToken ct)
        => (await _mediator.Send(new AdvancedSearchQuery(body), ct)).ToActionResult();

    [HttpGet("suggestions")]
    [RequirePermission("search.read")]
    public async Task<IActionResult> Suggestions([FromQuery] string prefix, CancellationToken ct)
        => (await _mediator.Send(new GetSearchSuggestionsQuery(prefix), ct)).ToActionResult();

    [HttpGet("history")]
    [RequirePermission("search.read")]
    public async Task<IActionResult> History([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => (await _mediator.Send(new GetSearchHistoryQuery(new PaginationRequest(pageNumber, pageSize)), ct)).ToActionResult();

    [HttpGet("saved")]
    [RequirePermission("search.manage")]
    public async Task<IActionResult> GetSaved(CancellationToken ct)
        => (await _mediator.Send(new GetSavedSearchesQuery(), ct)).ToActionResult();

    [HttpPost("saved")]
    [RequirePermission("search.manage")]
    public async Task<IActionResult> SaveSearch([FromBody] SaveSearchRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new SaveSearchCommand(body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpDelete("saved/{id:guid}")]
    [RequirePermission("search.manage")]
    public async Task<IActionResult> DeleteSaved(Guid id, CancellationToken ct)
        => (await _mediator.Send(new DeleteSavedSearchCommand(id), ct)).ToActionResult();

    [HttpPut("saved/{id:guid}/pin")]
    [RequirePermission("search.manage")]
    public async Task<IActionResult> PinSaved(Guid id, [FromQuery] bool pinned = true, CancellationToken ct = default)
        => (await _mediator.Send(new PinSavedSearchCommand(id, pinned), ct)).ToActionResult();

    [HttpGet("dashboard")]
    [RequirePermission("search.read")]
    public async Task<IActionResult> Dashboard(CancellationToken ct)
        => (await _mediator.Send(new GetSearchDashboardQuery(), ct)).ToActionResult();

    [HttpPost("index/{jobType}")]
    [RequirePermission("search.admin")]
    public async Task<IActionResult> TriggerIndex(SearchIndexJobType jobType, CancellationToken ct)
        => (await _mediator.Send(new TriggerSearchIndexJobCommand(jobType), ct)).ToActionResult();
}
