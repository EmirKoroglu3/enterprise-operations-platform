using EOP.Application.Administration.Common;
using EOP.Application.BackgroundJobs.Models;
using EOP.Application.Common.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.BackgroundJobs;

// Definitions

public sealed record SearchBackgroundJobDefinitionsQuery(
    PaginationRequest Pagination,
    BackgroundJobDefinitionSearchFilter Filter)
    : IRequest<Result<PaginatedList<BackgroundJobDefinitionListItemDto>>>;

public sealed class SearchBackgroundJobDefinitionsQueryValidator : AbstractValidator<SearchBackgroundJobDefinitionsQuery>
{
    public SearchBackgroundJobDefinitionsQueryValidator()
    {
        RuleFor(x => x.Pagination.PageNumber).GreaterThan(0);
        RuleFor(x => x.Pagination.PageSize).InclusiveBetween(1, 200);
        RuleFor(x => x.Filter.HandlerKey).MaximumLength(128).When(x => x.Filter.HandlerKey is not null);
        RuleFor(x => x.Filter.Keywords).MaximumLength(200).When(x => x.Filter.Keywords is not null);
    }
}

public sealed class SearchBackgroundJobDefinitionsQueryHandler
    : IRequestHandler<SearchBackgroundJobDefinitionsQuery, Result<PaginatedList<BackgroundJobDefinitionListItemDto>>>
{
    private readonly IBackgroundJobService _service;
    public SearchBackgroundJobDefinitionsQueryHandler(IBackgroundJobService service) => _service = service;
    public Task<Result<PaginatedList<BackgroundJobDefinitionListItemDto>>> Handle(SearchBackgroundJobDefinitionsQuery request, CancellationToken ct) =>
        _service.SearchDefinitionsAsync(request.Pagination, request.Filter, ct);
}

public sealed record GetBackgroundJobDefinitionByIdQuery(Guid JobDefinitionId) : IRequest<Result<BackgroundJobDefinitionDetailDto>>;

public sealed class GetBackgroundJobDefinitionByIdQueryValidator : AbstractValidator<GetBackgroundJobDefinitionByIdQuery>
{
    public GetBackgroundJobDefinitionByIdQueryValidator() => RuleFor(x => x.JobDefinitionId).NotEmpty();
}

public sealed class GetBackgroundJobDefinitionByIdQueryHandler : IRequestHandler<GetBackgroundJobDefinitionByIdQuery, Result<BackgroundJobDefinitionDetailDto>>
{
    private readonly IBackgroundJobService _service;
    public GetBackgroundJobDefinitionByIdQueryHandler(IBackgroundJobService service) => _service = service;
    public Task<Result<BackgroundJobDefinitionDetailDto>> Handle(GetBackgroundJobDefinitionByIdQuery request, CancellationToken ct) =>
        _service.GetDefinitionByIdAsync(request.JobDefinitionId, ct);
}

// Executions & history

public sealed record SearchBackgroundJobExecutionsQuery(
    PaginationRequest Pagination,
    BackgroundJobExecutionSearchFilter Filter)
    : IRequest<Result<PaginatedList<BackgroundJobExecutionListItemDto>>>;

public sealed class SearchBackgroundJobExecutionsQueryValidator : AbstractValidator<SearchBackgroundJobExecutionsQuery>
{
    public SearchBackgroundJobExecutionsQueryValidator()
    {
        RuleFor(x => x.Pagination.PageNumber).GreaterThan(0);
        RuleFor(x => x.Pagination.PageSize).InclusiveBetween(1, 200);
        RuleFor(x => x.Filter.HandlerKey).MaximumLength(128).When(x => x.Filter.HandlerKey is not null);
        RuleFor(x => x.Filter.CorrelationId).MaximumLength(128).When(x => x.Filter.CorrelationId is not null);
        RuleFor(x => x.Filter.Keywords).MaximumLength(200).When(x => x.Filter.Keywords is not null);
    }
}

public sealed class SearchBackgroundJobExecutionsQueryHandler
    : IRequestHandler<SearchBackgroundJobExecutionsQuery, Result<PaginatedList<BackgroundJobExecutionListItemDto>>>
{
    private readonly IBackgroundJobService _service;
    public SearchBackgroundJobExecutionsQueryHandler(IBackgroundJobService service) => _service = service;
    public Task<Result<PaginatedList<BackgroundJobExecutionListItemDto>>> Handle(SearchBackgroundJobExecutionsQuery request, CancellationToken ct) =>
        _service.SearchExecutionsAsync(request.Pagination, request.Filter, ct);
}

