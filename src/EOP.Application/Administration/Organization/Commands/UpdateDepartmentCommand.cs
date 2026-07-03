using EOP.Application.Administration.Organization.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Commands;

public sealed record UpdateDepartmentCommand(Guid Id, string Name) : IRequest<Result>;

public sealed class UpdateDepartmentCommandValidator : AbstractValidator<UpdateDepartmentCommand>
{
    public UpdateDepartmentCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.Name).NotEmpty();
    }
}

public sealed class UpdateDepartmentCommandHandler : IRequestHandler<UpdateDepartmentCommand, Result>
{
    private readonly IOrganizationAdministrationService _service;
    public UpdateDepartmentCommandHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result> Handle(UpdateDepartmentCommand request, CancellationToken ct) =>
        _service.UpdateDepartmentAsync(request.Id, new UpdateDepartmentRequest(request.Name), ct);
}
