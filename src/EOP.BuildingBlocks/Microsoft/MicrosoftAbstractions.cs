namespace EOP.BuildingBlocks.Microsoft;

public sealed record Microsoft365Options
{
    public const string SectionName = "Microsoft365";

    public string TokenEncryptionKey { get; init; } = string.Empty;
    public string Authority { get; init; } = "https://login.microsoftonline.com";
    public string GraphBaseUrl { get; init; } = "https://graph.microsoft.com/v1.0";
    public int TokenRefreshBufferMinutes { get; init; } = 5;
    public int ApiLogRetentionDays { get; init; } = 30;
}

public enum MicrosoftGraphAuthMode
{
    Delegated = 0,
    Application = 1
}

public sealed record MicrosoftTokenSet(
    string AccessToken,
    string? RefreshToken,
    DateTimeOffset ExpiresAt,
    string? Scopes);

public sealed record MicrosoftAuthorizationRequest(
    string State,
    string? LoginHint = null,
    IReadOnlyList<string>? AdditionalScopes = null);

public sealed record MicrosoftAuthorizationUrlResult(string AuthorizationUrl, string State);

public sealed record MicrosoftTokenExchangeRequest(
    string AuthorizationCode,
    string RedirectUri,
    string? State = null);

public sealed record MicrosoftClientCredentialsRequest(
    string MicrosoftTenantId,
    string ClientId,
    string ClientSecret,
    IReadOnlyList<string> Scopes);

public sealed record MicrosoftGraphHealthResult(
    bool IsHealthy,
    string? Message,
    DateTimeOffset CheckedAt);

public interface IMicrosoftTokenEncryptionService
{
    string Encrypt(string plainText);
    string Decrypt(string cipherText);
}

public interface IMicrosoftTokenCache
{
    Task<MicrosoftTokenSet?> GetApplicationTokenAsync(Guid eopTenantId, CancellationToken cancellationToken = default);
    Task SetApplicationTokenAsync(Guid eopTenantId, MicrosoftTokenSet token, CancellationToken cancellationToken = default);
    Task InvalidateApplicationTokenAsync(Guid eopTenantId, CancellationToken cancellationToken = default);
    Task StoreOAuthStateAsync(string nonce, Guid eopTenantId, Guid userId, CancellationToken cancellationToken = default);
    Task<bool> TryConsumeOAuthStateAsync(string nonce, Guid eopTenantId, Guid userId, CancellationToken cancellationToken = default);
}

public interface IMicrosoftGraphProvider
{
    Task<MicrosoftAuthorizationUrlResult> GetAuthorizationUrlAsync(
        MicrosoftAuthorizationRequest request, CancellationToken cancellationToken = default);

    Task<MicrosoftTokenSet> ExchangeAuthorizationCodeAsync(
        MicrosoftTokenExchangeRequest request, CancellationToken cancellationToken = default);

    Task<MicrosoftTokenSet> RefreshTokenAsync(
        string refreshToken, CancellationToken cancellationToken = default);

    Task<MicrosoftTokenSet> RefreshTokenWithCredentialsAsync(
        MicrosoftClientCredentialsRequest credentials,
        string refreshToken,
        CancellationToken cancellationToken = default);

    Task<MicrosoftTokenSet> ExchangeAuthorizationCodeWithCredentialsAsync(
        MicrosoftClientCredentialsRequest credentials,
        MicrosoftTokenExchangeRequest request,
        CancellationToken cancellationToken = default);

    Task<MicrosoftTokenSet> GetClientCredentialsTokenAsync(
        MicrosoftClientCredentialsRequest request, CancellationToken cancellationToken = default);

    Task<MicrosoftGraphHealthResult> CheckHealthAsync(
        MicrosoftGraphAuthMode authMode,
        string accessToken,
        CancellationToken cancellationToken = default);

    Task<string> GetUserProfileAsync(string accessToken, CancellationToken cancellationToken = default);
}

// Teams

public sealed record TeamsChatMessageRequest(string ChatId, string Content, IReadOnlyList<string>? MentionUserIds = null);
public sealed record TeamsChannelMessageRequest(string TeamId, string ChannelId, string Content, IReadOnlyList<string>? MentionUserIds = null);
public sealed record TeamsCreateTeamRequest(string DisplayName, string? Description = null);
public sealed record TeamsCreateChannelRequest(string TeamId, string DisplayName, string? Description = null);
public sealed record TeamsMemberRequest(string TeamId, IReadOnlyList<string> UserIds);
public sealed record TeamsAdaptiveCardRequest(string TargetId, bool IsChannel, string CardJson);
public sealed record TeamsNotificationRequest(string TargetId, string Message, string NotificationType);

public sealed record TeamsOperationResult(string? ExternalId, bool Success, string? Message = null);