public sealed record GetBackgroundJobExecutionByIdQuery(Guid ExecutionId) : IRequest<Result<BackgroundJobExecutionDetailDto>>;

public sealed class GetBackgroundJobExecutionByIdQueryValidator : AbstractValidator<GetBackgroundJobExecutionByIdQuery>
{
    public GetBackgroundJobExecutionByIdQueryValidator() => RuleFor(x => x.ExecutionId).NotEmpty();
}

public sealed class GetBackgroundJobExecutionByIdQueryHandler : IRequestHandler<GetBackgroundJobExecutionByIdQuery, Result<BackgroundJobExecutionDetailDto>>
{
    private readonly IBackgroundJobService _service;
    public GetBackgroundJobExecutionByIdQueryHandler(IBackgroundJobService service) => _service = service;
    public Task<Result<BackgroundJobExecutionDetailDto>> Handle(GetBackgroundJobExecutionByIdQuery request, CancellationToken ct) =>
        _service.GetExecutionByIdAsync(request.ExecutionId, ct);
}

public sealed record GetBackgroundJobExecutionAttemptsQuery(Guid ExecutionId)
    : IRequest<Result<IReadOnlyList<BackgroundJobExecutionAttemptDto>>>;

public sealed class GetBackgroundJobExecutionAttemptsQueryValidator : AbstractValidator<GetBackgroundJobExecutionAttemptsQuery>
{
    public GetBackgroundJobExecutionAttemptsQueryValidator() => RuleFor(x => x.ExecutionId).NotEmpty();
}

public sealed class GetBackgroundJobExecutionAttemptsQueryHandler
    : IRequestHandler<GetBackgroundJobExecutionAttemptsQuery, Result<IReadOnlyList<BackgroundJobExecutionAttemptDto>>>
{
    private readonly IBackgroundJobService _service;
    public GetBackgroundJobExecutionAttemptsQueryHandler(IBackgroundJobService service) => _service = service;
    public Task<Result<IReadOnlyList<BackgroundJobExecutionAttemptDto>>> Handle(
        GetBackgroundJobExecutionAttemptsQuery request,
        CancellationToken ct) =>
        _service.GetExecutionAttemptsAsync(request.ExecutionId, ct);
}

public sealed record GetBackgroundJobExecutionHistoryQuery(
    Guid? JobDefinitionId = null,
    string? CorrelationId = null,
    int? MaxItems = null)
    : IRequest<Result<IReadOnlyList<BackgroundJobExecutionListItemDto>>>;

public sealed class GetBackgroundJobExecutionHistoryQueryValidator : AbstractValidator<GetBackgroundJobExecutionHistoryQuery>
{
    public GetBackgroundJobExecutionHistoryQueryValidator()
    {
        RuleFor(x => x.CorrelationId).MaximumLength(128).When(x => x.CorrelationId is not null);
        RuleFor(x => x.MaxItems).InclusiveBetween(1, 500).When(x => x.MaxItems.HasValue);
    }
}

public sealed class GetBackgroundJobExecutionHistoryQueryHandler
    : IRequestHandler<GetBackgroundJobExecutionHistoryQuery, Result<IReadOnlyList<BackgroundJobExecutionListItemDto>>>
{
    private readonly IBackgroundJobService _service;
    public GetBackgroundJobExecutionHistoryQueryHandler(IBackgroundJobService service) => _service = service;
    public Task<Result<IReadOnlyList<BackgroundJobExecutionListItemDto>>> Handle(GetBackgroundJobExecutionHistoryQuery request, CancellationToken ct) =>
        _service.GetExecutionHistoryAsync(request.JobDefinitionId, request.CorrelationId, request.MaxItems, ct);
}

// Dead letter queue

public sealed record SearchBackgroundJobDeadLetterQueueQuery(
    PaginationRequest Pagination,
    BackgroundJobDeadLetterSearchFilter Filter)
    : IRequest<Result<PaginatedList<BackgroundJobDeadLetterItemDto>>>;

