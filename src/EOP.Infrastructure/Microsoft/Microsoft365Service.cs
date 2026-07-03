using System.Diagnostics;
using System.Text.Json;
using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Application.Microsoft;
using EOP.Application.Microsoft.Models;
using EOP.BuildingBlocks.Authorization;
using EOP.BuildingBlocks.BackgroundJobs;
using EOP.BuildingBlocks.Context;
using EOP.BuildingBlocks.Microsoft;
using EOP.BuildingBlocks.Persistence;
using EOP.BuildingBlocks.Time;
using EOP.Domain.Meetings.Entities;
using EOP.Domain.Microsoft.Entities;
using EOP.Domain.Microsoft.Enums;
using EOP.Infrastructure.Administration;
using EOP.Infrastructure.BackgroundJobs;
using EOP.Infrastructure.Microsoft.Providers;
using EOP.Infrastructure.Persistence;
using EOP.SharedKernel.Results;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace EOP.Infrastructure.Microsoft;

internal sealed class Microsoft365Service : IMicrosoft365Service
{
    private readonly ApplicationDbContext _db;
    private readonly IUnitOfWork _uow;
    private readonly ITenantContext _tenant;
    private readonly ICurrentUserContext _user;
    private readonly IDateTimeProvider _clock;
    private readonly IMicrosoftGraphProvider _graph;
    private readonly ITeamsProvider _teams;
    private readonly IOutlookProvider _outlook;
    private readonly IExchangeProvider _exchange;
    private readonly ISharePointProvider _sharePoint;
    private readonly IOneDriveProvider _oneDrive;
    private readonly IMicrosoftTokenEncryptionService _encryption;
    private readonly IMicrosoftTokenCache _tokenCache;
    private readonly MicrosoftBackgroundJobDispatcher _jobDispatcher;
    private readonly Microsoft365Options _options;
    private readonly IPermissionService _permissionService;

    public Microsoft365Service(
        ApplicationDbContext db,
        IUnitOfWork uow,
        ITenantContext tenant,
        ICurrentUserContext user,
        IDateTimeProvider clock,
        IMicrosoftGraphProvider graph,
        ITeamsProvider teams,
        IOutlookProvider outlook,
        IExchangeProvider exchange,
        ISharePointProvider sharePoint,
        IOneDriveProvider oneDrive,
        IMicrosoftTokenEncryptionService encryption,
        IMicrosoftTokenCache tokenCache,
        MicrosoftBackgroundJobDispatcher jobDispatcher,
        IOptions<Microsoft365Options> options,
        IPermissionService permissionService)
    {
        _db = db;
        _uow = uow;
        _tenant = tenant;
        _user = user;
        _clock = clock;
        _graph = graph;
        _teams = teams;
        _outlook = outlook;
        _exchange = exchange;
        _sharePoint = sharePoint;
        _oneDrive = oneDrive;
        _encryption = encryption;
        _tokenCache = tokenCache;
        _jobDispatcher = jobDispatcher;
        _options = options.Value;
        _permissionService = permissionService;
    }

    // Configuration

