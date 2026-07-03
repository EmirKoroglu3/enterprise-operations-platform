using EOP.Application.Administration.Roles.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Roles.Commands;

public sealed record DeleteRoleCommand(Guid RoleId) : IRequest<Result>;

public sealed class DeleteRoleCommandValidator : AbstractValidator<DeleteRoleCommand>
{
    public DeleteRoleCommandValidator()
    {
        RuleFor(c => c.RoleId).NotEmpty();
    }
}

public sealed class DeleteRoleCommandHandler : IRequestHandler<DeleteRoleCommand, Result>
{
    private readonly IRoleAdministrationService _service;
    public DeleteRoleCommandHandler(IRoleAdministrationService service) => _service = service;
    public Task<Result> Handle(DeleteRoleCommand request, CancellationToken ct) =>
        _service.DeleteRoleAsync(request.RoleId, ct);
}
