using EOP.Application.Administration.Organization.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Commands;

public sealed record CreateTeamCommand(Guid DepartmentId, string Name, string Code) : IRequest<Result<Guid>>;

public sealed class CreateTeamCommandValidator : AbstractValidator<CreateTeamCommand>
{
    public CreateTeamCommandValidator()
    {
        RuleFor(c => c.DepartmentId).NotEmpty(); RuleFor(c => c.Name).NotEmpty(); RuleFor(c => c.Code).NotEmpty();
    }
}

public sealed class CreateTeamCommandHandler : IRequestHandler<CreateTeamCommand, Result<Guid>>
{
    private readonly IOrganizationAdministrationService _service;
    public CreateTeamCommandHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateTeamCommand request, CancellationToken ct) =>
        _service.CreateTeamAsync(new CreateTeamRequest(request.DepartmentId, request.Name, request.Code), ct);
}
