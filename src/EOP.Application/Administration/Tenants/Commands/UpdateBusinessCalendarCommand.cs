using EOP.Application.Administration.Tenants.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Tenants.Commands;

public sealed record UpdateBusinessCalendarCommand(Guid CalendarId, string TimeZone, string WorkingDays, TimeOnly WorkDayStart, TimeOnly WorkDayEnd) : IRequest<Result>;

public sealed class UpdateBusinessCalendarCommandValidator : AbstractValidator<UpdateBusinessCalendarCommand>
{
    public UpdateBusinessCalendarCommandValidator()
    {
        RuleFor(c => c.CalendarId).NotEmpty();
    }
}

public sealed class UpdateBusinessCalendarCommandHandler : IRequestHandler<UpdateBusinessCalendarCommand, Result>
{
    private readonly ITenantAdministrationService _service;
    public UpdateBusinessCalendarCommandHandler(ITenantAdministrationService service) => _service = service;
    public Task<Result> Handle(UpdateBusinessCalendarCommand request, CancellationToken ct) =>
        _service.UpdateBusinessCalendarAsync(request.CalendarId, new UpdateBusinessCalendarRequest(request.TimeZone, request.WorkingDays, request.WorkDayStart, request.WorkDayEnd), ct);
}
