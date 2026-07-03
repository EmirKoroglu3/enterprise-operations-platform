using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Commands;

public sealed record DeleteCompanyCommand(Guid Id) : IRequest<Result>;

public sealed class DeleteCompanyCommandValidator : AbstractValidator<DeleteCompanyCommand>
{
    public DeleteCompanyCommandValidator() => RuleFor(c => c.Id).NotEmpty();
}

public sealed class DeleteCompanyCommandHandler : IRequestHandler<DeleteCompanyCommand, Result>
{
    private readonly IOrganizationAdministrationService _service;
    public DeleteCompanyCommandHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result> Handle(DeleteCompanyCommand request, CancellationToken ct) =>
        _service.DeleteCompanyAsync(request.Id, ct);
}
