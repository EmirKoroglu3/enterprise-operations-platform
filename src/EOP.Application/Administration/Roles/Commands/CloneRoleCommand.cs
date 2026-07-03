using EOP.Application.Administration.Roles.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Roles.Commands;

public sealed record CloneRoleCommand(Guid RoleId, string NewName) : IRequest<Result<Guid>>;

public sealed class CloneRoleCommandValidator : AbstractValidator<CloneRoleCommand>
{
    public CloneRoleCommandValidator()
    {
        RuleFor(c => c.RoleId).NotEmpty(); RuleFor(c => c.NewName).NotEmpty();
    }
}

public sealed class CloneRoleCommandHandler : IRequestHandler<CloneRoleCommand, Result<Guid>>
{
    private readonly IRoleAdministrationService _service;
    public CloneRoleCommandHandler(IRoleAdministrationService service) => _service = service;
    public Task<Result<Guid>> Handle(CloneRoleCommand request, CancellationToken ct) =>
        _service.CloneRoleAsync(request.RoleId, new CloneRoleRequest(request.NewName), ct);
}
