using EOP.Application.Administration.Tenants.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Tenants.Commands;

public sealed record DeleteBusinessCalendarCommand(Guid CalendarId) : IRequest<Result>;

public sealed class DeleteBusinessCalendarCommandValidator : AbstractValidator<DeleteBusinessCalendarCommand>
{
    public DeleteBusinessCalendarCommandValidator()
    {
        RuleFor(c => c.CalendarId).NotEmpty();
    }
}

public sealed class DeleteBusinessCalendarCommandHandler : IRequestHandler<DeleteBusinessCalendarCommand, Result>
{
    private readonly ITenantAdministrationService _service;
    public DeleteBusinessCalendarCommandHandler(ITenantAdministrationService service) => _service = service;
    public Task<Result> Handle(DeleteBusinessCalendarCommand request, CancellationToken ct) =>
        _service.DeleteBusinessCalendarAsync(request.CalendarId, ct);
}
