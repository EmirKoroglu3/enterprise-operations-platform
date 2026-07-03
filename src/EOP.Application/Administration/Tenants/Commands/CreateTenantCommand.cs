using EOP.Application.Administration.Tenants.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;
using EOP.Domain.Platform.Enums;

namespace EOP.Application.Administration.Tenants.Commands;

public sealed record CreateTenantCommand(string Name, string Slug, TenantPlanType PlanType, Guid? ParentTenantId) : IRequest<Result<Guid>>;

public sealed class CreateTenantCommandValidator : AbstractValidator<CreateTenantCommand>
{
    public CreateTenantCommandValidator()
    {
        RuleFor(c => c.Name).NotEmpty(); RuleFor(c => c.Slug).NotEmpty();
    }
}

public sealed class CreateTenantCommandHandler : IRequestHandler<CreateTenantCommand, Result<Guid>>
{
    private readonly ITenantAdministrationService _service;
    public CreateTenantCommandHandler(ITenantAdministrationService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateTenantCommand request, CancellationToken ct) =>
        _service.CreateTenantAsync(new CreateTenantRequest(request.Name, request.Slug, request.PlanType, request.ParentTenantId), ct);
}
