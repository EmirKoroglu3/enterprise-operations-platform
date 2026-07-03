using EOP.Domain.Microsoft.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Microsoft.Entities;

public class MicrosoftTenantRegistration : TenantEntity
{
    private MicrosoftTenantRegistration() { }

    public string MicrosoftTenantId { get; private set; } = string.Empty;
    public string ClientId { get; private set; } = string.Empty;
    public string EncryptedClientSecret { get; private set; } = string.Empty;
    public string RedirectUri { get; private set; } = string.Empty;
    public string GraphScopes { get; private set; } = string.Empty;
    public bool IsEnabled { get; private set; }
    public bool TeamsEnabled { get; private set; }
    public bool OutlookEnabled { get; private set; }
    public bool ExchangeEnabled { get; private set; }
    public bool SharePointEnabled { get; private set; }
    public bool OneDriveEnabled { get; private set; }
    public string? SharePointSiteUrl { get; private set; }
    public string? OneDriveDriveId { get; private set; }
    public DateTimeOffset? LastHealthCheckAt { get; private set; }

    public static MicrosoftTenantRegistration Create(
        Guid tenantId,
        string microsoftTenantId,
        string clientId,
        string encryptedClientSecret,
        string redirectUri,
        string graphScopes,
        Guid createdById,
        DateTimeOffset createdAt)
    {
        if (string.IsNullOrWhiteSpace(microsoftTenantId) || string.IsNullOrWhiteSpace(clientId))
            throw new DomainException("Microsoft tenant id and client id are required.");

        var e = new MicrosoftTenantRegistration
        {
            Id = Guid.NewGuid(),
            MicrosoftTenantId = microsoftTenantId.Trim(),
            ClientId = clientId.Trim(),
            EncryptedClientSecret = encryptedClientSecret,
            RedirectUri = redirectUri.Trim(),
            GraphScopes = graphScopes.Trim(),
            IsEnabled = true,
            TeamsEnabled = true,
            OutlookEnabled = true,
            ExchangeEnabled = true,
            SharePointEnabled = true,
            OneDriveEnabled = true
        };
        e.AssignTenant(tenantId);
        e.MarkAsCreated(createdById, createdAt);
        return e;
    }

    public void Update(
        string redirectUri,
        string graphScopes,
        bool isEnabled,
        bool teamsEnabled,
        bool outlookEnabled,
        bool exchangeEnabled,
        bool sharePointEnabled,
        bool oneDriveEnabled,
        string? sharePointSiteUrl,
        string? oneDriveDriveId,
        Guid updatedById,
        DateTimeOffset updatedAt)
    {
        RedirectUri = redirectUri.Trim();
        GraphScopes = graphScopes.Trim();
        IsEnabled = isEnabled;
        TeamsEnabled = teamsEnabled;
        OutlookEnabled = outlookEnabled;
        ExchangeEnabled = exchangeEnabled;
        SharePointEnabled = sharePointEnabled;
        OneDriveEnabled = oneDriveEnabled;
        SharePointSiteUrl = sharePointSiteUrl?.Trim();
        OneDriveDriveId = oneDriveDriveId?.Trim();
        MarkAsUpdated(updatedById, updatedAt);
    }

    public void UpdateClientSecret(string encryptedClientSecret, Guid updatedById, DateTimeOffset updatedAt)
    {
        EncryptedClientSecret = encryptedClientSecret;
        MarkAsUpdated(updatedById, updatedAt);
    }

    public void RecordHealthCheck(DateTimeOffset checkedAt) => LastHealthCheckAt = checkedAt;
}

public class MicrosoftUserConnection : TenantEntity
{
    private MicrosoftUserConnection() { }

    public Guid UserId { get; private set; }
    public string MicrosoftUserId { get; private set; } = string.Empty;
    public string MicrosoftUserPrincipalName { get; private set; } = string.Empty;
    public string EncryptedAccessToken { get; private set; } = string.Empty;
    public string EncryptedRefreshToken { get; private set; } = string.Empty;
    public DateTimeOffset AccessTokenExpiresAt { get; private set; }
    public MicrosoftConnectionStatus Status { get; private set; }
    public bool IsDefault { get; private set; }
    public string? Scopes { get; private set; }
    public string? LastError { get; private set; }
    public DateTimeOffset? ConnectedAt { get; private set; }
    public DateTimeOffset? DisconnectedAt { get; private set; }

