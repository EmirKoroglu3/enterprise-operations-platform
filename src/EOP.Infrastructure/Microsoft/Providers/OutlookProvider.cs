using EOP.BuildingBlocks.Microsoft;
using Microsoft.Graph;
using Microsoft.Graph.Models;

namespace EOP.Infrastructure.Microsoft.Providers;

internal sealed class OutlookProvider : IOutlookProvider
{
    public async Task<OutlookEventResult> CreateEventAsync(
        OutlookCalendarEventRequest request, string accessToken, CancellationToken cancellationToken = default)
    {
        var client = MicrosoftGraphProvider.CreateGraphClient(accessToken);
        var evt = BuildEvent(request);
        var created = await client.Me.Events.PostAsync(evt, cancellationToken: cancellationToken);
        return new OutlookEventResult(created?.Id ?? string.Empty, created?.WebLink);
    }

    public async Task<OutlookEventResult> UpdateEventAsync(
        string eventId, OutlookCalendarEventRequest request, string accessToken, CancellationToken cancellationToken = default)
    {
        var client = MicrosoftGraphProvider.CreateGraphClient(accessToken);
        var evt = BuildEvent(request);
        var updated = await client.Me.Events[eventId].PatchAsync(evt, cancellationToken: cancellationToken);
        return new OutlookEventResult(eventId, updated?.WebLink);
    }

    public async Task DeleteEventAsync(string eventId, string accessToken, CancellationToken cancellationToken = default)
    {
        var client = MicrosoftGraphProvider.CreateGraphClient(accessToken);
        await client.Me.Events[eventId].DeleteAsync(cancellationToken: cancellationToken);
    }

    public async Task CancelEventAsync(string eventId, string? comment, string accessToken, CancellationToken cancellationToken = default)
    {
        var client = MicrosoftGraphProvider.CreateGraphClient(accessToken);
        await client.Me.Events[eventId].Cancel.PostAsync(
            new global::Microsoft.Graph.Me.Events.Item.Cancel.CancelPostRequestBody { Comment = comment },
            cancellationToken: cancellationToken);
    }

    private static Event BuildEvent(OutlookCalendarEventRequest request) => new()
    {
        Subject = request.Subject,
        Body = new ItemBody { Content = request.Body ?? string.Empty, ContentType = BodyType.Text },
        Start = new DateTimeTimeZone
        {
            DateTime = request.Start.ToString("yyyy-MM-ddTHH:mm:ss"),
            TimeZone = request.TimeZone
        },
        End = new DateTimeTimeZone
        {
            DateTime = request.End.ToString("yyyy-MM-ddTHH:mm:ss"),
            TimeZone = request.TimeZone
        },
        Location = request.Location is null ? null : new Location { DisplayName = request.Location },
        Attendees = request.Participants.Select(p => new Attendee
        {
            EmailAddress = new EmailAddress { Address = p.Email, Name = p.Name },
            Type = AttendeeType.Required
        }).ToList(),
        IsOnlineMeeting = request.IsOnlineMeeting,
        OnlineMeetingProvider = request.IsOnlineMeeting ? OnlineMeetingProviderType.TeamsForBusiness : null
    };
}
