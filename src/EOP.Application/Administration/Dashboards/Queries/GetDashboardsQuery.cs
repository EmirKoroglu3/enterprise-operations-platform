using EOP.Application.Administration.Dashboards.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Dashboards.Queries;

public sealed record GetDashboardsQuery(Guid? UserId) : IRequest<Result<IReadOnlyList<DashboardListItemDto>>>;

public sealed class GetDashboardsQueryValidator : AbstractValidator<GetDashboardsQuery>
{
    public GetDashboardsQueryValidator()
    {
        
    }
}

public sealed class GetDashboardsQueryHandler : IRequestHandler<GetDashboardsQuery, Result<IReadOnlyList<DashboardListItemDto>>>
{
    private readonly IDashboardAdministrationService _service;
    public GetDashboardsQueryHandler(IDashboardAdministrationService service) => _service = service;
    public Task<Result<IReadOnlyList<DashboardListItemDto>>> Handle(GetDashboardsQuery request, CancellationToken ct) =>
        _service.GetDashboardsAsync(request.UserId, ct);
}
