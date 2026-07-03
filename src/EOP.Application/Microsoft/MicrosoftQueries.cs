using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Application.Microsoft.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Microsoft;

public sealed record GetMicrosoftTenantConfigQuery : IRequest<Result<MicrosoftTenantConfigDto>>;

public sealed class GetMicrosoftTenantConfigQueryHandler : IRequestHandler<GetMicrosoftTenantConfigQuery, Result<MicrosoftTenantConfigDto>>
{
    private readonly IMicrosoft365Service _service;
    public GetMicrosoftTenantConfigQueryHandler(IMicrosoft365Service service) => _service = service;
    public Task<Result<MicrosoftTenantConfigDto>> Handle(GetMicrosoftTenantConfigQuery request, CancellationToken ct) =>
        _service.GetTenantConfigAsync(ct);
}

public sealed record GetMicrosoftAuthorizationUrlQuery : IRequest<Result<MicrosoftAuthorizationUrlDto>>;

public sealed class GetMicrosoftAuthorizationUrlQueryHandler : IRequestHandler<GetMicrosoftAuthorizationUrlQuery, Result<MicrosoftAuthorizationUrlDto>>
{
    private readonly IMicrosoft365Service _service;
    public GetMicrosoftAuthorizationUrlQueryHandler(IMicrosoft365Service service) => _service = service;
    public Task<Result<MicrosoftAuthorizationUrlDto>> Handle(GetMicrosoftAuthorizationUrlQuery request, CancellationToken ct) =>
        _service.GetAuthorizationUrlAsync(ct);
}

public sealed record GetMyMicrosoftConnectionsQuery : IRequest<Result<IReadOnlyList<MicrosoftUserConnectionDto>>>;

public sealed class GetMyMicrosoftConnectionsQueryHandler : IRequestHandler<GetMyMicrosoftConnectionsQuery, Result<IReadOnlyList<MicrosoftUserConnectionDto>>>
{
    private readonly IMicrosoft365Service _service;
    public GetMyMicrosoftConnectionsQueryHandler(IMicrosoft365Service service) => _service = service;
    public Task<Result<IReadOnlyList<MicrosoftUserConnectionDto>>> Handle(GetMyMicrosoftConnectionsQuery request, CancellationToken ct) =>
        _service.GetMyConnectionsAsync(ct);
}

public sealed record SearchMicrosoftSyncJobsQuery(
    PaginationRequest Pagination,
    MicrosoftSyncSearchFilter Filter) : IRequest<Result<PaginatedList<MicrosoftSyncJobDto>>>;

public sealed class SearchMicrosoftSyncJobsQueryValidator : AbstractValidator<SearchMicrosoftSyncJobsQuery>
{
    public SearchMicrosoftSyncJobsQueryValidator() => RuleFor(x => x.Pagination.PageNumber).GreaterThan(0);
}

public sealed class SearchMicrosoftSyncJobsQueryHandler : IRequestHandler<SearchMicrosoftSyncJobsQuery, Result<PaginatedList<MicrosoftSyncJobDto>>>
{
    private readonly IMicrosoft365Service _service;
    public SearchMicrosoftSyncJobsQueryHandler(IMicrosoft365Service service) => _service = service;
    public Task<Result<PaginatedList<MicrosoftSyncJobDto>>> Handle(SearchMicrosoftSyncJobsQuery request, CancellationToken ct) =>
        _service.SearchSyncJobsAsync(request.Pagination, request.Filter, ct);
}

public sealed record SearchMicrosoftApiLogsQuery(
    PaginationRequest Pagination,
    MicrosoftApiLogSearchFilter Filter) : IRequest<Result<PaginatedList<MicrosoftApiCallLogDto>>>;

public sealed class SearchMicrosoftApiLogsQueryValidator : AbstractValidator<SearchMicrosoftApiLogsQuery>
{
    public SearchMicrosoftApiLogsQueryValidator() => RuleFor(x => x.Pagination.PageNumber).GreaterThan(0);
}

public sealed class SearchMicrosoftApiLogsQueryHandler : IRequestHandler<SearchMicrosoftApiLogsQuery, Result<PaginatedList<MicrosoftApiCallLogDto>>>
{
    private readonly IMicrosoft365Service _service;
    public SearchMicrosoftApiLogsQueryHandler(IMicrosoft365Service service) => _service = service;
    public Task<Result<PaginatedList<MicrosoftApiCallLogDto>>> Handle(SearchMicrosoftApiLogsQuery request, CancellationToken ct) =>
        _service.SearchApiLogsAsync(request.Pagination, request.Filter, ct);
}

public sealed record GetMicrosoftProviderHealthQuery : IRequest<Result<IReadOnlyList<MicrosoftProviderHealthDto>>>;

public sealed class GetMicrosoftProviderHealthQueryHandler : IRequestHandler<GetMicrosoftProviderHealthQuery, Result<IReadOnlyList<MicrosoftProviderHealthDto>>>
{
    private readonly IMicrosoft365Service _service;
    public GetMicrosoftProviderHealthQueryHandler(IMicrosoft365Service service) => _service = service;
    public Task<Result<IReadOnlyList<MicrosoftProviderHealthDto>>> Handle(GetMicrosoftProviderHealthQuery request, CancellationToken ct) =>
        _service.GetProviderHealthAsync(ct);
}

public sealed record GetMicrosoftDashboardQuery : IRequest<Result<MicrosoftDashboardDto>>;

public sealed class GetMicrosoftDashboardQueryHandler : IRequestHandler<GetMicrosoftDashboardQuery, Result<MicrosoftDashboardDto>>
{
    private readonly IMicrosoft365Service _service;
    public GetMicrosoftDashboardQueryHandler(IMicrosoft365Service service) => _service = service;
    public Task<Result<MicrosoftDashboardDto>> Handle(GetMicrosoftDashboardQuery request, CancellationToken ct) =>
        _service.GetDashboardAsync(ct);
}

public sealed record SearchMicrosoftMailQueueQuery(PaginationRequest Pagination) : IRequest<Result<PaginatedList<MicrosoftMailQueueItemDto>>>;

public sealed class SearchMicrosoftMailQueueQueryValidator : AbstractValidator<SearchMicrosoftMailQueueQuery>
{
    public SearchMicrosoftMailQueueQueryValidator() => RuleFor(x => x.Pagination.PageNumber).GreaterThan(0);
}

public sealed class SearchMicrosoftMailQueueQueryHandler : IRequestHandler<SearchMicrosoftMailQueueQuery, Result<PaginatedList<MicrosoftMailQueueItemDto>>>
{
    private readonly IMicrosoft365Service _service;
    public SearchMicrosoftMailQueueQueryHandler(IMicrosoft365Service service) => _service = service;
    public Task<Result<PaginatedList<MicrosoftMailQueueItemDto>>> Handle(SearchMicrosoftMailQueueQuery request, CancellationToken ct) =>
        _service.SearchMailQueueAsync(request.Pagination, ct);
}
