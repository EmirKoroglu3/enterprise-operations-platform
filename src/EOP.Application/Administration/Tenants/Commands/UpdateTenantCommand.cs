using EOP.Application.Administration.Tenants.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Tenants.Commands;

public sealed record UpdateTenantCommand(Guid TenantId, string Name, IReadOnlyDictionary<string, string>? Configuration) : IRequest<Result>;

public sealed class UpdateTenantCommandValidator : AbstractValidator<UpdateTenantCommand>
{
    public UpdateTenantCommandValidator()
    {
        RuleFor(c => c.TenantId).NotEmpty(); RuleFor(c => c.Name).NotEmpty();
    }
}

public sealed class UpdateTenantCommandHandler : IRequestHandler<UpdateTenantCommand, Result>
{
    private readonly ITenantAdministrationService _service;
    public UpdateTenantCommandHandler(ITenantAdministrationService service) => _service = service;
    public Task<Result> Handle(UpdateTenantCommand request, CancellationToken ct) =>
        _service.UpdateTenantAsync(request.TenantId, new UpdateTenantRequest(request.Name, request.Configuration), ct);
}
