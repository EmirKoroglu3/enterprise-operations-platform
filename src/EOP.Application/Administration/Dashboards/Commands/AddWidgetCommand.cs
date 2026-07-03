using EOP.Application.Administration.Dashboards.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Dashboards.Commands;

public sealed record AddWidgetCommand(Guid DashboardId, string WidgetType, string Title, string ConfigurationJson, int DisplayOrder) : IRequest<Result<Guid>>;

public sealed class AddWidgetCommandValidator : AbstractValidator<AddWidgetCommand>
{
    public AddWidgetCommandValidator()
    {
        RuleFor(c => c.DashboardId).NotEmpty(); RuleFor(c => c.WidgetType).NotEmpty();
    }
}

public sealed class AddWidgetCommandHandler : IRequestHandler<AddWidgetCommand, Result<Guid>>
{
    private readonly IDashboardAdministrationService _service;
    public AddWidgetCommandHandler(IDashboardAdministrationService service) => _service = service;
    public Task<Result<Guid>> Handle(AddWidgetCommand request, CancellationToken ct) =>
        _service.AddWidgetAsync(request.DashboardId, new AddWidgetRequest(request.WidgetType, request.Title, request.ConfigurationJson, request.DisplayOrder), ct);
}
