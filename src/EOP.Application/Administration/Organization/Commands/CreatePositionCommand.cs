using EOP.Application.Administration.Organization.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Commands;

public sealed record CreatePositionCommand(string Title, string Code, Guid? DepartmentId) : IRequest<Result<Guid>>;

public sealed class CreatePositionCommandValidator : AbstractValidator<CreatePositionCommand>
{
    public CreatePositionCommandValidator()
    {
        RuleFor(c => c.Title).NotEmpty(); RuleFor(c => c.Code).NotEmpty();
    }
}

public sealed class CreatePositionCommandHandler : IRequestHandler<CreatePositionCommand, Result<Guid>>
{
    private readonly IOrganizationAdministrationService _service;
    public CreatePositionCommandHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result<Guid>> Handle(CreatePositionCommand request, CancellationToken ct) =>
        _service.CreatePositionAsync(new CreatePositionRequest(request.Title, request.Code, request.DepartmentId), ct);
}
