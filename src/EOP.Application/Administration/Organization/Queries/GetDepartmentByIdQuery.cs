using EOP.Application.Administration.Organization.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Queries;

public sealed record GetDepartmentByIdQuery(Guid Id) : IRequest<Result<DepartmentDetailDto>>;

public sealed class GetDepartmentByIdQueryValidator : AbstractValidator<GetDepartmentByIdQuery>
{
    public GetDepartmentByIdQueryValidator() => RuleFor(q => q.Id).NotEmpty();
}

public sealed class GetDepartmentByIdQueryHandler : IRequestHandler<GetDepartmentByIdQuery, Result<DepartmentDetailDto>>
{
    private readonly IOrganizationAdministrationService _service;
    public GetDepartmentByIdQueryHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result<DepartmentDetailDto>> Handle(GetDepartmentByIdQuery request, CancellationToken ct) =>
        _service.GetDepartmentByIdAsync(request.Id, ct);
}