    public static MicrosoftUserConnection Create(
        Guid tenantId,
        Guid userId,
        string microsoftUserId,
        string upn,
        string encryptedAccessToken,
        string encryptedRefreshToken,
        DateTimeOffset accessTokenExpiresAt,
        string? scopes,
        bool isDefault,
        Guid createdById,
        DateTimeOffset createdAt)
    {
        var e = new MicrosoftUserConnection
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            MicrosoftUserId = microsoftUserId.Trim(),
            MicrosoftUserPrincipalName = upn.Trim(),
            EncryptedAccessToken = encryptedAccessToken,
            EncryptedRefreshToken = encryptedRefreshToken,
            AccessTokenExpiresAt = accessTokenExpiresAt,
            Status = MicrosoftConnectionStatus.Connected,
            IsDefault = isDefault,
            Scopes = scopes?.Trim(),
            ConnectedAt = createdAt
        };
        e.AssignTenant(tenantId);
        e.MarkAsCreated(createdById, createdAt);
        return e;
    }

    public void UpdateTokens(
        string encryptedAccessToken,
        string encryptedRefreshToken,
        DateTimeOffset accessTokenExpiresAt,
        Guid updatedById,
        DateTimeOffset updatedAt)
    {
        EncryptedAccessToken = encryptedAccessToken;
        EncryptedRefreshToken = encryptedRefreshToken;
        AccessTokenExpiresAt = accessTokenExpiresAt;
        Status = MicrosoftConnectionStatus.Connected;
        LastError = null;
        MarkAsUpdated(updatedById, updatedAt);
    }

    public void MarkExpired(string? error, Guid updatedById, DateTimeOffset updatedAt)
    {
        Status = MicrosoftConnectionStatus.Expired;
        LastError = error?.Trim();
        MarkAsUpdated(updatedById, updatedAt);
    }

    public void MarkError(string error, Guid updatedById, DateTimeOffset updatedAt)
    {
        Status = MicrosoftConnectionStatus.Error;
        LastError = error.Trim();
        MarkAsUpdated(updatedById, updatedAt);
    }

    public void Disconnect(Guid updatedById, DateTimeOffset updatedAt)
    {
        Status = MicrosoftConnectionStatus.Disconnected;
        EncryptedAccessToken = string.Empty;
        EncryptedRefreshToken = string.Empty;
        DisconnectedAt = updatedAt;
        IsDefault = false;
        MarkAsUpdated(updatedById, updatedAt);
    }

    public void SetDefault(bool isDefault, Guid updatedById, DateTimeOffset updatedAt)
    {
        IsDefault = isDefault;
        MarkAsUpdated(updatedById, updatedAt);
    }
}

public class MicrosoftSyncJob : TenantEntity
{
    private MicrosoftSyncJob() { }

    public MicrosoftProviderKind Provider { get; private set; }
    public MicrosoftSyncType SyncType { get; private set; }
    public MicrosoftSyncStatus Status { get; private set; }
    public Guid? BackgroundJobExecutionId { get; private set; }
    public string? PayloadJson { get; private set; }
    public string? ResultJson { get; private set; }
    public string? ErrorMessage { get; private set; }
    public DateTimeOffset? StartedAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }
    public int ItemsProcessed { get; private set; }
    public int ItemsFailed { get; private set; }

    public static MicrosoftSyncJob Create(
        Guid tenantId,
        MicrosoftProviderKind provider,
        MicrosoftSyncType syncType,
        Guid createdById,
        DateTimeOffset createdAt,
        string? payloadJson = null,
        Guid? backgroundJobExecutionId = null)
    {
        var e = new MicrosoftSyncJob
        {
            Id = Guid.NewGuid(),
            Provider = provider,
            SyncType = syncType,
            Status = MicrosoftSyncStatus.Pending,
            PayloadJson = payloadJson,
            BackgroundJobExecutionId = backgroundJobExecutionId
        };
        e.AssignTenant(tenantId);
        e.MarkAsCreated(createdById, createdAt);
        return e;
    }

    public void MarkRunning(DateTimeOffset startedAt)
    {
        Status = MicrosoftSyncStatus.Running;
        StartedAt = startedAt;
    }

    public void MarkCompleted(DateTimeOffset completedAt, int processed, int failed, string? resultJson)
    {
        Status = MicrosoftSyncStatus.Completed;
        CompletedAt = completedAt;
        ItemsProcessed = processed;
        ItemsFailed = failed;
        ResultJson = resultJson;
    }

    public void MarkFailed(DateTimeOffset completedAt, string error)
    {
        Status = MicrosoftSyncStatus.Failed;
        CompletedAt = completedAt;
        ErrorMessage = error.Trim();
    }
}

