using EOP.Application.Administration.Common;
using EOP.Application.Administration.Organization.Models;
using EOP.Application.Common.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Queries;

public sealed record GetBusinessUnitsQuery(int PageNumber, int PageSize, string? Search)
    : IRequest<Result<PaginatedList<BusinessUnitListItemDto>>>;

public sealed class GetBusinessUnitsQueryValidator : AbstractValidator<GetBusinessUnitsQuery>
{
    public GetBusinessUnitsQueryValidator()
    {
        RuleFor(q => q.PageNumber).GreaterThan(0);
        RuleFor(q => q.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetBusinessUnitsQueryHandler : IRequestHandler<GetBusinessUnitsQuery, Result<PaginatedList<BusinessUnitListItemDto>>>
{
    private readonly IOrganizationAdministrationService _service;
    public GetBusinessUnitsQueryHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result<PaginatedList<BusinessUnitListItemDto>>> Handle(GetBusinessUnitsQuery request, CancellationToken ct) =>
        _service.GetBusinessUnitsAsync(new PaginationRequest(request.PageNumber, request.PageSize), request.Search, ct);
}
