using EOP.Application.Administration.Permissions.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Permissions.Commands;

public sealed record DeletePermissionCommand(Guid PermissionId) : IRequest<Result>;

public sealed class DeletePermissionCommandValidator : AbstractValidator<DeletePermissionCommand>
{
    public DeletePermissionCommandValidator()
    {
        RuleFor(c => c.PermissionId).NotEmpty();
    }
}

public sealed class DeletePermissionCommandHandler : IRequestHandler<DeletePermissionCommand, Result>
{
    private readonly IPermissionAdministrationService _service;
    public DeletePermissionCommandHandler(IPermissionAdministrationService service) => _service = service;
    public Task<Result> Handle(DeletePermissionCommand request, CancellationToken ct) =>
        _service.DeletePermissionAsync(request.PermissionId, ct);
}
