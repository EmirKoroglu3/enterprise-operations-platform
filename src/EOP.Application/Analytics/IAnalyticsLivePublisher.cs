using EOP.Application.Analytics.Models;

namespace EOP.Application.Analytics;

public interface IAnalyticsLivePublisher
{
    Task PublishToUserAsync(Guid userId, AnalyticsLiveUpdateDto update, CancellationToken ct = default);
    Task PublishToTenantAsync(Guid tenantId, AnalyticsLiveUpdateDto update, CancellationToken ct = default);
}
