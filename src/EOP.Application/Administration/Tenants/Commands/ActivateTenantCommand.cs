using EOP.Application.Administration.Tenants.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Tenants.Commands;

public sealed record ActivateTenantCommand(Guid TenantId) : IRequest<Result>;

public sealed class ActivateTenantCommandValidator : AbstractValidator<ActivateTenantCommand>
{
    public ActivateTenantCommandValidator()
    {
        RuleFor(c => c.TenantId).NotEmpty();
    }
}

public sealed class ActivateTenantCommandHandler : IRequestHandler<ActivateTenantCommand, Result>
{
    private readonly ITenantAdministrationService _service;
    public ActivateTenantCommandHandler(ITenantAdministrationService service) => _service = service;
    public Task<Result> Handle(ActivateTenantCommand request, CancellationToken ct) =>
        _service.ActivateTenantAsync(request.TenantId, ct);
}
