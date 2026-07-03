using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Commands;

public sealed record DeleteTeamCommand(Guid Id) : IRequest<Result>;

public sealed class DeleteTeamCommandValidator : AbstractValidator<DeleteTeamCommand>
{
    public DeleteTeamCommandValidator() => RuleFor(c => c.Id).NotEmpty();
}

public sealed class DeleteTeamCommandHandler : IRequestHandler<DeleteTeamCommand, Result>
{
    private readonly IOrganizationAdministrationService _service;
    public DeleteTeamCommandHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result> Handle(DeleteTeamCommand request, CancellationToken ct) =>
        _service.DeleteTeamAsync(request.Id, ct);
}