public class MicrosoftApiCallLog : TenantEntity
{
    private MicrosoftApiCallLog() { }

    public MicrosoftProviderKind Provider { get; private set; }
    public string Operation { get; private set; } = string.Empty;
    public MicrosoftApiCallStatus Status { get; private set; }
    public int HttpStatusCode { get; private set; }
    public int DurationMs { get; private set; }
    public string? ErrorMessage { get; private set; }
    public Guid? UserId { get; private set; }
    public DateTimeOffset CalledAt { get; private set; }

    public static MicrosoftApiCallLog Create(
        Guid tenantId,
        MicrosoftProviderKind provider,
        string operation,
        MicrosoftApiCallStatus status,
        int httpStatusCode,
        int durationMs,
        DateTimeOffset calledAt,
        Guid? userId = null,
        string? errorMessage = null)
    {
        var e = new MicrosoftApiCallLog
        {
            Id = Guid.NewGuid(),
            Provider = provider,
            Operation = operation.Trim(),
            Status = status,
            HttpStatusCode = httpStatusCode,
            DurationMs = durationMs,
            UserId = userId,
            ErrorMessage = errorMessage?.Trim(),
            CalledAt = calledAt
        };
        e.AssignTenant(tenantId);
        e.MarkAsCreated(userId ?? Guid.Empty, calledAt);
        return e;
    }
}

public class MicrosoftProviderHealthRecord : TenantEntity
{
    private MicrosoftProviderHealthRecord() { }

    public MicrosoftProviderKind Provider { get; private set; }
    public MicrosoftProviderHealthStatus Status { get; private set; }
    public string? Message { get; private set; }
    public DateTimeOffset CheckedAt { get; private set; }
    public int FailedCallsLastHour { get; private set; }
    public DateTimeOffset? TokenExpiresAt { get; private set; }
    public DateTimeOffset? LastSyncAt { get; private set; }

    public static MicrosoftProviderHealthRecord Create(
        Guid tenantId,
        MicrosoftProviderKind provider,
        MicrosoftProviderHealthStatus status,
        DateTimeOffset checkedAt,
        string? message = null,
        int failedCallsLastHour = 0,
        DateTimeOffset? tokenExpiresAt = null,
        DateTimeOffset? lastSyncAt = null)
    {
        var e = new MicrosoftProviderHealthRecord
        {
            Id = Guid.NewGuid(),
            Provider = provider,
            Status = status,
            Message = message?.Trim(),
            CheckedAt = checkedAt,
            FailedCallsLastHour = failedCallsLastHour,
            TokenExpiresAt = tokenExpiresAt,
            LastSyncAt = lastSyncAt
        };
        e.AssignTenant(tenantId);
        e.MarkAsCreated(Guid.Empty, checkedAt);
        return e;
    }

    public void Update(
        MicrosoftProviderHealthStatus status,
        DateTimeOffset checkedAt,
        string? message,
        int failedCallsLastHour,
        DateTimeOffset? tokenExpiresAt,
        DateTimeOffset? lastSyncAt)
    {
        Status = status;
        CheckedAt = checkedAt;
        Message = message?.Trim();
        FailedCallsLastHour = failedCallsLastHour;
        TokenExpiresAt = tokenExpiresAt;
        LastSyncAt = lastSyncAt;
        MarkAsUpdated(Guid.Empty, checkedAt);
    }
}

public class MicrosoftOutlookEventLink : TenantEntity
{
    private MicrosoftOutlookEventLink() { }

    public Guid MeetingId { get; private set; }
    public string OutlookEventId { get; private set; } = string.Empty;
    public string? OutlookCalendarId { get; private set; }
    public DateTimeOffset? LastSyncedAt { get; private set; }

    public static MicrosoftOutlookEventLink Create(
        Guid tenantId, Guid meetingId, string outlookEventId, Guid createdById, DateTimeOffset createdAt,
        string? outlookCalendarId = null)
    {
        var e = new MicrosoftOutlookEventLink
        {
            Id = Guid.NewGuid(),
            MeetingId = meetingId,
            OutlookEventId = outlookEventId.Trim(),
            OutlookCalendarId = outlookCalendarId?.Trim(),
            LastSyncedAt = createdAt
        };
        e.AssignTenant(tenantId);
        e.MarkAsCreated(createdById, createdAt);
        return e;
    }

    public void UpdateSync(DateTimeOffset syncedAt, Guid updatedById)
    {
        LastSyncedAt = syncedAt;
        MarkAsUpdated(updatedById, syncedAt);
    }
}

