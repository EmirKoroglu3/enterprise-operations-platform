using EOP.Application.Administration.Organization.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Commands;

public sealed record UpdateCompanyCommand(Guid Id, string Name) : IRequest<Result>;

public sealed class UpdateCompanyCommandValidator : AbstractValidator<UpdateCompanyCommand>
{
    public UpdateCompanyCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.Name).NotEmpty();
    }
}

public sealed class UpdateCompanyCommandHandler : IRequestHandler<UpdateCompanyCommand, Result>
{
    private readonly IOrganizationAdministrationService _service;
    public UpdateCompanyCommandHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result> Handle(UpdateCompanyCommand request, CancellationToken ct) =>
        _service.UpdateCompanyAsync(request.Id, new UpdateCompanyRequest(request.Name), ct);
}
