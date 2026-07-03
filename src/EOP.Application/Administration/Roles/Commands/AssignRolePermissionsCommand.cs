using EOP.Application.Administration.Roles.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Roles.Commands;

public sealed record AssignRolePermissionsCommand(Guid RoleId, IReadOnlyCollection<Guid> PermissionIds) : IRequest<Result>;

public sealed class AssignRolePermissionsCommandValidator : AbstractValidator<AssignRolePermissionsCommand>
{
    public AssignRolePermissionsCommandValidator()
    {
        RuleFor(c => c.RoleId).NotEmpty();
    }
}

public sealed class AssignRolePermissionsCommandHandler : IRequestHandler<AssignRolePermissionsCommand, Result>
{
    private readonly IRoleAdministrationService _service;
    public AssignRolePermissionsCommandHandler(IRoleAdministrationService service) => _service = service;
    public Task<Result> Handle(AssignRolePermissionsCommand request, CancellationToken ct) =>
        _service.AssignPermissionsAsync(request.RoleId, new AssignRolePermissionsRequest(request.PermissionIds), ct);
}
