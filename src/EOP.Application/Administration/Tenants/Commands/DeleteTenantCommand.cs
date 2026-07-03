using EOP.Application.Administration.Tenants.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Tenants.Commands;

public sealed record DeleteTenantCommand(Guid TenantId) : IRequest<Result>;

public sealed class DeleteTenantCommandValidator : AbstractValidator<DeleteTenantCommand>
{
    public DeleteTenantCommandValidator()
    {
        RuleFor(c => c.TenantId).NotEmpty();
    }
}

public sealed class DeleteTenantCommandHandler : IRequestHandler<DeleteTenantCommand, Result>
{
    private readonly ITenantAdministrationService _service;
    public DeleteTenantCommandHandler(ITenantAdministrationService service) => _service = service;
    public Task<Result> Handle(DeleteTenantCommand request, CancellationToken ct) =>
        _service.DeleteTenantAsync(request.TenantId, ct);
}
