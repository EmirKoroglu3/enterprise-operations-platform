using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Commands;

public sealed record DeleteBusinessUnitCommand(Guid Id) : IRequest<Result>;

public sealed class DeleteBusinessUnitCommandValidator : AbstractValidator<DeleteBusinessUnitCommand>
{
    public DeleteBusinessUnitCommandValidator() => RuleFor(c => c.Id).NotEmpty();
}

public sealed class DeleteBusinessUnitCommandHandler : IRequestHandler<DeleteBusinessUnitCommand, Result>
{
    private readonly IOrganizationAdministrationService _service;
    public DeleteBusinessUnitCommandHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result> Handle(DeleteBusinessUnitCommand request, CancellationToken ct) =>
        _service.DeleteBusinessUnitAsync(request.Id, ct);
}
