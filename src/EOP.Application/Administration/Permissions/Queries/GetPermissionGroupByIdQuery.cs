using EOP.Application.Administration.Permissions.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Permissions.Queries;

public sealed record GetPermissionGroupByIdQuery(Guid GroupId) : IRequest<Result<PermissionGroupDetailDto>>;

public sealed class GetPermissionGroupByIdQueryValidator : AbstractValidator<GetPermissionGroupByIdQuery>
{
    public GetPermissionGroupByIdQueryValidator()
    {
        RuleFor(q => q.GroupId).NotEmpty();
    }
}

public sealed class GetPermissionGroupByIdQueryHandler : IRequestHandler<GetPermissionGroupByIdQuery, Result<PermissionGroupDetailDto>>
{
    private readonly IPermissionAdministrationService _service;
    public GetPermissionGroupByIdQueryHandler(IPermissionAdministrationService service) => _service = service;
    public Task<Result<PermissionGroupDetailDto>> Handle(GetPermissionGroupByIdQuery request, CancellationToken ct) =>
        _service.GetPermissionGroupByIdAsync(request.GroupId, ct);
}
