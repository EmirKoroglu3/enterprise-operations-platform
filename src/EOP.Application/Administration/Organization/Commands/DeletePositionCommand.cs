using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Commands;

public sealed record DeletePositionCommand(Guid Id) : IRequest<Result>;

public sealed class DeletePositionCommandValidator : AbstractValidator<DeletePositionCommand>
{
    public DeletePositionCommandValidator() => RuleFor(c => c.Id).NotEmpty();
}

public sealed class DeletePositionCommandHandler : IRequestHandler<DeletePositionCommand, Result>
{
    private readonly IOrganizationAdministrationService _service;
    public DeletePositionCommandHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result> Handle(DeletePositionCommand request, CancellationToken ct) =>
        _service.DeletePositionAsync(request.Id, ct);
}
