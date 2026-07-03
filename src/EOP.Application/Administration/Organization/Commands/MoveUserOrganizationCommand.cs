using EOP.Application.Administration.Organization.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Commands;

public sealed record MoveUserOrganizationCommand(
    Guid UserId,
    Guid? BusinessUnitId,
    Guid? CompanyId,
    Guid? BranchId,
    Guid? DepartmentId,
    Guid? TeamId,
    Guid? PositionId) : IRequest<Result>;

public sealed class MoveUserOrganizationCommandValidator : AbstractValidator<MoveUserOrganizationCommand>
{
    public MoveUserOrganizationCommandValidator() => RuleFor(c => c.UserId).NotEmpty();
}

public sealed class MoveUserOrganizationCommandHandler : IRequestHandler<MoveUserOrganizationCommand, Result>
{
    private readonly IOrganizationAdministrationService _service;
    public MoveUserOrganizationCommandHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result> Handle(MoveUserOrganizationCommand request, CancellationToken ct) =>
        _service.MoveUserOrganizationAsync(new MoveUserOrganizationRequest(
            request.UserId, request.BusinessUnitId, request.CompanyId, request.BranchId,
            request.DepartmentId, request.TeamId, request.PositionId), ct);
}
