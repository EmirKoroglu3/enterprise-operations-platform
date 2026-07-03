using EOP.Application.Administration.Organization.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Commands;

public sealed record CreateCompanyCommand(string Name, string Code, Guid? BusinessUnitId) : IRequest<Result<Guid>>;

public sealed class CreateCompanyCommandValidator : AbstractValidator<CreateCompanyCommand>
{
    public CreateCompanyCommandValidator()
    {
        RuleFor(c => c.Name).NotEmpty(); RuleFor(c => c.Code).NotEmpty();
    }
}

public sealed class CreateCompanyCommandHandler : IRequestHandler<CreateCompanyCommand, Result<Guid>>
{
    private readonly IOrganizationAdministrationService _service;
    public CreateCompanyCommandHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateCompanyCommand request, CancellationToken ct) =>
        _service.CreateCompanyAsync(new CreateCompanyRequest(request.Name, request.Code, request.BusinessUnitId), ct);
}
