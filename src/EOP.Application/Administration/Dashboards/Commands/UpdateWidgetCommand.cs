using EOP.Application.Administration.Dashboards.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Dashboards.Commands;

public sealed record UpdateWidgetCommand(Guid DashboardId, Guid WidgetId, string Title, string ConfigurationJson, int DisplayOrder) : IRequest<Result>;

public sealed class UpdateWidgetCommandValidator : AbstractValidator<UpdateWidgetCommand>
{
    public UpdateWidgetCommandValidator()
    {
        RuleFor(c => c.DashboardId).NotEmpty(); RuleFor(c => c.WidgetId).NotEmpty();
    }
}

public sealed class UpdateWidgetCommandHandler : IRequestHandler<UpdateWidgetCommand, Result>
{
    private readonly IDashboardAdministrationService _service;
    public UpdateWidgetCommandHandler(IDashboardAdministrationService service) => _service = service;
    public Task<Result> Handle(UpdateWidgetCommand request, CancellationToken ct) =>
        _service.UpdateWidgetAsync(request.DashboardId, request.WidgetId, new UpdateWidgetRequest(request.Title, request.ConfigurationJson, request.DisplayOrder), ct);
}
