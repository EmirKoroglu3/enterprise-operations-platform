using EOP.Application.Administration.Permissions.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Permissions.Commands;

public sealed record UpdatePermissionCommand(Guid PermissionId, string Description, string? Category) : IRequest<Result>;

public sealed class UpdatePermissionCommandValidator : AbstractValidator<UpdatePermissionCommand>
{
    public UpdatePermissionCommandValidator()
    {
        RuleFor(c => c.PermissionId).NotEmpty();
    }
}

public sealed class UpdatePermissionCommandHandler : IRequestHandler<UpdatePermissionCommand, Result>
{
    private readonly IPermissionAdministrationService _service;
    public UpdatePermissionCommandHandler(IPermissionAdministrationService service) => _service = service;
    public Task<Result> Handle(UpdatePermissionCommand request, CancellationToken ct) =>
        _service.UpdatePermissionAsync(request.PermissionId, new UpdatePermissionRequest(request.Description, request.Category), ct);
}
