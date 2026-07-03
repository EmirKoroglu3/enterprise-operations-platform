using EOP.Application.Administration.Permissions.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;
using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;

namespace EOP.Application.Administration.Permissions.Queries;

public sealed record GetPermissionGroupsQuery(int PageNumber, int PageSize, string? Search) : IRequest<Result<PaginatedList<PermissionGroupListItemDto>>>;

public sealed class GetPermissionGroupsQueryValidator : AbstractValidator<GetPermissionGroupsQuery>
{
    public GetPermissionGroupsQueryValidator()
    {
        RuleFor(q => q.PageNumber).GreaterThan(0); RuleFor(q => q.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetPermissionGroupsQueryHandler : IRequestHandler<GetPermissionGroupsQuery, Result<PaginatedList<PermissionGroupListItemDto>>>
{
    private readonly IPermissionAdministrationService _service;
    public GetPermissionGroupsQueryHandler(IPermissionAdministrationService service) => _service = service;
    public Task<Result<PaginatedList<PermissionGroupListItemDto>>> Handle(GetPermissionGroupsQuery request, CancellationToken ct) =>
        _service.GetPermissionGroupsAsync(new PaginationRequest(request.PageNumber, request.PageSize), request.Search, ct);
}
