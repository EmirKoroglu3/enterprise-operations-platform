using EOP.Domain.Microsoft.Enums;

namespace EOP.Application.Microsoft.Models;

// Configuration

public sealed record MicrosoftTenantConfigDto(
    Guid Id,
    string MicrosoftTenantId,
    string ClientId,
    string RedirectUri,
    string GraphScopes,
    bool IsEnabled,
    bool TeamsEnabled,
    bool OutlookEnabled,
    bool ExchangeEnabled,
    bool SharePointEnabled,
    bool OneDriveEnabled,
    string? SharePointSiteUrl,
    string? OneDriveDriveId,
    bool HasClientSecret,
    DateTimeOffset? LastHealthCheckAt);

public sealed record UpsertMicrosoftTenantConfigRequest(
    string MicrosoftTenantId,
    string ClientId,
    string? ClientSecret,
    string RedirectUri,
    string GraphScopes,
    bool IsEnabled,
    bool TeamsEnabled,
    bool OutlookEnabled,
    bool ExchangeEnabled,
    bool SharePointEnabled,
    bool OneDriveEnabled,
    string? SharePointSiteUrl,
    string? OneDriveDriveId);

// User connections

public sealed record MicrosoftUserConnectionDto(
    Guid Id,
    Guid UserId,
    string MicrosoftUserId,
    string MicrosoftUserPrincipalName,
    MicrosoftConnectionStatus Status,
    bool IsDefault,
    DateTimeOffset AccessTokenExpiresAt,
    string? Scopes,
    string? LastError,
    DateTimeOffset? ConnectedAt);

public sealed record MicrosoftConnectCallbackRequest(string Code, string State);

public sealed record MicrosoftAuthorizationUrlDto(string AuthorizationUrl, string State);

// Sync

public sealed record MicrosoftSyncJobDto(
    Guid Id,
    MicrosoftProviderKind Provider,
    MicrosoftSyncType SyncType,
    MicrosoftSyncStatus Status,
    int ItemsProcessed,
    int ItemsFailed,
    string? ErrorMessage,
    DateTimeOffset? StartedAt,
    DateTimeOffset? CompletedAt,
    DateTimeOffset CreatedAt);

public sealed record TriggerMicrosoftSyncRequest(
    MicrosoftProviderKind Provider,
    MicrosoftSyncType SyncType,
    string? PayloadJson = null);

// Monitoring

public sealed record MicrosoftApiCallLogDto(
    Guid Id,
    MicrosoftProviderKind Provider,
    string Operation,
    MicrosoftApiCallStatus Status,
    int HttpStatusCode,
    int DurationMs,
    string? ErrorMessage,
    DateTimeOffset CalledAt);

public sealed record MicrosoftProviderHealthDto(
    MicrosoftProviderKind Provider,
    MicrosoftProviderHealthStatus Status,
    string? Message,
    DateTimeOffset CheckedAt,
    int FailedCallsLastHour,
    DateTimeOffset? TokenExpiresAt,
    DateTimeOffset? LastSyncAt);

// Dashboard

public sealed record MicrosoftDashboardDto(
    bool IsConfigured,
    bool IsConnected,
    int ActiveConnections,
    int PendingSyncJobs,
    int FailedSyncJobsLast24h,
    int ApiCallsLast24h,
    int FailedApiCallsLast24h,
    long MailQueuePending,
    IReadOnlyList<MicrosoftProviderHealthDto> ProviderHealth,
    IReadOnlyList<MicrosoftSyncJobDto> RecentSyncJobs,
    IReadOnlyList<MicrosoftApiCallLogDto> RecentApiCalls);

// Teams

public sealed record SendTeamsChatMessageRequest(string ChatId, string Content, IReadOnlyList<string>? MentionUserIds = null);
public sealed record SendTeamsChannelMessageRequest(string TeamId, string ChannelId, string Content, IReadOnlyList<string>? MentionUserIds = null);
public sealed record SendTeamsNotificationRequest(string TargetId, string Message, string NotificationType);

// Outlook

public sealed record SyncMeetingToOutlookRequest(Guid MeetingId);

// Exchange

public sealed record QueueExchangeMailRequest(
    string ToAddress,
    string Subject,
    string BodyHtml,
    string? CcAddresses = null,
    string? TemplateCode = null);

public sealed record MicrosoftMailQueueItemDto(
    Guid Id,
    string ToAddress,
    string Subject,
    MicrosoftMailQueueStatus Status,
    int RetryCount,
    string? ErrorMessage,
    DateTimeOffset? SentAt,
    DateTimeOffset CreatedAt);

// SharePoint / OneDrive

public sealed record SharePointSyncTriggerRequest(string? SiteId, string? DriveId, string? FolderPath, bool Incremental = true);
public sealed record OneDriveSyncTriggerRequest(string? DriveId, string? FolderPath, bool Incremental = true);

// Audit search

public sealed record MicrosoftApiLogSearchFilter(
    MicrosoftProviderKind? Provider = null,
    MicrosoftApiCallStatus? Status = null,
    DateTimeOffset? From = null,
    DateTimeOffset? To = null);

public sealed record MicrosoftSyncSearchFilter(
    MicrosoftProviderKind? Provider = null,
    MicrosoftSyncStatus? Status = null,
    DateTimeOffset? From = null,
    DateTimeOffset? To = null);
