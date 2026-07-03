using EOP.Application.Administration.Organization.Models;
using EOP.SharedKernel.Results;
using MediatR;

namespace EOP.Application.Administration.Organization.Queries;

public sealed record GetOrganizationTreeQuery() : IRequest<Result<OrganizationTreeDto>>;

public sealed class GetOrganizationTreeQueryHandler : IRequestHandler<GetOrganizationTreeQuery, Result<OrganizationTreeDto>>
{
    private readonly IOrganizationAdministrationService _service;
    public GetOrganizationTreeQueryHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result<OrganizationTreeDto>> Handle(GetOrganizationTreeQuery request, CancellationToken ct) =>
        _service.GetOrganizationTreeAsync(ct);
}
