using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Application.Meetings.Queries;
using EOP.Domain.Meetings.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Meetings;

[ApiController]
[Authorize]
[Route("api/meetings/calendar")]
[Tags("Meetings - Calendar")]
public sealed class MeetingCalendarController : ControllerBase
{
    private readonly IMediator _mediator;

    public MeetingCalendarController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [RequirePermission("meetings.read")]
    public async Task<IActionResult> GetCalendar(
        [FromQuery] CalendarScope scope = CalendarScope.Personal,
        [FromQuery] CalendarView view = CalendarView.Month,
        [FromQuery] DateTimeOffset? referenceDate = null,
        CancellationToken cancellationToken = default)
    {
        var date = referenceDate ?? DateTimeOffset.UtcNow;
        return (await _mediator.Send(new GetCalendarQuery(scope, view, date), cancellationToken)).ToActionResult();
    }
}
