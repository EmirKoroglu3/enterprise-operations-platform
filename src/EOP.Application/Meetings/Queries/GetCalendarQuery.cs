using EOP.Application.Meetings.Models;
using EOP.Domain.Meetings.Enums;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Meetings.Queries;

public sealed record GetCalendarQuery(
    CalendarScope Scope,
    CalendarView View,
    DateTimeOffset ReferenceDate) : IRequest<Result<IReadOnlyList<CalendarEventDto>>>;

public sealed class GetCalendarQueryValidator : AbstractValidator<GetCalendarQuery>
{
    public GetCalendarQueryValidator() => RuleFor(q => q.ReferenceDate).NotEmpty();
}

public sealed class GetCalendarQueryHandler : IRequestHandler<GetCalendarQuery, Result<IReadOnlyList<CalendarEventDto>>>
{
    private readonly IMeetingService _service;

    public GetCalendarQueryHandler(IMeetingService service) => _service = service;

    public Task<Result<IReadOnlyList<CalendarEventDto>>> Handle(GetCalendarQuery request, CancellationToken cancellationToken) =>
        _service.GetCalendarAsync(
            new CalendarQueryRequest(request.Scope, request.View, request.ReferenceDate),
            cancellationToken);
}
