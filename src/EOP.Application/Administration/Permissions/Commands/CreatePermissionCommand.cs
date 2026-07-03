using EOP.Application.Administration.Permissions.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Permissions.Commands;

public sealed record CreatePermissionCommand(string Code, string Module, string Resource, string Action, string Description, string? Category) : IRequest<Result<Guid>>;

public sealed class CreatePermissionCommandValidator : AbstractValidator<CreatePermissionCommand>
{
    public CreatePermissionCommandValidator()
    {
        RuleFor(c => c.Code).NotEmpty(); RuleFor(c => c.Module).NotEmpty();
    }
}

public sealed class CreatePermissionCommandHandler : IRequestHandler<CreatePermissionCommand, Result<Guid>>
{
    private readonly IPermissionAdministrationService _service;
    public CreatePermissionCommandHandler(IPermissionAdministrationService service) => _service = service;
    public Task<Result<Guid>> Handle(CreatePermissionCommand request, CancellationToken ct) =>
        _service.CreatePermissionAsync(new CreatePermissionRequest(request.Code, request.Module, request.Resource, request.Action, request.Description, request.Category), ct);
}
