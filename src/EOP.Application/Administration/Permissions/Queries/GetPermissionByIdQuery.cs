using EOP.Application.Administration.Permissions.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Permissions.Queries;

public sealed record GetPermissionByIdQuery(Guid PermissionId) : IRequest<Result<PermissionDetailDto>>;

public sealed class GetPermissionByIdQueryValidator : AbstractValidator<GetPermissionByIdQuery>
{
    public GetPermissionByIdQueryValidator()
    {
        RuleFor(q => q.PermissionId).NotEmpty();
    }
}

public sealed class GetPermissionByIdQueryHandler : IRequestHandler<GetPermissionByIdQuery, Result<PermissionDetailDto>>
{
    private readonly IPermissionAdministrationService _service;
    public GetPermissionByIdQueryHandler(IPermissionAdministrationService service) => _service = service;
    public Task<Result<PermissionDetailDto>> Handle(GetPermissionByIdQuery request, CancellationToken ct) =>
        _service.GetPermissionByIdAsync(request.PermissionId, ct);
}
