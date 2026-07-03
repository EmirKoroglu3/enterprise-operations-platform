using EOP.Application.Administration.Organization.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Commands;

public sealed record CreateBusinessUnitCommand(string Name, string Code, Guid? ParentBusinessUnitId) : IRequest<Result<Guid>>;

public sealed class CreateBusinessUnitCommandValidator : AbstractValidator<CreateBusinessUnitCommand>
{
    public CreateBusinessUnitCommandValidator()
    {
        RuleFor(c => c.Name).NotEmpty(); RuleFor(c => c.Code).NotEmpty();
    }
}

public sealed class CreateBusinessUnitCommandHandler : IRequestHandler<CreateBusinessUnitCommand, Result<Guid>>
{
    private readonly IOrganizationAdministrationService _service;
    public CreateBusinessUnitCommandHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateBusinessUnitCommand request, CancellationToken ct) =>
        _service.CreateBusinessUnitAsync(new CreateBusinessUnitRequest(request.Name, request.Code, request.ParentBusinessUnitId), ct);
}
