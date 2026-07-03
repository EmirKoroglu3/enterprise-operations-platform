using EOP.Application.Analytics;
using EOP.Application.Analytics.Models;
using EOP.Infrastructure.Analytics.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace EOP.Infrastructure.Analytics;

internal sealed class AnalyticsLivePublisher : IAnalyticsLivePublisher
{
    private const string Method = "AnalyticsUpdated";
    private readonly IHubContext<AnalyticsHub> _hubContext;

    public AnalyticsLivePublisher(IHubContext<AnalyticsHub> hubContext) => _hubContext = hubContext;

    public Task PublishToUserAsync(Guid userId, AnalyticsLiveUpdateDto update, CancellationToken ct = default) =>
        _hubContext.Clients.Group(AnalyticsHubGroups.User(userId)).SendAsync(Method, update, ct);

    public Task PublishToTenantAsync(Guid tenantId, AnalyticsLiveUpdateDto update, CancellationToken ct = default) =>
        _hubContext.Clients.Group(AnalyticsHubGroups.Tenant(tenantId)).SendAsync(Method, update, ct);
}
