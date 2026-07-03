using EOP.Application.Administration.Permissions.Models;
using EOP.SharedKernel.Results;
using MediatR;

namespace EOP.Application.Administration.Permissions.Queries;

public sealed record GetPermissionCatalogQuery : IRequest<Result<IReadOnlyList<PermissionListItemDto>>>;

public sealed class GetPermissionCatalogQueryHandler : IRequestHandler<GetPermissionCatalogQuery, Result<IReadOnlyList<PermissionListItemDto>>>
{
    private readonly IPermissionAdministrationService _service;

    public GetPermissionCatalogQueryHandler(IPermissionAdministrationService service) => _service = service;

    public Task<Result<IReadOnlyList<PermissionListItemDto>>> Handle(GetPermissionCatalogQuery request, CancellationToken cancellationToken) =>
        _service.GetPermissionCatalogAsync(cancellationToken);
}
