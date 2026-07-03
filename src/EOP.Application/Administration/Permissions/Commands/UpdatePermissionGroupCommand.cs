using EOP.Application.Administration.Permissions.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Permissions.Commands;

public sealed record UpdatePermissionGroupCommand(Guid GroupId, string Name, string? Description, IReadOnlyCollection<Guid> PermissionIds) : IRequest<Result>;

public sealed class UpdatePermissionGroupCommandValidator : AbstractValidator<UpdatePermissionGroupCommand>
{
    public UpdatePermissionGroupCommandValidator()
    {
        RuleFor(c => c.GroupId).NotEmpty(); RuleFor(c => c.Name).NotEmpty();
    }
}

public sealed class UpdatePermissionGroupCommandHandler : IRequestHandler<UpdatePermissionGroupCommand, Result>
{
    private readonly IPermissionAdministrationService _service;
    public UpdatePermissionGroupCommandHandler(IPermissionAdministrationService service) => _service = service;
    public Task<Result> Handle(UpdatePermissionGroupCommand request, CancellationToken ct) =>
        _service.UpdatePermissionGroupAsync(request.GroupId, new UpdatePermissionGroupRequest(request.Name, request.Description, request.PermissionIds), ct);
}