public interface ITeamsProvider
{
    Task<TeamsOperationResult> SendChatMessageAsync(TeamsChatMessageRequest request, string accessToken, CancellationToken cancellationToken = default);
    Task<TeamsOperationResult> SendChannelMessageAsync(TeamsChannelMessageRequest request, string accessToken, CancellationToken cancellationToken = default);
    Task<TeamsOperationResult> CreateTeamAsync(TeamsCreateTeamRequest request, string accessToken, CancellationToken cancellationToken = default);
    Task<TeamsOperationResult> CreateChannelAsync(TeamsCreateChannelRequest request, string accessToken, CancellationToken cancellationToken = default);
    Task<TeamsOperationResult> AddMembersAsync(TeamsMemberRequest request, string accessToken, CancellationToken cancellationToken = default);
    Task<TeamsOperationResult> RemoveMembersAsync(TeamsMemberRequest request, string accessToken, CancellationToken cancellationToken = default);
    Task<TeamsOperationResult> SendAdaptiveCardAsync(TeamsAdaptiveCardRequest request, string accessToken, CancellationToken cancellationToken = default);
    Task<TeamsOperationResult> SendNotificationAsync(TeamsNotificationRequest request, string accessToken, CancellationToken cancellationToken = default);
}

// Outlook

public sealed record OutlookEventParticipant(string Email, string? Name = null);
public sealed record OutlookCalendarEventRequest(
    string Subject,
    string? Body,
    DateTimeOffset Start,
    DateTimeOffset End,
    string TimeZone,
    string? Location,
    IReadOnlyList<OutlookEventParticipant> Participants,
    bool IsOnlineMeeting = false);

public sealed record OutlookEventResult(string EventId, string? WebLink);

public interface IOutlookProvider
{
    Task<OutlookEventResult> CreateEventAsync(OutlookCalendarEventRequest request, string accessToken, CancellationToken cancellationToken = default);
    Task<OutlookEventResult> UpdateEventAsync(string eventId, OutlookCalendarEventRequest request, string accessToken, CancellationToken cancellationToken = default);
    Task DeleteEventAsync(string eventId, string accessToken, CancellationToken cancellationToken = default);
    Task CancelEventAsync(string eventId, string? comment, string accessToken, CancellationToken cancellationToken = default);
}

// Exchange

public sealed record ExchangeMailAttachment(string FileName, string ContentType, byte[] Content);
public sealed record ExchangeMailRequest(
    string ToAddress,
    string Subject,
    string BodyHtml,
    string? CcAddresses = null,
    IReadOnlyList<ExchangeMailAttachment>? Attachments = null);

public sealed record ExchangeMailResult(string? MessageId, bool Success, string? Error = null);

public interface IExchangeProvider
{
    Task<ExchangeMailResult> SendMailAsync(ExchangeMailRequest request, string accessToken, CancellationToken cancellationToken = default);
}

// SharePoint

public sealed record SharePointUploadRequest(string SiteId, string DriveId, string FolderPath, string FileName, Stream Content, string ContentType);
public sealed record SharePointDownloadRequest(string SiteId, string DriveId, string ItemId);
public sealed record SharePointSyncRequest(string SiteId, string DriveId, string? FolderPath, bool Incremental);
public sealed record SharePointItemResult(string ItemId, string? WebUrl, long SizeInBytes);
public sealed record SharePointSyncResult(int ItemsProcessed, int ItemsFailed, string? Details);

public interface ISharePointProvider
{
    Task<SharePointItemResult> UploadAsync(SharePointUploadRequest request, string accessToken, CancellationToken cancellationToken = default);
    Task<Stream> DownloadAsync(SharePointDownloadRequest request, string accessToken, CancellationToken cancellationToken = default);
    Task<SharePointSyncResult> SyncFolderAsync(SharePointSyncRequest request, string accessToken, CancellationToken cancellationToken = default);
    Task<SharePointSyncResult> SyncMetadataAsync(SharePointSyncRequest request, string accessToken, CancellationToken cancellationToken = default);
    Task<SharePointSyncResult> SyncVersionsAsync(SharePointSyncRequest request, string accessToken, CancellationToken cancellationToken = default);
    Task<SharePointSyncResult> SyncPermissionsAsync(SharePointSyncRequest request, string accessToken, CancellationToken cancellationToken = default);
}

// OneDrive

public sealed record OneDriveUploadRequest(string DriveId, string FolderPath, string FileName, Stream Content, string ContentType);
public sealed record OneDriveDownloadRequest(string DriveId, string ItemId);
public sealed record OneDriveSyncRequest(string DriveId, string? FolderPath, bool Incremental);
public sealed record OneDriveItemResult(string ItemId, string? WebUrl, long SizeInBytes);
public sealed record OneDriveSyncResult(int ItemsProcessed, int ItemsFailed, string? Details);

public interface IOneDriveProvider
{
    Task<OneDriveItemResult> UploadAsync(OneDriveUploadRequest request, string accessToken, CancellationToken cancellationToken = default);
    Task<Stream> DownloadAsync(OneDriveDownloadRequest request, string accessToken, CancellationToken cancellationToken = default);
    Task<OneDriveSyncResult> SyncFolderAsync(OneDriveSyncRequest request, string accessToken, CancellationToken cancellationToken = default);
}
