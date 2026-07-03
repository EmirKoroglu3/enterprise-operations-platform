using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Commands;

public sealed record DeleteDepartmentCommand(Guid Id) : IRequest<Result>;

public sealed class DeleteDepartmentCommandValidator : AbstractValidator<DeleteDepartmentCommand>
{
    public DeleteDepartmentCommandValidator() => RuleFor(c => c.Id).NotEmpty();
}

public sealed class DeleteDepartmentCommandHandler : IRequestHandler<DeleteDepartmentCommand, Result>
{
    private readonly IOrganizationAdministrationService _service;
    public DeleteDepartmentCommandHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result> Handle(DeleteDepartmentCommand request, CancellationToken ct) =>
        _service.DeleteDepartmentAsync(request.Id, ct);
}
