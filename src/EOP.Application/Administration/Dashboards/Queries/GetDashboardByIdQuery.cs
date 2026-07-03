using EOP.Application.Administration.Dashboards.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Dashboards.Queries;

public sealed record GetDashboardByIdQuery(Guid DashboardId) : IRequest<Result<DashboardDetailDto>>;

public sealed class GetDashboardByIdQueryValidator : AbstractValidator<GetDashboardByIdQuery>
{
    public GetDashboardByIdQueryValidator()
    {
        RuleFor(q => q.DashboardId).NotEmpty();
    }
}

public sealed class GetDashboardByIdQueryHandler : IRequestHandler<GetDashboardByIdQuery, Result<DashboardDetailDto>>
{
    private readonly IDashboardAdministrationService _service;
    public GetDashboardByIdQueryHandler(IDashboardAdministrationService service) => _service = service;
    public Task<Result<DashboardDetailDto>> Handle(GetDashboardByIdQuery request, CancellationToken ct) =>
        _service.GetDashboardByIdAsync(request.DashboardId, ct);
}