public sealed class SearchBackgroundJobDeadLetterQueueQueryValidator : AbstractValidator<SearchBackgroundJobDeadLetterQueueQuery>
{
    public SearchBackgroundJobDeadLetterQueueQueryValidator()
    {
        RuleFor(x => x.Pagination.PageNumber).GreaterThan(0);
        RuleFor(x => x.Pagination.PageSize).InclusiveBetween(1, 200);
        RuleFor(x => x.Filter.HandlerKey).MaximumLength(128).When(x => x.Filter.HandlerKey is not null);
        RuleFor(x => x.Filter.CorrelationId).MaximumLength(128).When(x => x.Filter.CorrelationId is not null);
        RuleFor(x => x.Filter.Keywords).MaximumLength(200).When(x => x.Filter.Keywords is not null);
    }
}

public sealed class SearchBackgroundJobDeadLetterQueueQueryHandler
    : IRequestHandler<SearchBackgroundJobDeadLetterQueueQuery, Result<PaginatedList<BackgroundJobDeadLetterItemDto>>>
{
    private readonly IBackgroundJobService _service;
    public SearchBackgroundJobDeadLetterQueueQueryHandler(IBackgroundJobService service) => _service = service;
    public Task<Result<PaginatedList<BackgroundJobDeadLetterItemDto>>> Handle(SearchBackgroundJobDeadLetterQueueQuery request, CancellationToken ct) =>
        _service.SearchDeadLetterQueueAsync(request.Pagination, request.Filter, ct);
}

// Dashboard & monitoring

public sealed record GetBackgroundJobDashboardQuery() : IRequest<Result<BackgroundJobDashboardDto>>;

public sealed class GetBackgroundJobDashboardQueryValidator : AbstractValidator<GetBackgroundJobDashboardQuery>
{
    public GetBackgroundJobDashboardQueryValidator() { }
}

public sealed class GetBackgroundJobDashboardQueryHandler : IRequestHandler<GetBackgroundJobDashboardQuery, Result<BackgroundJobDashboardDto>>
{
    private readonly IBackgroundJobService _service;
    public GetBackgroundJobDashboardQueryHandler(IBackgroundJobService service) => _service = service;
    public Task<Result<BackgroundJobDashboardDto>> Handle(GetBackgroundJobDashboardQuery request, CancellationToken ct) =>
        _service.GetDashboardAsync(ct);
}

public sealed record GetBackgroundJobSchedulerDashboardQuery() : IRequest<Result<BackgroundJobSchedulerDashboardDto>>;

public sealed class GetBackgroundJobSchedulerDashboardQueryValidator : AbstractValidator<GetBackgroundJobSchedulerDashboardQuery>
{
    public GetBackgroundJobSchedulerDashboardQueryValidator() { }
}

public sealed class GetBackgroundJobSchedulerDashboardQueryHandler
    : IRequestHandler<GetBackgroundJobSchedulerDashboardQuery, Result<BackgroundJobSchedulerDashboardDto>>
{
    private readonly IBackgroundJobService _service;
    public GetBackgroundJobSchedulerDashboardQueryHandler(IBackgroundJobService service) => _service = service;
    public Task<Result<BackgroundJobSchedulerDashboardDto>> Handle(GetBackgroundJobSchedulerDashboardQuery request, CancellationToken ct) =>
        _service.GetSchedulerDashboardAsync(ct);
}

public sealed record GetBackgroundJobMonitoringQuery(BackgroundJobMonitoringFilter? Filter = null)
    : IRequest<Result<BackgroundJobMonitoringDto>>;

public sealed class GetBackgroundJobMonitoringQueryValidator : AbstractValidator<GetBackgroundJobMonitoringQuery>
{
    public GetBackgroundJobMonitoringQueryValidator()
    {
        RuleFor(x => x.Filter!.HandlerKey).MaximumLength(128).When(x => x.Filter?.HandlerKey is not null);
        RuleFor(x => x.Filter!.MaxItems).InclusiveBetween(1, 500).When(x => x.Filter?.MaxItems is not null);
    }
}

