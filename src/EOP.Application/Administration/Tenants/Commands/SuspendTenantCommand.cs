using EOP.Application.Administration.Tenants.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Tenants.Commands;

public sealed record SuspendTenantCommand(Guid TenantId) : IRequest<Result>;

public sealed class SuspendTenantCommandValidator : AbstractValidator<SuspendTenantCommand>
{
    public SuspendTenantCommandValidator()
    {
        RuleFor(c => c.TenantId).NotEmpty();
    }
}

public sealed class SuspendTenantCommandHandler : IRequestHandler<SuspendTenantCommand, Result>
{
    private readonly ITenantAdministrationService _service;
    public SuspendTenantCommandHandler(ITenantAdministrationService service) => _service = service;
    public Task<Result> Handle(SuspendTenantCommand request, CancellationToken ct) =>
        _service.SuspendTenantAsync(request.TenantId, ct);
}
