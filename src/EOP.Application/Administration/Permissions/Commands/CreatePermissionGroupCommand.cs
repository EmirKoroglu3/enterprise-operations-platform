using EOP.Application.Administration.Permissions.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Permissions.Commands;

public sealed record CreatePermissionGroupCommand(string Name, string Code, string? Description, IReadOnlyCollection<Guid> PermissionIds) : IRequest<Result<Guid>>;

public sealed class CreatePermissionGroupCommandValidator : AbstractValidator<CreatePermissionGroupCommand>
{
    public CreatePermissionGroupCommandValidator()
    {
        RuleFor(c => c.Name).NotEmpty(); RuleFor(c => c.Code).NotEmpty();
    }
}

public sealed class CreatePermissionGroupCommandHandler : IRequestHandler<CreatePermissionGroupCommand, Result<Guid>>
{
    private readonly IPermissionAdministrationService _service;
    public CreatePermissionGroupCommandHandler(IPermissionAdministrationService service) => _service = service;
    public Task<Result<Guid>> Handle(CreatePermissionGroupCommand request, CancellationToken ct) =>
        _service.CreatePermissionGroupAsync(new CreatePermissionGroupRequest(request.Name, request.Code, request.Description, request.PermissionIds), ct);
}
