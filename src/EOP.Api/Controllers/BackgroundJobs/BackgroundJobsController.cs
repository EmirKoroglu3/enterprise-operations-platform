using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Application.Administration.Common;
using EOP.Application.BackgroundJobs;
using EOP.Application.BackgroundJobs.Models;
using EOP.Application.Common.Models;
using EOP.Domain.BackgroundJobs.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.BackgroundJobs;

[ApiController]
[Authorize]
[Route("api/background-jobs")]
[Tags("Background Jobs")]
public sealed class BackgroundJobsController : ControllerBase
{
    private readonly IMediator _mediator;

    public BackgroundJobsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [RequirePermission("jobs.read")]
    public async Task<IActionResult> Search(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] BackgroundJobExecutionState? state = null,
        [FromQuery] BackgroundJobScheduleType? scheduleType = null,
        [FromQuery] BackgroundJobSourceType? sourceType = null,
        [FromQuery] string? handlerKey = null,
        [FromQuery] string? correlationId = null,
        [FromQuery] DateTimeOffset? from = null,
        [FromQuery] DateTimeOffset? to = null,
        [FromQuery] string? keywords = null,
        CancellationToken ct = default)
    {
        var pagination = new PaginationRequest(pageNumber, pageSize);
        var filter = new BackgroundJobExecutionSearchFilter(
            HandlerKey: handlerKey,
            State: state,
            ScheduleType: scheduleType,
            SourceType: sourceType,
            CorrelationId: correlationId,
            From: from,
            To: to,
            Keywords: keywords);

        return (await _mediator.Send(new SearchBackgroundJobExecutionsQuery(pagination, filter), ct)).ToActionResult();
    }

    [HttpGet("{executionId:guid}")]
    [RequirePermission("jobs.read")]
    public async Task<IActionResult> GetById(Guid executionId, CancellationToken ct)
        => (await _mediator.Send(new GetBackgroundJobExecutionByIdQuery(executionId), ct)).ToActionResult();

    [HttpGet("{executionId:guid}/history")]
    [RequirePermission("jobs.read")]
    public async Task<IActionResult> GetHistory(Guid executionId, CancellationToken ct)
        => (await _mediator.Send(new GetBackgroundJobExecutionAttemptsQuery(executionId), ct)).ToActionResult();

    [HttpGet("dashboard")]
    [RequirePermission("jobs.monitor")]
    public async Task<IActionResult> GetDashboard(CancellationToken ct)
        => (await _mediator.Send(new GetBackgroundJobDashboardQuery(), ct)).ToActionResult();

    [HttpGet("scheduler")]
    [RequirePermission("jobs.monitor")]
    public async Task<IActionResult> GetSchedulerDashboard(CancellationToken ct)
        => (await _mediator.Send(new GetBackgroundJobSchedulerDashboardQuery(), ct)).ToActionResult();

    [HttpGet("monitoring/failed")]
    [RequirePermission("jobs.monitor")]
    public async Task<IActionResult> GetFailed(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? keywords = null,
        CancellationToken ct = default)
    {
        var pagination = new PaginationRequest(pageNumber, pageSize);
        var filter = new BackgroundJobExecutionSearchFilter(
            State: BackgroundJobExecutionState.Failed,
            Keywords: keywords);

        return (await _mediator.Send(new SearchBackgroundJobExecutionsQuery(pagination, filter), ct)).ToActionResult();
    }

    [HttpGet("monitoring/retry-queue")]
    [RequirePermission("jobs.monitor")]
    public async Task<IActionResult> GetRetryQueue(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var pagination = new PaginationRequest(pageNumber, pageSize);
        var filter = new BackgroundJobExecutionSearchFilter(State: BackgroundJobExecutionState.Retrying);

        return (await _mediator.Send(new SearchBackgroundJobExecutionsQuery(pagination, filter), ct)).ToActionResult();
    }

    [HttpGet("monitoring/running")]
    [RequirePermission("jobs.monitor")]
    public async Task<IActionResult> GetRunning(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var pagination = new PaginationRequest(pageNumber, pageSize);
        var filter = new BackgroundJobExecutionSearchFilter(State: BackgroundJobExecutionState.Running);

        return (await _mediator.Send(new SearchBackgroundJobExecutionsQuery(pagination, filter), ct)).ToActionResult();
    }

    [HttpPost("{executionId:guid}/retry")]
    [RequirePermission("jobs.manage")]
    public async Task<IActionResult> Retry(Guid executionId, CancellationToken ct)
        => (await _mediator.Send(new RetryBackgroundJobExecutionCommand(executionId), ct)).ToActionResult();

    [HttpPost("{executionId:guid}/cancel")]
    [RequirePermission("jobs.manage")]
    public async Task<IActionResult> Cancel(Guid executionId, [FromBody] CancelBackgroundJobRequest? body, CancellationToken ct)
        => (await _mediator.Send(new CancelBackgroundJobExecutionCommand(executionId, body?.Reason), ct)).ToActionResult();

    [HttpDelete("dead-letter/{deadLetterItemId:guid}")]
    [RequirePermission("jobs.manage")]
    public async Task<IActionResult> DeleteDeadLetter(Guid deadLetterItemId, CancellationToken ct)
        => (await _mediator.Send(new DeleteBackgroundJobDeadLetterItemCommand(deadLetterItemId), ct)).ToActionResult();
}

public sealed record CancelBackgroundJobRequest(string? Reason);
