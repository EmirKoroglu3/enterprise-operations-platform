using EOP.Application.Administration.Dashboards.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Dashboards.Commands;

public sealed record UpdateDashboardCommand(Guid DashboardId, string Name, bool IsDefault, string LayoutJson) : IRequest<Result>;

public sealed class UpdateDashboardCommandValidator : AbstractValidator<UpdateDashboardCommand>
{
    public UpdateDashboardCommandValidator()
    {
        RuleFor(c => c.DashboardId).NotEmpty();
    }
}

public sealed class UpdateDashboardCommandHandler : IRequestHandler<UpdateDashboardCommand, Result>
{
    private readonly IDashboardAdministrationService _service;
    public UpdateDashboardCommandHandler(IDashboardAdministrationService service) => _service = service;
    public Task<Result> Handle(UpdateDashboardCommand request, CancellationToken ct) =>
        _service.UpdateDashboardAsync(request.DashboardId, new UpdateDashboardRequest(request.Name, request.IsDefault, request.LayoutJson), ct);
}
