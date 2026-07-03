using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Application.Microsoft.Models;
using EOP.BuildingBlocks.Microsoft;
using EOP.SharedKernel.Results;

namespace EOP.Application.Microsoft;

public interface IMicrosoft365Service
{
    // Configuration
    Task<Result<MicrosoftTenantConfigDto>> GetTenantConfigAsync(CancellationToken ct = default);
    Task<Result<Guid>> UpsertTenantConfigAsync(UpsertMicrosoftTenantConfigRequest request, CancellationToken ct = default);

    // OAuth / connections
    Task<Result<MicrosoftAuthorizationUrlDto>> GetAuthorizationUrlAsync(CancellationToken ct = default);
    Task<Result<MicrosoftUserConnectionDto>> CompleteConnectionAsync(MicrosoftConnectCallbackRequest request, CancellationToken ct = default);
    Task<Result> DisconnectAsync(Guid connectionId, CancellationToken ct = default);
    Task<Result<MicrosoftUserConnectionDto>> RefreshConnectionAsync(Guid connectionId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<MicrosoftUserConnectionDto>>> GetMyConnectionsAsync(CancellationToken ct = default);
    Task<Result> SetDefaultConnectionAsync(Guid connectionId, CancellationToken ct = default);

    // Sync
    Task<Result<Guid>> TriggerSyncAsync(TriggerMicrosoftSyncRequest request, CancellationToken ct = default);
    Task<Result<PaginatedList<MicrosoftSyncJobDto>>> SearchSyncJobsAsync(
        PaginationRequest pagination, MicrosoftSyncSearchFilter filter, CancellationToken ct = default);
    Task<Result> ProcessSyncJobAsync(Guid syncJobId, CancellationToken ct = default);

    // Monitoring
    Task<Result<PaginatedList<MicrosoftApiCallLogDto>>> SearchApiLogsAsync(
        PaginationRequest pagination, MicrosoftApiLogSearchFilter filter, CancellationToken ct = default);
    Task<Result<IReadOnlyList<MicrosoftProviderHealthDto>>> GetProviderHealthAsync(CancellationToken ct = default);
    Task<Result> RefreshProviderHealthAsync(CancellationToken ct = default);

    // Dashboard
    Task<Result<MicrosoftDashboardDto>> GetDashboardAsync(CancellationToken ct = default);

    // Teams
    Task<Result> SendTeamsChatMessageAsync(SendTeamsChatMessageRequest request, CancellationToken ct = default);
    Task<Result> SendTeamsChannelMessageAsync(SendTeamsChannelMessageRequest request, CancellationToken ct = default);
    Task<Result> SendTeamsNotificationAsync(SendTeamsNotificationRequest request, CancellationToken ct = default);

    // Outlook
    Task<Result<string>> SyncMeetingToOutlookAsync(SyncMeetingToOutlookRequest request, CancellationToken ct = default);

    // Exchange
    Task<Result<Guid>> QueueMailAsync(QueueExchangeMailRequest request, CancellationToken ct = default);
    Task<Result<PaginatedList<MicrosoftMailQueueItemDto>>> SearchMailQueueAsync(
        PaginationRequest pagination, CancellationToken ct = default);
    Task<Result> ProcessMailQueueItemAsync(Guid mailQueueItemId, CancellationToken ct = default);

    // SharePoint / OneDrive
    Task<Result<Guid>> TriggerSharePointSyncAsync(SharePointSyncTriggerRequest request, CancellationToken ct = default);
    Task<Result<Guid>> TriggerOneDriveSyncAsync(OneDriveSyncTriggerRequest request, CancellationToken ct = default);

    // Token maintenance
    Task<Result> RefreshExpiringTokensAsync(CancellationToken ct = default);
}
