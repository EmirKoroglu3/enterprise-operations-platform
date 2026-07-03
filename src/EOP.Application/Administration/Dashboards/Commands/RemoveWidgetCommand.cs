using EOP.Application.Administration.Dashboards.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Dashboards.Commands;

public sealed record RemoveWidgetCommand(Guid DashboardId, Guid WidgetId) : IRequest<Result>;

public sealed class RemoveWidgetCommandValidator : AbstractValidator<RemoveWidgetCommand>
{
    public RemoveWidgetCommandValidator()
    {
        RuleFor(c => c.DashboardId).NotEmpty(); RuleFor(c => c.WidgetId).NotEmpty();
    }
}

public sealed class RemoveWidgetCommandHandler : IRequestHandler<RemoveWidgetCommand, Result>
{
    private readonly IDashboardAdministrationService _service;
    public RemoveWidgetCommandHandler(IDashboardAdministrationService service) => _service = service;
    public Task<Result> Handle(RemoveWidgetCommand request, CancellationToken ct) =>
        _service.RemoveWidgetAsync(request.DashboardId, request.WidgetId, ct);
}
