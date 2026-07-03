using EOP.Application.Administration.Organization.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Commands;

public sealed record CreateBranchCommand(Guid CompanyId, string Name, string Code, string? Address) : IRequest<Result<Guid>>;

public sealed class CreateBranchCommandValidator : AbstractValidator<CreateBranchCommand>
{
    public CreateBranchCommandValidator()
    {
        RuleFor(c => c.CompanyId).NotEmpty(); RuleFor(c => c.Name).NotEmpty(); RuleFor(c => c.Code).NotEmpty();
    }
}

public sealed class CreateBranchCommandHandler : IRequestHandler<CreateBranchCommand, Result<Guid>>
{
    private readonly IOrganizationAdministrationService _service;
    public CreateBranchCommandHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateBranchCommand request, CancellationToken ct) =>
        _service.CreateBranchAsync(new CreateBranchRequest(request.CompanyId, request.Name, request.Code, request.Address), ct);
}
