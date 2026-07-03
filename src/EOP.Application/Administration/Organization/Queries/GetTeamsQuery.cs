using EOP.Application.Administration.Common;
using EOP.Application.Administration.Organization.Models;
using EOP.Application.Common.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Queries;

public sealed record GetTeamsQuery(int PageNumber, int PageSize, Guid? DepartmentId, string? Search)
    : IRequest<Result<PaginatedList<TeamListItemDto>>>;

public sealed class GetTeamsQueryValidator : AbstractValidator<GetTeamsQuery>
{
    public GetTeamsQueryValidator()
    {
        RuleFor(q => q.PageNumber).GreaterThan(0);
        RuleFor(q => q.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetTeamsQueryHandler : IRequestHandler<GetTeamsQuery, Result<PaginatedList<TeamListItemDto>>>
{
    private readonly IOrganizationAdministrationService _service;
    public GetTeamsQueryHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result<PaginatedList<TeamListItemDto>>> Handle(GetTeamsQuery request, CancellationToken ct) =>
        _service.GetTeamsAsync(new PaginationRequest(request.PageNumber, request.PageSize), request.DepartmentId, request.Search, ct);
}