public class MicrosoftSharePointItemLink : TenantEntity
{
    private MicrosoftSharePointItemLink() { }

    public Guid StoredFileId { get; private set; }
    public string SharePointItemId { get; private set; } = string.Empty;
    public string? SharePointDriveId { get; private set; }
    public string? SharePointSiteId { get; private set; }
    public DateTimeOffset? LastSyncedAt { get; private set; }

    public static MicrosoftSharePointItemLink Create(
        Guid tenantId, Guid storedFileId, string sharePointItemId, Guid createdById, DateTimeOffset createdAt,
        string? driveId = null, string? siteId = null)
    {
        var e = new MicrosoftSharePointItemLink
        {
            Id = Guid.NewGuid(),
            StoredFileId = storedFileId,
            SharePointItemId = sharePointItemId.Trim(),
            SharePointDriveId = driveId?.Trim(),
            SharePointSiteId = siteId?.Trim(),
            LastSyncedAt = createdAt
        };
        e.AssignTenant(tenantId);
        e.MarkAsCreated(createdById, createdAt);
        return e;
    }

    public void UpdateSync(DateTimeOffset syncedAt, Guid updatedById)
    {
        LastSyncedAt = syncedAt;
        MarkAsUpdated(updatedById, syncedAt);
    }
}

public class MicrosoftOneDriveFolderLink : TenantEntity
{
    private MicrosoftOneDriveFolderLink() { }

    public Guid? EopFolderId { get; private set; }
    public string OneDriveItemId { get; private set; } = string.Empty;
    public string? OneDriveDriveId { get; private set; }
    public string Path { get; private set; } = string.Empty;
    public DateTimeOffset? LastSyncedAt { get; private set; }

    public static MicrosoftOneDriveFolderLink Create(
        Guid tenantId, Guid? eopFolderId, string oneDriveItemId, string path, Guid createdById, DateTimeOffset createdAt,
        string? driveId = null)
    {
        var e = new MicrosoftOneDriveFolderLink
        {
            Id = Guid.NewGuid(),
            EopFolderId = eopFolderId,
            OneDriveItemId = oneDriveItemId.Trim(),
            OneDriveDriveId = driveId?.Trim(),
            Path = path.Trim(),
            LastSyncedAt = createdAt
        };
        e.AssignTenant(tenantId);
        e.MarkAsCreated(createdById, createdAt);
        return e;
    }
}

public class MicrosoftMailQueueItem : TenantEntity
{
    private MicrosoftMailQueueItem() { }

    public string ToAddress { get; private set; } = string.Empty;
    public string? CcAddresses { get; private set; }
    public string Subject { get; private set; } = string.Empty;
    public string BodyHtml { get; private set; } = string.Empty;
    public string? TemplateCode { get; private set; }
    public string? AttachmentJson { get; private set; }
    public MicrosoftMailQueueStatus Status { get; private set; }
    public int RetryCount { get; private set; }
    public string? ErrorMessage { get; private set; }
    public DateTimeOffset? SentAt { get; private set; }
    public Guid? SenderUserId { get; private set; }

    public static MicrosoftMailQueueItem Create(
        Guid tenantId,
        string toAddress,
        string subject,
        string bodyHtml,
        Guid createdById,
        DateTimeOffset createdAt,
        string? ccAddresses = null,
        string? templateCode = null,
        string? attachmentJson = null,
        Guid? senderUserId = null)
    {
        var e = new MicrosoftMailQueueItem
        {
            Id = Guid.NewGuid(),
            ToAddress = toAddress.Trim(),
            CcAddresses = ccAddresses?.Trim(),
            Subject = subject.Trim(),
            BodyHtml = bodyHtml,
            TemplateCode = templateCode?.Trim(),
            AttachmentJson = attachmentJson,
            Status = MicrosoftMailQueueStatus.Pending,
            SenderUserId = senderUserId
        };
        e.AssignTenant(tenantId);
        e.MarkAsCreated(createdById, createdAt);
        return e;
    }

    public void MarkSending() => Status = MicrosoftMailQueueStatus.Sending;

    public void MarkSent(DateTimeOffset sentAt)
    {
        Status = MicrosoftMailQueueStatus.Sent;
        SentAt = sentAt;
    }

    public void MarkFailed(string error)
    {
        Status = MicrosoftMailQueueStatus.Failed;
        ErrorMessage = error.Trim();
        RetryCount++;
    }
}
