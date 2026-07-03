using EOP.Application.Administration.Overview.Models;
using EOP.SharedKernel.Results;
using MediatR;

namespace EOP.Application.Administration.Overview.Queries;

public sealed record GetAdminOverviewQuery : IRequest<Result<AdminOverviewDto>>;

public sealed class GetAdminOverviewQueryHandler : IRequestHandler<GetAdminOverviewQuery, Result<AdminOverviewDto>>
{
    private readonly IAdminOverviewService _service;

    public GetAdminOverviewQueryHandler(IAdminOverviewService service) => _service = service;

    public Task<Result<AdminOverviewDto>> Handle(GetAdminOverviewQuery request, CancellationToken cancellationToken) =>
        _service.GetOverviewAsync(cancellationToken);
}
