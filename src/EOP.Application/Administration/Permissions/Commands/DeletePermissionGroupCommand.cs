using EOP.Application.Administration.Permissions.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Permissions.Commands;

public sealed record DeletePermissionGroupCommand(Guid GroupId) : IRequest<Result>;

public sealed class DeletePermissionGroupCommandValidator : AbstractValidator<DeletePermissionGroupCommand>
{
    public DeletePermissionGroupCommandValidator()
    {
        RuleFor(c => c.GroupId).NotEmpty();
    }
}

public sealed class DeletePermissionGroupCommandHandler : IRequestHandler<DeletePermissionGroupCommand, Result>
{
    private readonly IPermissionAdministrationService _service;
    public DeletePermissionGroupCommandHandler(IPermissionAdministrationService service) => _service = service;
    public Task<Result> Handle(DeletePermissionGroupCommand request, CancellationToken ct) =>
        _service.DeletePermissionGroupAsync(request.GroupId, ct);
}
