using EOP.Application.Administration.Permissions.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;
using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;

namespace EOP.Application.Administration.Permissions.Queries;

public sealed record GetPermissionsQuery(int PageNumber, int PageSize, string? Search, string? Category) : IRequest<Result<PaginatedList<PermissionListItemDto>>>;

public sealed class GetPermissionsQueryValidator : AbstractValidator<GetPermissionsQuery>
{
    public GetPermissionsQueryValidator()
    {
        RuleFor(q => q.PageNumber).GreaterThan(0); RuleFor(q => q.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetPermissionsQueryHandler : IRequestHandler<GetPermissionsQuery, Result<PaginatedList<PermissionListItemDto>>>
{
    private readonly IPermissionAdministrationService _service;
    public GetPermissionsQueryHandler(IPermissionAdministrationService service) => _service = service;
    public Task<Result<PaginatedList<PermissionListItemDto>>> Handle(GetPermissionsQuery request, CancellationToken ct) =>
        _service.GetPermissionsAsync(new PaginationRequest(request.PageNumber, request.PageSize), request.Search, request.Category, ct);
}
