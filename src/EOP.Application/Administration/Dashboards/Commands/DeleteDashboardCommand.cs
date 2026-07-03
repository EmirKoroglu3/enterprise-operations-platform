using EOP.Application.Administration.Dashboards.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Dashboards.Commands;

public sealed record DeleteDashboardCommand(Guid DashboardId) : IRequest<Result>;

public sealed class DeleteDashboardCommandValidator : AbstractValidator<DeleteDashboardCommand>
{
    public DeleteDashboardCommandValidator()
    {
        RuleFor(c => c.DashboardId).NotEmpty();
    }
}

public sealed class DeleteDashboardCommandHandler : IRequestHandler<DeleteDashboardCommand, Result>
{
    private readonly IDashboardAdministrationService _service;
    public DeleteDashboardCommandHandler(IDashboardAdministrationService service) => _service = service;
    public Task<Result> Handle(DeleteDashboardCommand request, CancellationToken ct) =>
        _service.DeleteDashboardAsync(request.DashboardId, ct);
}
