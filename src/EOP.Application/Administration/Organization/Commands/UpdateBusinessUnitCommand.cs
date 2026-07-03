using EOP.Application.Administration.Organization.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Commands;

public sealed record UpdateBusinessUnitCommand(Guid Id, string Name) : IRequest<Result>;

public sealed class UpdateBusinessUnitCommandValidator : AbstractValidator<UpdateBusinessUnitCommand>
{
    public UpdateBusinessUnitCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.Name).NotEmpty();
    }
}

public sealed class UpdateBusinessUnitCommandHandler : IRequestHandler<UpdateBusinessUnitCommand, Result>
{
    private readonly IOrganizationAdministrationService _service;
    public UpdateBusinessUnitCommandHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result> Handle(UpdateBusinessUnitCommand request, CancellationToken ct) =>
        _service.UpdateBusinessUnitAsync(request.Id, new UpdateBusinessUnitRequest(request.Name), ct);
}
