using EOP.Application.Administration.Organization.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Commands;

public sealed record UpdateTeamCommand(Guid Id, string Name) : IRequest<Result>;

public sealed class UpdateTeamCommandValidator : AbstractValidator<UpdateTeamCommand>
{
    public UpdateTeamCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.Name).NotEmpty();
    }
}

public sealed class UpdateTeamCommandHandler : IRequestHandler<UpdateTeamCommand, Result>
{
    private readonly IOrganizationAdministrationService _service;
    public UpdateTeamCommandHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result> Handle(UpdateTeamCommand request, CancellationToken ct) =>
        _service.UpdateTeamAsync(request.Id, new UpdateTeamRequest(request.Name), ct);
}
