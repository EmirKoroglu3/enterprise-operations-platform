using EOP.Application.Administration.Roles.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;
using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;

namespace EOP.Application.Administration.Roles.Queries;

public sealed record GetRolesQuery(int PageNumber, int PageSize, string? Search) : IRequest<Result<PaginatedList<RoleListItemDto>>>;

public sealed class GetRolesQueryValidator : AbstractValidator<GetRolesQuery>
{
    public GetRolesQueryValidator()
    {
        RuleFor(q => q.PageNumber).GreaterThan(0); RuleFor(q => q.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetRolesQueryHandler : IRequestHandler<GetRolesQuery, Result<PaginatedList<RoleListItemDto>>>
{
    private readonly IRoleAdministrationService _service;
    public GetRolesQueryHandler(IRoleAdministrationService service) => _service = service;
    public Task<Result<PaginatedList<RoleListItemDto>>> Handle(GetRolesQuery request, CancellationToken ct) =>
        _service.GetRolesAsync(new PaginationRequest(request.PageNumber, request.PageSize), request.Search, ct);
}
