using EOP.Application.Administration.Roles.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;
using EOP.Domain.Identity.Enums;

namespace EOP.Application.Administration.Roles.Commands;

public sealed record CreateRoleCommand(string Name, string? Description, RoleScope Scope) : IRequest<Result<Guid>>;

public sealed class CreateRoleCommandValidator : AbstractValidator<CreateRoleCommand>
{
    public CreateRoleCommandValidator()
    {
        RuleFor(c => c.Name).NotEmpty();
    }
}

public sealed class CreateRoleCommandHandler : IRequestHandler<CreateRoleCommand, Result<Guid>>
{
    private readonly IRoleAdministrationService _service;
    public CreateRoleCommandHandler(IRoleAdministrationService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateRoleCommand request, CancellationToken ct) =>
        _service.CreateRoleAsync(new CreateRoleRequest(request.Name, request.Description, request.Scope), ct);
}