public sealed class GetBackgroundJobMonitoringQueryHandler : IRequestHandler<GetBackgroundJobMonitoringQuery, Result<BackgroundJobMonitoringDto>>
{
    private readonly IBackgroundJobService _service;
    public GetBackgroundJobMonitoringQueryHandler(IBackgroundJobService service) => _service = service;
    public Task<Result<BackgroundJobMonitoringDto>> Handle(GetBackgroundJobMonitoringQuery request, CancellationToken ct) =>
        _service.GetMonitoringAsync(request.Filter, ct);
}

public sealed record GetRunningBackgroundJobsQuery(BackgroundJobMonitoringFilter? Filter = null)
    : IRequest<Result<IReadOnlyList<BackgroundJobRunningItemDto>>>;

public sealed class GetRunningBackgroundJobsQueryValidator : AbstractValidator<GetRunningBackgroundJobsQuery>
{
    public GetRunningBackgroundJobsQueryValidator()
    {
        RuleFor(x => x.Filter!.HandlerKey).MaximumLength(128).When(x => x.Filter?.HandlerKey is not null);
        RuleFor(x => x.Filter!.MaxItems).InclusiveBetween(1, 500).When(x => x.Filter?.MaxItems is not null);
    }
}

public sealed class GetRunningBackgroundJobsQueryHandler : IRequestHandler<GetRunningBackgroundJobsQuery, Result<IReadOnlyList<BackgroundJobRunningItemDto>>>
{
    private readonly IBackgroundJobService _service;
    public GetRunningBackgroundJobsQueryHandler(IBackgroundJobService service) => _service = service;
    public Task<Result<IReadOnlyList<BackgroundJobRunningItemDto>>> Handle(GetRunningBackgroundJobsQuery request, CancellationToken ct) =>
        _service.GetRunningJobsAsync(request.Filter, ct);
}

public sealed record GetFailedBackgroundJobsQuery(BackgroundJobMonitoringFilter? Filter = null)
    : IRequest<Result<IReadOnlyList<BackgroundJobFailedMonitoringItemDto>>>;

public sealed class GetFailedBackgroundJobsQueryValidator : AbstractValidator<GetFailedBackgroundJobsQuery>
{
    public GetFailedBackgroundJobsQueryValidator()
    {
        RuleFor(x => x.Filter!.HandlerKey).MaximumLength(128).When(x => x.Filter?.HandlerKey is not null);
        RuleFor(x => x.Filter!.MaxItems).InclusiveBetween(1, 500).When(x => x.Filter?.MaxItems is not null);
    }
}

public sealed class GetFailedBackgroundJobsQueryHandler : IRequestHandler<GetFailedBackgroundJobsQuery, Result<IReadOnlyList<BackgroundJobFailedMonitoringItemDto>>>
{
    private readonly IBackgroundJobService _service;
    public GetFailedBackgroundJobsQueryHandler(IBackgroundJobService service) => _service = service;
    public Task<Result<IReadOnlyList<BackgroundJobFailedMonitoringItemDto>>> Handle(GetFailedBackgroundJobsQuery request, CancellationToken ct) =>
        _service.GetFailedJobsAsync(request.Filter, ct);
}

public sealed record GetBackgroundJobRetryQueueQuery(BackgroundJobMonitoringFilter? Filter = null)
    : IRequest<Result<IReadOnlyList<BackgroundJobRetryQueueItemDto>>>;

public sealed class GetBackgroundJobRetryQueueQueryValidator : AbstractValidator<GetBackgroundJobRetryQueueQuery>
{
    public GetBackgroundJobRetryQueueQueryValidator()
    {
        RuleFor(x => x.Filter!.HandlerKey).MaximumLength(128).When(x => x.Filter?.HandlerKey is not null);
        RuleFor(x => x.Filter!.MaxItems).InclusiveBetween(1, 500).When(x => x.Filter?.MaxItems is not null);
    }
}

public sealed class GetBackgroundJobRetryQueueQueryHandler : IRequestHandler<GetBackgroundJobRetryQueueQuery, Result<IReadOnlyList<BackgroundJobRetryQueueItemDto>>>
{
    private readonly IBackgroundJobService _service;
    public GetBackgroundJobRetryQueueQueryHandler(IBackgroundJobService service) => _service = service;
    public Task<Result<IReadOnlyList<BackgroundJobRetryQueueItemDto>>> Handle(GetBackgroundJobRetryQueueQuery request, CancellationToken ct) =>
        _service.GetRetryQueueAsync(request.Filter, ct);
}
