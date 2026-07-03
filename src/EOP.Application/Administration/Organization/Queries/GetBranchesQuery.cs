using EOP.Application.Administration.Common;
using EOP.Application.Administration.Organization.Models;
using EOP.Application.Common.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Queries;

public sealed record GetBranchesQuery(int PageNumber, int PageSize, Guid? CompanyId, string? Search)
    : IRequest<Result<PaginatedList<BranchListItemDto>>>;

public sealed class GetBranchesQueryValidator : AbstractValidator<GetBranchesQuery>
{
    public GetBranchesQueryValidator()
    {
        RuleFor(q => q.PageNumber).GreaterThan(0);
        RuleFor(q => q.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetBranchesQueryHandler : IRequestHandler<GetBranchesQuery, Result<PaginatedList<BranchListItemDto>>>
{
    private readonly IOrganizationAdministrationService _service;
    public GetBranchesQueryHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result<PaginatedList<BranchListItemDto>>> Handle(GetBranchesQuery request, CancellationToken ct) =>
        _service.GetBranchesAsync(new PaginationRequest(request.PageNumber, request.PageSize), request.CompanyId, request.Search, ct);
}
