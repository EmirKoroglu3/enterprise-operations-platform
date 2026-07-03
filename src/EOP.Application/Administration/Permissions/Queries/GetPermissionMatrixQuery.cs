using EOP.Application.Administration.Permissions.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Permissions.Queries;

public sealed record GetPermissionMatrixQuery() : IRequest<Result<PermissionMatrixDto>>;

public sealed class GetPermissionMatrixQueryValidator : AbstractValidator<GetPermissionMatrixQuery>
{
    public GetPermissionMatrixQueryValidator()
    {
        
    }
}

public sealed class GetPermissionMatrixQueryHandler : IRequestHandler<GetPermissionMatrixQuery, Result<PermissionMatrixDto>>
{
    private readonly IPermissionAdministrationService _service;
    public GetPermissionMatrixQueryHandler(IPermissionAdministrationService service) => _service = service;
    public Task<Result<PermissionMatrixDto>> Handle(GetPermissionMatrixQuery request, CancellationToken ct) =>
        _service.GetPermissionMatrixAsync(ct);
}
