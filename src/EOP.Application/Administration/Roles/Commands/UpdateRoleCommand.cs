using EOP.Application.Administration.Roles.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Roles.Commands;

public sealed record UpdateRoleCommand(Guid RoleId, string? Description) : IRequest<Result>;

public sealed class UpdateRoleCommandValidator : AbstractValidator<UpdateRoleCommand>
{
    public UpdateRoleCommandValidator()
    {
        RuleFor(c => c.RoleId).NotEmpty();
    }
}

public sealed class UpdateRoleCommandHandler : IRequestHandler<UpdateRoleCommand, Result>
{
    private readonly IRoleAdministrationService _service;
    public UpdateRoleCommandHandler(IRoleAdministrationService service) => _service = service;
    public Task<Result> Handle(UpdateRoleCommand request, CancellationToken ct) =>
        _service.UpdateRoleAsync(request.RoleId, new UpdateRoleRequest(request.Description), ct);
}