    public async Task<Result<MicrosoftTenantConfigDto>> GetTenantConfigAsync(CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out _))
            return TenantFailure<MicrosoftTenantConfigDto>();
        if (!await HasReadAccessAsync(ct))
            return AccessDenied<MicrosoftTenantConfigDto>();

        var reg = await _db.MicrosoftTenantRegistrations.AsNoTracking()
            .FirstOrDefaultAsync(r => r.TenantId == tenantId, ct);
        if (reg is null)
            return Result.Success(new MicrosoftTenantConfigDto(
                Guid.Empty, string.Empty, string.Empty, string.Empty, string.Empty,
                false, false, false, false, false, false, null, null, false, null));

        return Result.Success(MapConfig(reg));
    }

    public async Task<Result<Guid>> UpsertTenantConfigAsync(UpsertMicrosoftTenantConfigRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure<Guid>();
        if (!await HasManageAccessAsync(ct))
            return ManageAccessDenied<Guid>();

        var now = _clock.UtcNow;
        var reg = await _db.MicrosoftTenantRegistrations.FirstOrDefaultAsync(r => r.TenantId == tenantId, ct);
        if (reg is null)
        {
            var secret = string.IsNullOrWhiteSpace(request.ClientSecret)
                ? string.Empty
                : _encryption.Encrypt(request.ClientSecret);
            reg = MicrosoftTenantRegistration.Create(
                tenantId, request.MicrosoftTenantId, request.ClientId, secret,
                request.RedirectUri, request.GraphScopes, userId, now);
            _db.MicrosoftTenantRegistrations.Add(reg);
        }
        else
        {
            reg.Update(request.RedirectUri, request.GraphScopes, request.IsEnabled,
                request.TeamsEnabled, request.OutlookEnabled, request.ExchangeEnabled,
                request.SharePointEnabled, request.OneDriveEnabled,
                request.SharePointSiteUrl, request.OneDriveDriveId, userId, now);
            if (!string.IsNullOrWhiteSpace(request.ClientSecret))
                reg.UpdateClientSecret(_encryption.Encrypt(request.ClientSecret), userId, now);
        }

        await _tokenCache.InvalidateApplicationTokenAsync(tenantId, ct);
        await _uow.SaveChangesAsync(ct);
        return Result.Success(reg.Id);
    }

    // OAuth

    public async Task<Result<MicrosoftAuthorizationUrlDto>> GetAuthorizationUrlAsync(CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure<MicrosoftAuthorizationUrlDto>();
        if (!await HasConnectAccessAsync(ct))
            return ConnectAccessDenied<MicrosoftAuthorizationUrlDto>();

        var reg = await RequireConfigAsync(tenantId, ct);
        if (reg.IsFailure) return Result.Failure<MicrosoftAuthorizationUrlDto>(reg.Error);

        var nonce = Guid.NewGuid().ToString("N");
        await _tokenCache.StoreOAuthStateAsync(nonce, tenantId, userId, ct);
        var state = $"{nonce}|{tenantId:N}|{userId:N}";
        var scopes = reg.Value.GraphScopes;
        var url =
            $"{_options.Authority}/common/oauth2/v2.0/authorize" +
            $"?client_id={Uri.EscapeDataString(reg.Value.ClientId)}" +
            $"&response_type=code&redirect_uri={Uri.EscapeDataString(reg.Value.RedirectUri)}" +
            $"&response_mode=query&scope={Uri.EscapeDataString(scopes)}" +
            $"&state={Uri.EscapeDataString(state)}";

        return Result.Success(new MicrosoftAuthorizationUrlDto(url, state));
    }

    public async Task<Result<MicrosoftUserConnectionDto>> CompleteConnectionAsync(
        MicrosoftConnectCallbackRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure<MicrosoftUserConnectionDto>();

        var reg = await RequireConfigAsync(tenantId, ct);
        if (reg.IsFailure) return Result.Failure<MicrosoftUserConnectionDto>(reg.Error);

        if (!TryParseOAuthState(request.State, out var nonce, out var stateTenantId, out var stateUserId)
            || stateTenantId != tenantId
            || stateUserId != userId
            || !await _tokenCache.TryConsumeOAuthStateAsync(nonce, tenantId, userId, ct))
        {
            return Result.Failure<MicrosoftUserConnectionDto>(
                Error.Validation("Microsoft.InvalidOAuthState", "OAuth state is invalid or expired."));
        }

        try
        {
            var credentials = new MicrosoftClientCredentialsRequest(
                reg.Value.MicrosoftTenantId, reg.Value.ClientId, DecryptSecret(reg.Value),
                reg.Value.GraphScopes.Split(' ', StringSplitOptions.RemoveEmptyEntries));
            var token = await _graph.ExchangeAuthorizationCodeWithCredentialsAsync(
                credentials,
                new MicrosoftTokenExchangeRequest(request.Code, reg.Value.RedirectUri, request.State),
                ct);

            var msUserId = await _graph.GetUserProfileAsync(token.AccessToken, ct);
            var now = _clock.UtcNow;
            var existing = await _db.MicrosoftUserConnections
                .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.UserId == userId && c.MicrosoftUserId == msUserId, ct);

            if (existing is null)
            {
                var hasDefault = await _db.MicrosoftUserConnections.AnyAsync(
                    c => c.TenantId == tenantId && c.UserId == userId && c.IsDefault && c.Status == MicrosoftConnectionStatus.Connected, ct);
                existing = MicrosoftUserConnection.Create(
                    tenantId, userId, msUserId, msUserId,
                    _encryption.Encrypt(token.AccessToken),
                    _encryption.Encrypt(token.RefreshToken ?? string.Empty),
                    token.ExpiresAt, token.Scopes, !hasDefault, userId, now);
                _db.MicrosoftUserConnections.Add(existing);
            }
            else
            {
                existing.UpdateTokens(
                    _encryption.Encrypt(token.AccessToken),
                    _encryption.Encrypt(token.RefreshToken ?? string.Empty),
                    token.ExpiresAt, userId, now);
            }

            await _uow.SaveChangesAsync(ct);
            return Result.Success(MapConnection(existing));
        }
        catch (Exception ex)
        {
            return Result.Failure<MicrosoftUserConnectionDto>(Error.Validation("Microsoft.OAuthFailed", ex.Message));
        }
    }

    public async Task<Result> DisconnectAsync(Guid connectionId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure();
        var conn = await _db.MicrosoftUserConnections.FirstOrDefaultAsync(
            c => c.TenantId == tenantId && c.Id == connectionId && c.UserId == userId, ct);
        if (conn is null)
            return Result.Failure(Error.NotFound("Microsoft.ConnectionNotFound", "Connection not found."));
        conn.Disconnect(userId, _clock.UtcNow);
        await _uow.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<MicrosoftUserConnectionDto>> RefreshConnectionAsync(Guid connectionId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure<MicrosoftUserConnectionDto>();
        var conn = await _db.MicrosoftUserConnections.FirstOrDefaultAsync(
            c => c.TenantId == tenantId && c.Id == connectionId && c.UserId == userId, ct);
        if (conn is null)
            return Result.Failure<MicrosoftUserConnectionDto>(Error.NotFound("Microsoft.ConnectionNotFound", "Connection not found."));

        var reg = await RequireConfigAsync(tenantId, ct);
        if (reg.IsFailure) return Result.Failure<MicrosoftUserConnectionDto>(reg.Error);

        try
        {
            var credentials = new MicrosoftClientCredentialsRequest(
                reg.Value.MicrosoftTenantId, reg.Value.ClientId, DecryptSecret(reg.Value),
                reg.Value.GraphScopes.Split(' ', StringSplitOptions.RemoveEmptyEntries));
            var refreshToken = _encryption.Decrypt(conn.EncryptedRefreshToken);
            var token = await _graph.RefreshTokenWithCredentialsAsync(credentials, refreshToken, ct);
            conn.UpdateTokens(
                _encryption.Encrypt(token.AccessToken),
                _encryption.Encrypt(token.RefreshToken ?? refreshToken),
                token.ExpiresAt, userId, _clock.UtcNow);
            await _uow.SaveChangesAsync(ct);
            return Result.Success(MapConnection(conn));
        }
        catch (Exception ex)
        {
            conn.MarkError(ex.Message, userId, _clock.UtcNow);
            await _uow.SaveChangesAsync(ct);
            return Result.Failure<MicrosoftUserConnectionDto>(Error.Validation("Microsoft.RefreshFailed", ex.Message));
        }
    }

    public async Task<Result<IReadOnlyList<MicrosoftUserConnectionDto>>> GetMyConnectionsAsync(CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure<IReadOnlyList<MicrosoftUserConnectionDto>>();
        var items = await _db.MicrosoftUserConnections.AsNoTracking()
            .Where(c => c.TenantId == tenantId && c.UserId == userId && c.Status != MicrosoftConnectionStatus.Disconnected)
            .OrderByDescending(c => c.IsDefault)
            .ToListAsync(ct);
        return Result.Success<IReadOnlyList<MicrosoftUserConnectionDto>>(items.Select(MapConnection).ToList());
    }

    public async Task<Result> SetDefaultConnectionAsync(Guid connectionId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure();
        var connections = await _db.MicrosoftUserConnections
            .Where(c => c.TenantId == tenantId && c.UserId == userId && c.Status == MicrosoftConnectionStatus.Connected)
            .ToListAsync(ct);
        var target = connections.FirstOrDefault(c => c.Id == connectionId);
        if (target is null)
            return Result.Failure(Error.NotFound("Microsoft.ConnectionNotFound", "Connection not found."));
        foreach (var c in connections)
            c.SetDefault(c.Id == connectionId, userId, _clock.UtcNow);
        await _uow.SaveChangesAsync(ct);
        return Result.Success();
    }

    // Sync

    public async Task<Result<Guid>> TriggerSyncAsync(TriggerMicrosoftSyncRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure<Guid>();
        if (!await HasSyncAccessAsync(ct))
            return SyncAccessDenied<Guid>();

        var now = _clock.UtcNow;
        var job = MicrosoftSyncJob.Create(tenantId, request.Provider, request.SyncType, userId, now, request.PayloadJson);
        _db.MicrosoftSyncJobs.Add(job);
        await _uow.SaveChangesAsync(ct);
        await _jobDispatcher.EnqueueSyncJobAsync(job.TenantId, job.Id, job.CreatedById, ct);
        return Result.Success(job.Id);
    }

    private async Task EnqueueMailJobAsync(Guid mailId, CancellationToken ct)
    {
        var item = await _db.MicrosoftMailQueueItems.FirstAsync(m => m.Id == mailId, ct);
        await _jobDispatcher.EnqueueMailJobAsync(item.TenantId, mailId, item.CreatedById, ct);
    }

    public async Task<Result<PaginatedList<MicrosoftSyncJobDto>>> SearchSyncJobsAsync(
        PaginationRequest pagination, MicrosoftSyncSearchFilter filter, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out _))
            return TenantFailure<PaginatedList<MicrosoftSyncJobDto>>();
        if (!await HasReadAccessAsync(ct))
            return AccessDenied<PaginatedList<MicrosoftSyncJobDto>>();

        var query = _db.MicrosoftSyncJobs.AsNoTracking().Where(j => j.TenantId == tenantId);
        if (filter.Provider.HasValue) query = query.Where(j => j.Provider == filter.Provider);
        if (filter.Status.HasValue) query = query.Where(j => j.Status == filter.Status);
        if (filter.From.HasValue) query = query.Where(j => j.CreatedAt >= filter.From);
        if (filter.To.HasValue) query = query.Where(j => j.CreatedAt <= filter.To);

        var pageNumber = pagination.NormalizedPageNumber;
        var pageSize = pagination.NormalizedPageSize;
        var totalCount = await query.CountAsync(ct);
        var jobs = await query.OrderByDescending(j => j.CreatedAt)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        var items = jobs.Select(MapSyncJob).ToList();
        return Result.Success(new PaginatedList<MicrosoftSyncJobDto>(items, totalCount, pageNumber, pageSize));
    }

    public async Task<Result> ProcessSyncJobAsync(Guid syncJobId, CancellationToken ct = default)
    {
        var job = await _db.MicrosoftSyncJobs.FirstOrDefaultAsync(j => j.Id == syncJobId, ct);
        if (job is null) return Result.Failure(Error.NotFound("Microsoft.SyncNotFound", "Sync job not found."));

        var now = _clock.UtcNow;
        job.MarkRunning(now);
        await _uow.SaveChangesAsync(ct);

        try
        {
            var token = await ResolveAccessTokenAsync(job.TenantId, null, ct);
            if (token is null)
                throw new InvalidOperationException("No valid Microsoft token available.");

            var processed = 0;
            var failed = 0;
            switch (job.Provider)
            {
                case MicrosoftProviderKind.SharePoint:
                    var spResult = await _sharePoint.SyncFolderAsync(
                        new SharePointSyncRequest(string.Empty, string.Empty, null, job.SyncType == MicrosoftSyncType.Incremental),
                        token, ct);
                    processed = spResult.ItemsProcessed;
                    failed = spResult.ItemsFailed;
                    break;
                case MicrosoftProviderKind.OneDrive:
                    var odResult = await _oneDrive.SyncFolderAsync(
                        new OneDriveSyncRequest(string.Empty, null, job.SyncType == MicrosoftSyncType.Incremental),
                        token, ct);
                    processed = odResult.ItemsProcessed;
                    failed = odResult.ItemsFailed;
                    break;
                case MicrosoftProviderKind.Outlook:
                    processed = await _db.MicrosoftOutlookEventLinks.CountAsync(l => l.TenantId == job.TenantId, ct);
                    break;
                default:
                    processed = 1;
                    break;
            }

            job.MarkCompleted(now, processed, failed, JsonSerializer.Serialize(new { job.Provider, job.SyncType }));
            await LogApiCallAsync(job.TenantId, job.Provider, "sync", MicrosoftApiCallStatus.Success, 200, 0, null, ct);
        }
        catch (Exception ex)
        {
            job.MarkFailed(now, ex.Message);
            await LogApiCallAsync(job.TenantId, job.Provider, "sync", MicrosoftApiCallStatus.Failed, 500, 0, ex.Message, ct);
        }

        await _uow.SaveChangesAsync(ct);
        return Result.Success();
    }

    // Monitoring

    public async Task<Result<PaginatedList<MicrosoftApiCallLogDto>>> SearchApiLogsAsync(
        PaginationRequest pagination, MicrosoftApiLogSearchFilter filter, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out _))
            return TenantFailure<PaginatedList<MicrosoftApiCallLogDto>>();
        if (!await HasAdminAccessAsync(ct))
            return AdminAccessDenied<PaginatedList<MicrosoftApiCallLogDto>>();

        var query = _db.MicrosoftApiCallLogs.AsNoTracking().Where(l => l.TenantId == tenantId);
        if (filter.Provider.HasValue) query = query.Where(l => l.Provider == filter.Provider);
        if (filter.Status.HasValue) query = query.Where(l => l.Status == filter.Status);
        if (filter.From.HasValue) query = query.Where(l => l.CalledAt >= filter.From);
        if (filter.To.HasValue) query = query.Where(l => l.CalledAt <= filter.To);

        return Result.Success(await query.OrderByDescending(l => l.CalledAt)
            .Select(l => new MicrosoftApiCallLogDto(l.Id, l.Provider, l.Operation, l.Status, l.HttpStatusCode, l.DurationMs, l.ErrorMessage, l.CalledAt))
            .ToPaginatedListAsync(pagination, ct));
    }

    public async Task<Result<IReadOnlyList<MicrosoftProviderHealthDto>>> GetProviderHealthAsync(CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out _))
            return TenantFailure<IReadOnlyList<MicrosoftProviderHealthDto>>();
        if (!await HasReadAccessAsync(ct))
            return AccessDenied<IReadOnlyList<MicrosoftProviderHealthDto>>();

        var records = await _db.MicrosoftProviderHealthRecords.AsNoTracking()
            .Where(h => h.TenantId == tenantId)
            .OrderBy(h => h.Provider)
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<MicrosoftProviderHealthDto>>(records.Select(MapHealth).ToList());
    }

    public async Task<Result> RefreshProviderHealthAsync(CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out _))
            return TenantFailure();
        if (!await HasAdminAccessAsync(ct))
            return AdminAccessDenied();

        var now = _clock.UtcNow;
        var reg = await _db.MicrosoftTenantRegistrations.FirstOrDefaultAsync(r => r.TenantId == tenantId, ct);
        foreach (MicrosoftProviderKind provider in Enum.GetValues<MicrosoftProviderKind>())
        {
            var status = MicrosoftProviderHealthStatus.Unknown;
            string? message = null;
            DateTimeOffset? tokenExpiry = null;

            if (reg is { IsEnabled: true })
            {
                try
                {
                    var token = await GetApplicationTokenAsync(reg, ct);
                    var health = await _graph.CheckHealthAsync(MicrosoftGraphAuthMode.Application, token.AccessToken, ct);
                    status = health.IsHealthy ? MicrosoftProviderHealthStatus.Healthy : MicrosoftProviderHealthStatus.Unhealthy;
                    message = health.Message;
                    tokenExpiry = token.ExpiresAt;
                }
                catch (Exception ex)
                {
                    status = MicrosoftProviderHealthStatus.Unhealthy;
                    message = ex.Message;
                }
            }

            var failedLastHour = await _db.MicrosoftApiCallLogs.CountAsync(
                l => l.TenantId == tenantId && l.Provider == provider && l.Status == MicrosoftApiCallStatus.Failed
                     && l.CalledAt >= now.AddHours(-1), ct);
            var lastSync = await _db.MicrosoftSyncJobs.Where(j => j.TenantId == tenantId && j.Provider == provider)
                .OrderByDescending(j => j.CompletedAt).Select(j => j.CompletedAt).FirstOrDefaultAsync(ct);

            var existing = await _db.MicrosoftProviderHealthRecords
                .FirstOrDefaultAsync(h => h.TenantId == tenantId && h.Provider == provider, ct);
            if (existing is null)
            {
                _db.MicrosoftProviderHealthRecords.Add(MicrosoftProviderHealthRecord.Create(
                    tenantId, provider, status, now, message, failedLastHour, tokenExpiry, lastSync));
            }
            else
            {
                existing.Update(status, now, message, failedLastHour, tokenExpiry, lastSync);
            }
        }

        reg?.RecordHealthCheck(now);
        await _uow.SaveChangesAsync(ct);
        return Result.Success();
    }

    // Dashboard

    public async Task<Result<MicrosoftDashboardDto>> GetDashboardAsync(CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure<MicrosoftDashboardDto>();
        if (!await HasReadAccessAsync(ct))
            return AccessDenied<MicrosoftDashboardDto>();

        var now = _clock.UtcNow;
        var reg = await _db.MicrosoftTenantRegistrations.AsNoTracking().FirstOrDefaultAsync(r => r.TenantId == tenantId, ct);
        var connections = await _db.MicrosoftUserConnections.CountAsync(
            c => c.TenantId == tenantId && c.Status == MicrosoftConnectionStatus.Connected, ct);
        var pendingSync = await _db.MicrosoftSyncJobs.CountAsync(
            j => j.TenantId == tenantId && j.Status == MicrosoftSyncStatus.Pending, ct);
        var failedSync24h = await _db.MicrosoftSyncJobs.CountAsync(
            j => j.TenantId == tenantId && j.Status == MicrosoftSyncStatus.Failed && j.CompletedAt >= now.AddDays(-1), ct);
        var apiCalls24h = await _db.MicrosoftApiCallLogs.CountAsync(l => l.TenantId == tenantId && l.CalledAt >= now.AddDays(-1), ct);
        var failedApi24h = await _db.MicrosoftApiCallLogs.CountAsync(
            l => l.TenantId == tenantId && l.Status == MicrosoftApiCallStatus.Failed && l.CalledAt >= now.AddDays(-1), ct);
        var mailPending = await _db.MicrosoftMailQueueItems.LongCountAsync(
            m => m.TenantId == tenantId && m.Status == MicrosoftMailQueueStatus.Pending, ct);

        var health = await GetProviderHealthAsync(ct);
        var recentSync = await _db.MicrosoftSyncJobs.AsNoTracking()
            .Where(j => j.TenantId == tenantId).OrderByDescending(j => j.CreatedAt).Take(5)
            .Select(j => MapSyncJob(j)).ToListAsync(ct);
        var recentApi = await _db.MicrosoftApiCallLogs.AsNoTracking()
            .Where(l => l.TenantId == tenantId).OrderByDescending(l => l.CalledAt).Take(10)
            .Select(l => new MicrosoftApiCallLogDto(l.Id, l.Provider, l.Operation, l.Status, l.HttpStatusCode, l.DurationMs, l.ErrorMessage, l.CalledAt))
            .ToListAsync(ct);

        return Result.Success(new MicrosoftDashboardDto(
            reg is { IsEnabled: true },
            connections > 0,
            connections,
            pendingSync,
            failedSync24h,
            apiCalls24h,
            failedApi24h,
            mailPending,
            health.IsSuccess ? health.Value : [],
            recentSync,
            recentApi));
    }

    // Teams

    public async Task<Result> SendTeamsChatMessageAsync(SendTeamsChatMessageRequest request, CancellationToken ct = default)
    {
        return await ExecuteTeamsAsync("teams.chat.send", async token =>
        {
            await _teams.SendChatMessageAsync(
                new TeamsChatMessageRequest(request.ChatId, request.Content, request.MentionUserIds), token, ct);
        }, ct);
    }

    public async Task<Result> SendTeamsChannelMessageAsync(SendTeamsChannelMessageRequest request, CancellationToken ct = default)
    {
        return await ExecuteTeamsAsync("teams.channel.send", async token =>
        {
            await _teams.SendChannelMessageAsync(
                new TeamsChannelMessageRequest(request.TeamId, request.ChannelId, request.Content, request.MentionUserIds),
                token, ct);
        }, ct);
    }

    public async Task<Result> SendTeamsNotificationAsync(SendTeamsNotificationRequest request, CancellationToken ct = default)
    {
        return await ExecuteTeamsAsync("teams.notification", async token =>
        {
            await _teams.SendNotificationAsync(
                new TeamsNotificationRequest(request.TargetId, request.Message, request.NotificationType), token, ct);
        }, ct);
    }

    // Outlook

    public async Task<Result<string>> SyncMeetingToOutlookAsync(SyncMeetingToOutlookRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure<string>();
        if (!await HasSyncAccessAsync(ct))
            return SyncAccessDenied<string>();

        var meeting = await _db.Meetings.Include(m => m.Participants).AsNoTracking()
            .FirstOrDefaultAsync(m => m.TenantId == tenantId && m.Id == request.MeetingId, ct);
        if (meeting is null)
            return Result.Failure<string>(Error.NotFound("Meetings.NotFound", "Meeting not found."));

        var token = await ResolveAccessTokenAsync(tenantId, userId, ct);
        if (token is null)
            return Result.Failure<string>(Error.Validation("Microsoft.NotConnected", "Microsoft connection required."));

        var evtRequest = new OutlookCalendarEventRequest(
            meeting.Title,
            meeting.Description,
            meeting.StartAt,
            meeting.EndAt,
            meeting.TimeZone,
            meeting.OnlineMeetingUrl,
            meeting.Participants.Select(p => new OutlookEventParticipant(
                p.ExternalEmail ?? $"{p.UserId}@eop.local", p.ExternalName)).ToList(),
            meeting.Format == Domain.Meetings.Enums.MeetingFormat.Online);

        var link = await _db.MicrosoftOutlookEventLinks.FirstOrDefaultAsync(
            l => l.TenantId == tenantId && l.MeetingId == request.MeetingId, ct);
        OutlookEventResult result;
        if (link is null)
        {
            result = await _outlook.CreateEventAsync(evtRequest, token, ct);
            _db.MicrosoftOutlookEventLinks.Add(MicrosoftOutlookEventLink.Create(
                tenantId, request.MeetingId, result.EventId, userId, _clock.UtcNow));
        }
        else
        {
            result = await _outlook.UpdateEventAsync(link.OutlookEventId, evtRequest, token, ct);
            link.UpdateSync(_clock.UtcNow, userId);
        }

        await LogApiCallAsync(tenantId, MicrosoftProviderKind.Outlook, "meeting.sync", MicrosoftApiCallStatus.Success, 200, 0, null, ct);
        await _uow.SaveChangesAsync(ct);
        return Result.Success(result.EventId);
    }

    // Exchange

    public async Task<Result<Guid>> QueueMailAsync(QueueExchangeMailRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure<Guid>();
        if (!await HasManageAccessAsync(ct))
            return ManageAccessDenied<Guid>();

        var item = MicrosoftMailQueueItem.Create(
            tenantId, request.ToAddress, request.Subject, request.BodyHtml, userId, _clock.UtcNow,
            request.CcAddresses, request.TemplateCode, senderUserId: userId);
        _db.MicrosoftMailQueueItems.Add(item);
        await _uow.SaveChangesAsync(ct);
        await EnqueueMailJobAsync(item.Id, ct);
        return Result.Success(item.Id);
    }

    public async Task<Result<PaginatedList<MicrosoftMailQueueItemDto>>> SearchMailQueueAsync(
        PaginationRequest pagination, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out _))
            return TenantFailure<PaginatedList<MicrosoftMailQueueItemDto>>();
        if (!await HasAdminAccessAsync(ct))
            return AdminAccessDenied<PaginatedList<MicrosoftMailQueueItemDto>>();

        return Result.Success(await _db.MicrosoftMailQueueItems.AsNoTracking()
            .Where(m => m.TenantId == tenantId)
            .OrderByDescending(m => m.CreatedAt)
            .Select(m => new MicrosoftMailQueueItemDto(m.Id, m.ToAddress, m.Subject, m.Status, m.RetryCount, m.ErrorMessage, m.SentAt, m.CreatedAt))
            .ToPaginatedListAsync(pagination, ct));
    }

    public async Task<Result> ProcessMailQueueItemAsync(Guid mailQueueItemId, CancellationToken ct = default)
    {
        var item = await _db.MicrosoftMailQueueItems.FirstOrDefaultAsync(m => m.Id == mailQueueItemId, ct);
        if (item is null) return Result.Failure(Error.NotFound("Microsoft.MailNotFound", "Mail queue item not found."));

        item.MarkSending();
        await _uow.SaveChangesAsync(ct);

        var token = await ResolveAccessTokenAsync(item.TenantId, item.SenderUserId, ct);
        if (token is null)
        {
            item.MarkFailed("No Microsoft token available.");
            await _uow.SaveChangesAsync(ct);
            return Result.Failure(Error.Validation("Microsoft.NotConnected", "Microsoft connection required."));
        }

        var result = await _exchange.SendMailAsync(
            new ExchangeMailRequest(item.ToAddress, item.Subject, item.BodyHtml, item.CcAddresses), token, ct);
        if (result.Success)
        {
            item.MarkSent(_clock.UtcNow);
            await LogApiCallAsync(item.TenantId, MicrosoftProviderKind.Exchange, "mail.send", MicrosoftApiCallStatus.Success, 200, 0, null, ct);
        }
        else
        {
            item.MarkFailed(result.Error ?? "Send failed.");
            await LogApiCallAsync(item.TenantId, MicrosoftProviderKind.Exchange, "mail.send", MicrosoftApiCallStatus.Failed, 500, 0, result.Error, ct);
        }

        await _uow.SaveChangesAsync(ct);
        return result.Success ? Result.Success() : Result.Failure(Error.Validation("Microsoft.MailFailed", result.Error ?? "Send failed."));
    }

    public Task<Result<Guid>> TriggerSharePointSyncAsync(SharePointSyncTriggerRequest request, CancellationToken ct = default) =>
        TriggerSyncAsync(new TriggerMicrosoftSyncRequest(
            MicrosoftProviderKind.SharePoint,
            request.Incremental ? MicrosoftSyncType.Incremental : MicrosoftSyncType.Full,
            JsonSerializer.Serialize(request)), ct);

    public Task<Result<Guid>> TriggerOneDriveSyncAsync(OneDriveSyncTriggerRequest request, CancellationToken ct = default) =>
        TriggerSyncAsync(new TriggerMicrosoftSyncRequest(
            MicrosoftProviderKind.OneDrive,
            request.Incremental ? MicrosoftSyncType.Incremental : MicrosoftSyncType.Full,
            JsonSerializer.Serialize(request)), ct);

    public async Task<Result> RefreshExpiringTokensAsync(CancellationToken ct = default)
    {
        var threshold = _clock.UtcNow.AddMinutes(_options.TokenRefreshBufferMinutes);
        var expiring = await _db.MicrosoftUserConnections
            .Where(c => c.Status == MicrosoftConnectionStatus.Connected && c.AccessTokenExpiresAt <= threshold)
            .ToListAsync(ct);

        foreach (var conn in expiring)
        {
            await RefreshConnectionAsync(conn.Id, ct);
        }

        return Result.Success();
    }

    // Helpers

    private async Task<Result> ExecuteTeamsAsync(string operation, Func<string, Task> action, CancellationToken ct)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure();
        if (!await HasManageAccessAsync(ct))
            return ManageAccessDenied();

        var sw = Stopwatch.StartNew();
        try
        {
            var token = await ResolveAccessTokenAsync(tenantId, userId, ct);
            if (token is null)
                return Result.Failure(Error.Validation("Microsoft.NotConnected", "Microsoft connection required."));
            await action(token);
            await LogApiCallAsync(tenantId, MicrosoftProviderKind.Teams, operation, MicrosoftApiCallStatus.Success, 200, (int)sw.ElapsedMilliseconds, null, ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            await LogApiCallAsync(tenantId, MicrosoftProviderKind.Teams, operation, MicrosoftApiCallStatus.Failed, 500, (int)sw.ElapsedMilliseconds, ex.Message, ct);
            return Result.Failure(Error.Validation("Microsoft.TeamsFailed", ex.Message));
        }
    }

    private async Task<string?> ResolveAccessTokenAsync(Guid tenantId, Guid? userId, CancellationToken ct)
    {
        if (userId.HasValue)
        {
            var conn = await _db.MicrosoftUserConnections
                .Where(c => c.TenantId == tenantId && c.UserId == userId && c.Status == MicrosoftConnectionStatus.Connected)
                .OrderByDescending(c => c.IsDefault)
                .FirstOrDefaultAsync(ct);
            if (conn is not null)
            {
                if (conn.AccessTokenExpiresAt <= _clock.UtcNow.AddMinutes(_options.TokenRefreshBufferMinutes))
                {
                    await RefreshConnectionAsync(conn.Id, ct);
                    conn = await _db.MicrosoftUserConnections.FirstAsync(c => c.Id == conn.Id, ct);
                }
                return _encryption.Decrypt(conn.EncryptedAccessToken);
            }
        }

        var reg = await _db.MicrosoftTenantRegistrations.FirstOrDefaultAsync(r => r.TenantId == tenantId, ct);
        if (reg is { IsEnabled: true })
        {
            var appToken = await GetApplicationTokenAsync(reg, ct);
            return appToken.AccessToken;
        }

        return null;
    }

    private async Task<MicrosoftTokenSet> GetApplicationTokenAsync(MicrosoftTenantRegistration reg, CancellationToken ct)
    {
        var cached = await _tokenCache.GetApplicationTokenAsync(reg.TenantId, ct);
        if (cached is not null && cached.ExpiresAt > _clock.UtcNow.AddMinutes(_options.TokenRefreshBufferMinutes))
            return cached;

        var scopes = reg.GraphScopes.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var token = await _graph.GetClientCredentialsTokenAsync(
            new MicrosoftClientCredentialsRequest(reg.MicrosoftTenantId, reg.ClientId, DecryptSecret(reg), scopes), ct);
        await _tokenCache.SetApplicationTokenAsync(reg.TenantId, token, ct);
        return token;
    }

    private string DecryptSecret(MicrosoftTenantRegistration reg) =>
        string.IsNullOrEmpty(reg.EncryptedClientSecret) ? string.Empty : _encryption.Decrypt(reg.EncryptedClientSecret);

    private async Task<Result<MicrosoftTenantRegistration>> RequireConfigAsync(Guid tenantId, CancellationToken ct)
    {
        var reg = await _db.MicrosoftTenantRegistrations.FirstOrDefaultAsync(r => r.TenantId == tenantId, ct);
        if (reg is null || !reg.IsEnabled)
            return Result.Failure<MicrosoftTenantRegistration>(Error.Validation("Microsoft.NotConfigured", "Microsoft 365 is not configured."));
        return Result.Success(reg);
    }

    private async Task LogApiCallAsync(
        Guid tenantId, MicrosoftProviderKind provider, string operation,
        MicrosoftApiCallStatus status, int httpStatus, int durationMs, string? error, CancellationToken ct)
    {
        _db.MicrosoftApiCallLogs.Add(MicrosoftApiCallLog.Create(
            tenantId, provider, operation, status, httpStatus, durationMs, _clock.UtcNow, _user.UserId, error));
        await _uow.SaveChangesAsync(ct);
    }

    private static bool TryParseOAuthState(
        string? state,
        out string nonce,
        out Guid tenantId,
        out Guid userId)
    {
        nonce = string.Empty;
        tenantId = Guid.Empty;
        userId = Guid.Empty;

        if (string.IsNullOrWhiteSpace(state))
        {
            return false;
        }

        var parts = state.Split('|', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 3)
        {
            return false;
        }

        nonce = parts[0];
        return Guid.TryParse(parts[1], out tenantId) && Guid.TryParse(parts[2], out userId);
    }

    private bool TryGetContext(out Guid tenantId, out Guid userId)
    {
        tenantId = _tenant.TenantId ?? Guid.Empty;
        userId = _user.UserId ?? Guid.Empty;
        return _tenant.HasTenant && userId != Guid.Empty;
    }

    private Task<bool> HasReadAccessAsync(CancellationToken ct) => HasPermissionAsync("microsoft.read", ct);
    private Task<bool> HasManageAccessAsync(CancellationToken ct) => HasPermissionAsync("microsoft.manage", ct);
    private Task<bool> HasConnectAccessAsync(CancellationToken ct) => HasPermissionAsync("microsoft.connect", ct);
    private Task<bool> HasSyncAccessAsync(CancellationToken ct) => HasPermissionAsync("microsoft.sync", ct);
    private Task<bool> HasAdminAccessAsync(CancellationToken ct) => HasPermissionAsync("microsoft.admin", ct);

    private async Task<bool> HasPermissionAsync(string permission, CancellationToken ct)
    {
        if (!_tenant.HasTenant || !_user.UserId.HasValue)
        {
            return false;
        }

        return await _permissionService.HasPermissionAsync(
            _user.UserId.Value,
            _tenant.TenantId!.Value,
            permission,
            ct);
    }

    private static Result<T> TenantFailure<T>() =>
        AdministrationQueryExtensions.TenantFailure<T>();
    private static Result TenantFailure() =>
        Result.Failure(Error.Validation("Admin.TenantRequired", "Tenant context is required."));
    private static Result<T> AccessDenied<T>() =>
        Result.Failure<T>(Error.Forbidden("Microsoft.AccessDenied", "Access denied."));
    private static Result AccessDenied() =>
        Result.Failure(Error.Forbidden("Microsoft.AccessDenied", "Access denied."));
    private static Result<T> ManageAccessDenied<T>() =>
        Result.Failure<T>(Error.Forbidden("Microsoft.ManageDenied", "Manage permission required."));
    private static Result ManageAccessDenied() =>
        Result.Failure(Error.Forbidden("Microsoft.ManageDenied", "Manage permission required."));
    private static Result<T> ConnectAccessDenied<T>() =>
        Result.Failure<T>(Error.Forbidden("Microsoft.ConnectDenied", "Connect permission required."));
    private static Result<T> SyncAccessDenied<T>() =>
        Result.Failure<T>(Error.Forbidden("Microsoft.SyncDenied", "Sync permission required."));
    private static Result<T> AdminAccessDenied<T>() =>
        Result.Failure<T>(Error.Forbidden("Microsoft.AdminDenied", "Admin permission required."));
    private static Result AdminAccessDenied() =>
        Result.Failure(Error.Forbidden("Microsoft.AdminDenied", "Admin permission required."));

    private static MicrosoftTenantConfigDto MapConfig(MicrosoftTenantRegistration r) => new(
        r.Id, r.MicrosoftTenantId, r.ClientId, r.RedirectUri, r.GraphScopes,
        r.IsEnabled, r.TeamsEnabled, r.OutlookEnabled, r.ExchangeEnabled,
        r.SharePointEnabled, r.OneDriveEnabled, r.SharePointSiteUrl, r.OneDriveDriveId,
        !string.IsNullOrEmpty(r.EncryptedClientSecret), r.LastHealthCheckAt);

    private static MicrosoftUserConnectionDto MapConnection(MicrosoftUserConnection c) => new(
        c.Id, c.UserId, c.MicrosoftUserId, c.MicrosoftUserPrincipalName,
        c.Status, c.IsDefault, c.AccessTokenExpiresAt, c.Scopes, c.LastError, c.ConnectedAt);

    private static MicrosoftSyncJobDto MapSyncJob(MicrosoftSyncJob j) => new(
        j.Id, j.Provider, j.SyncType, j.Status, j.ItemsProcessed, j.ItemsFailed,
        j.ErrorMessage, j.StartedAt, j.CompletedAt, j.CreatedAt);

    private static MicrosoftProviderHealthDto MapHealth(MicrosoftProviderHealthRecord h) => new(
        h.Provider, h.Status, h.Message, h.CheckedAt, h.FailedCallsLastHour, h.TokenExpiresAt, h.LastSyncAt);
}
