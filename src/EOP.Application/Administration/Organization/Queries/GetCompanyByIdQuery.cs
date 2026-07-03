using EOP.Application.Administration.Organization.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Queries;

public sealed record GetCompanyByIdQuery(Guid Id) : IRequest<Result<CompanyDetailDto>>;

public sealed class GetCompanyByIdQueryValidator : AbstractValidator<GetCompanyByIdQuery>
{
    public GetCompanyByIdQueryValidator() => RuleFor(q => q.Id).NotEmpty();
}

public sealed class GetCompanyByIdQueryHandler : IRequestHandler<GetCompanyByIdQuery, Result<CompanyDetailDto>>
{
    private readonly IOrganizationAdministrationService _service;
    public GetCompanyByIdQueryHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result<CompanyDetailDto>> Handle(GetCompanyByIdQuery request, CancellationToken ct) =>
        _service.GetCompanyByIdAsync(request.Id, ct);
}
