using EOP.Application.Meetings.AgendaMinutes.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Meetings.AgendaMinutes;

public sealed record GetTimelineQuery(Guid MeetingId) : IRequest<Result<IReadOnlyList<TimelineEventDto>>>;

public sealed class GetTimelineQueryValidator : AbstractValidator<GetTimelineQuery>
{
    public GetTimelineQueryValidator() => RuleFor(q => q.MeetingId).NotEmpty();
}

public sealed class GetTimelineQueryHandler : IRequestHandler<GetTimelineQuery, Result<IReadOnlyList<TimelineEventDto>>>
{
    private readonly IAgendaMinutesService _service;
    public GetTimelineQueryHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result<IReadOnlyList<TimelineEventDto>>> Handle(GetTimelineQuery request, CancellationToken ct) =>
        _service.GetTimelineAsync(request.MeetingId, ct);
}
