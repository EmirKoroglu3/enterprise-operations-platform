using EOP.Application.Administration.Common;
using EOP.Application.Administration.Organization.Models;
using EOP.Application.Common.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Queries;

public sealed record GetCompaniesQuery(int PageNumber, int PageSize, string? Search)
    : IRequest<Result<PaginatedList<CompanyListItemDto>>>;

public sealed class GetCompaniesQueryValidator : AbstractValidator<GetCompaniesQuery>
{
    public GetCompaniesQueryValidator()
    {
        RuleFor(q => q.PageNumber).GreaterThan(0);
        RuleFor(q => q.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetCompaniesQueryHandler : IRequestHandler<GetCompaniesQuery, Result<PaginatedList<CompanyListItemDto>>>
{
    private readonly IOrganizationAdministrationService _service;
    public GetCompaniesQueryHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result<PaginatedList<CompanyListItemDto>>> Handle(GetCompaniesQuery request, CancellationToken ct) =>
        _service.GetCompaniesAsync(new PaginationRequest(request.PageNumber, request.PageSize), request.Search, ct);
}
