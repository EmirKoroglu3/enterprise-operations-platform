using EOP.Application.Administration.Common;
using EOP.Application.Analytics.Models;
using EOP.Application.Common.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Analytics;

public sealed record GetExecutiveDashboardQuery(AnalyticsGlobalFilter? Filter = null)
    : IRequest<Result<ExecutiveDashboardDto>>;

public sealed class GetExecutiveDashboardQueryHandler : IRequestHandler<GetExecutiveDashboardQuery, Result<ExecutiveDashboardDto>>
{
    private readonly IAnalyticsService _service;
    public GetExecutiveDashboardQueryHandler(IAnalyticsService service) => _service = service;
    public Task<Result<ExecutiveDashboardDto>> Handle(GetExecutiveDashboardQuery request, CancellationToken ct) =>
        _service.GetExecutiveDashboardAsync(request.Filter, ct);
}

public sealed record GetPersonalDashboardQuery(AnalyticsGlobalFilter? Filter = null)
    : IRequest<Result<PersonalDashboardDto>>;

public sealed class GetPersonalDashboardQueryHandler : IRequestHandler<GetPersonalDashboardQuery, Result<PersonalDashboardDto>>
{
    private readonly IAnalyticsService _service;
    public GetPersonalDashboardQueryHandler(IAnalyticsService service) => _service = service;
    public Task<Result<PersonalDashboardDto>> Handle(GetPersonalDashboardQuery request, CancellationToken ct) =>
        _service.GetPersonalDashboardAsync(request.Filter, ct);
}

public sealed record GetDepartmentDashboardQuery(Guid? DepartmentId = null, AnalyticsGlobalFilter? Filter = null)
    : IRequest<Result<DepartmentDashboardDto>>;

public sealed class GetDepartmentDashboardQueryHandler : IRequestHandler<GetDepartmentDashboardQuery, Result<DepartmentDashboardDto>>
{
    private readonly IAnalyticsService _service;
    public GetDepartmentDashboardQueryHandler(IAnalyticsService service) => _service = service;
    public Task<Result<DepartmentDashboardDto>> Handle(GetDepartmentDashboardQuery request, CancellationToken ct) =>
        _service.GetDepartmentDashboardAsync(request.DepartmentId, request.Filter, ct);
}

public sealed record GetAnalyticsWidgetCatalogQuery() : IRequest<Result<IReadOnlyList<AnalyticsWidgetCatalogItemDto>>>;

public sealed class GetAnalyticsWidgetCatalogQueryHandler
    : IRequestHandler<GetAnalyticsWidgetCatalogQuery, Result<IReadOnlyList<AnalyticsWidgetCatalogItemDto>>>
{
    private readonly IAnalyticsService _service;
    public GetAnalyticsWidgetCatalogQueryHandler(IAnalyticsService service) => _service = service;
    public Task<Result<IReadOnlyList<AnalyticsWidgetCatalogItemDto>>> Handle(GetAnalyticsWidgetCatalogQuery request, CancellationToken ct) =>
        _service.GetWidgetCatalogAsync(ct);
}

public sealed record GetAnalyticsWidgetLayoutQuery(Guid? DashboardId = null)
    : IRequest<Result<IReadOnlyList<AnalyticsWidgetLayoutDto>>>;

public sealed class GetAnalyticsWidgetLayoutQueryHandler
    : IRequestHandler<GetAnalyticsWidgetLayoutQuery, Result<IReadOnlyList<AnalyticsWidgetLayoutDto>>>
{
    private readonly IAnalyticsService _service;
    public GetAnalyticsWidgetLayoutQueryHandler(IAnalyticsService service) => _service = service;
    public Task<Result<IReadOnlyList<AnalyticsWidgetLayoutDto>>> Handle(GetAnalyticsWidgetLayoutQuery request, CancellationToken ct) =>
        _service.GetUserWidgetLayoutAsync(request.DashboardId, ct);
}

public sealed record GetAnalyticsKpisQuery(AnalyticsGlobalFilter? Filter = null)
    : IRequest<Result<IReadOnlyList<AnalyticsKpiDto>>>;

public sealed class GetAnalyticsKpisQueryHandler : IRequestHandler<GetAnalyticsKpisQuery, Result<IReadOnlyList<AnalyticsKpiDto>>>
{
    private readonly IAnalyticsService _service;
    public GetAnalyticsKpisQueryHandler(IAnalyticsService service) => _service = service;
    public Task<Result<IReadOnlyList<AnalyticsKpiDto>>> Handle(GetAnalyticsKpisQuery request, CancellationToken ct) =>
        _service.GetKpisAsync(request.Filter, ct);
}

public sealed record SearchScheduledAnalyticsReportsQuery(PaginationRequest Pagination)
    : IRequest<Result<PaginatedList<ScheduledReportDto>>>;

public sealed class SearchScheduledAnalyticsReportsQueryValidator : AbstractValidator<SearchScheduledAnalyticsReportsQuery>
{
    public SearchScheduledAnalyticsReportsQueryValidator() => RuleFor(x => x.Pagination.PageNumber).GreaterThan(0);
}

public sealed class SearchScheduledAnalyticsReportsQueryHandler
    : IRequestHandler<SearchScheduledAnalyticsReportsQuery, Result<PaginatedList<ScheduledReportDto>>>
{
    private readonly IAnalyticsService _service;
    public SearchScheduledAnalyticsReportsQueryHandler(IAnalyticsService service) => _service = service;
    public Task<Result<PaginatedList<ScheduledReportDto>>> Handle(SearchScheduledAnalyticsReportsQuery request, CancellationToken ct) =>
        _service.SearchScheduledReportsAsync(request.Pagination, ct);
}

public sealed record SearchAnalyticsQuery(string Keywords) : IRequest<Result<AnalyticsSearchResultDto>>;

public sealed class SearchAnalyticsQueryValidator : AbstractValidator<SearchAnalyticsQuery>
{
    public SearchAnalyticsQueryValidator() => RuleFor(x => x.Keywords).NotEmpty().MinimumLength(2);
}

public sealed class SearchAnalyticsQueryHandler : IRequestHandler<SearchAnalyticsQuery, Result<AnalyticsSearchResultDto>>
{
    private readonly IAnalyticsService _service;
    public SearchAnalyticsQueryHandler(IAnalyticsService service) => _service = service;
    public Task<Result<AnalyticsSearchResultDto>> Handle(SearchAnalyticsQuery request, CancellationToken ct) =>
        _service.SearchAsync(request.Keywords, ct);
}
