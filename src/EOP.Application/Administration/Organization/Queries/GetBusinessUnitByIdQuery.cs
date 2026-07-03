using EOP.Application.Administration.Organization.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Queries;

public sealed record GetBusinessUnitByIdQuery(Guid Id) : IRequest<Result<BusinessUnitDetailDto>>;

public sealed class GetBusinessUnitByIdQueryValidator : AbstractValidator<GetBusinessUnitByIdQuery>
{
    public GetBusinessUnitByIdQueryValidator() => RuleFor(q => q.Id).NotEmpty();
}

public sealed class GetBusinessUnitByIdQueryHandler : IRequestHandler<GetBusinessUnitByIdQuery, Result<BusinessUnitDetailDto>>
{
    private readonly IOrganizationAdministrationService _service;
    public GetBusinessUnitByIdQueryHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result<BusinessUnitDetailDto>> Handle(GetBusinessUnitByIdQuery request, CancellationToken ct) =>
        _service.GetBusinessUnitByIdAsync(request.Id, ct);
}
