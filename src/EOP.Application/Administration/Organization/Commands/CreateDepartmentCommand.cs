using EOP.Application.Administration.Organization.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Commands;

public sealed record CreateDepartmentCommand(Guid BranchId, string Name, string Code, Guid? ParentDepartmentId) : IRequest<Result<Guid>>;

public sealed class CreateDepartmentCommandValidator : AbstractValidator<CreateDepartmentCommand>
{
    public CreateDepartmentCommandValidator()
    {
        RuleFor(c => c.BranchId).NotEmpty(); RuleFor(c => c.Name).NotEmpty(); RuleFor(c => c.Code).NotEmpty();
    }
}

public sealed class CreateDepartmentCommandHandler : IRequestHandler<CreateDepartmentCommand, Result<Guid>>
{
    private readonly IOrganizationAdministrationService _service;
    public CreateDepartmentCommandHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateDepartmentCommand request, CancellationToken ct) =>
        _service.CreateDepartmentAsync(new CreateDepartmentRequest(request.BranchId, request.Name, request.Code, request.ParentDepartmentId), ct);
}
