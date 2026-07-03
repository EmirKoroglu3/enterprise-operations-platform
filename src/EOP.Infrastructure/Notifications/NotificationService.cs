using System.Text.Json;
using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Application.Notifications;
using EOP.Application.Notifications.Models;
using EOP.BuildingBlocks.Authorization;
using EOP.BuildingBlocks.Context;
using EOP.BuildingBlocks.Notifications;
using EOP.BuildingBlocks.Persistence;
using EOP.BuildingBlocks.Time;
using EOP.Domain.Administration.Entities;
using EOP.Domain.Administration.Enums;
using EOP.Domain.Notifications.Entities;
using EOP.Domain.Notifications.Enums;
using NotificationEntity = EOP.Domain.Notifications.Entities.NotificationMessage;
using EOP.Infrastructure.Administration;
using EOP.Infrastructure.Notifications.Senders;
using EOP.Infrastructure.Persistence;
using EOP.Infrastructure.Persistence.Configurations;
using EOP.SharedKernel.Exceptions;
using EOP.SharedKernel.Results;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Notifications;

internal sealed class NotificationService : INotificationService
{
    private const string ReadPermission = "notifications.read";
    private const string ManagePermission = "notifications.manage";
    private const string PreferencesPermission = "notifications.preferences";
    private static readonly Guid SystemActorId = Guid.Empty;

    private readonly ApplicationDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPermissionService _permissionService;
    private readonly NotificationDeliveryEngine _deliveryEngine;
    private readonly InAppNotificationSender _inAppSender;
    private readonly SignalRNotificationSender _signalRSender;
    private readonly IEmailNotificationSender _emailSender;
    private readonly ITeamsNotificationSender _teamsSender;
    private readonly ISmsNotificationSender _smsSender;
    private readonly IWebhookNotificationSender _webhookSender;
    private readonly IPushNotificationSender _pushSender;

    public NotificationService(
        ApplicationDbContext dbContext,
        ITenantContext tenantContext,
        ICurrentUserContext currentUserContext,
        IDateTimeProvider dateTimeProvider,
        IUnitOfWork unitOfWork,
        IPermissionService permissionService,
        NotificationDeliveryEngine deliveryEngine,
        InAppNotificationSender inAppSender,
        SignalRNotificationSender signalRSender,
        IEmailNotificationSender emailSender,
        ITeamsNotificationSender teamsSender,
        ISmsNotificationSender smsSender,
        IWebhookNotificationSender webhookSender,
        IPushNotificationSender pushSender)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
        _dateTimeProvider = dateTimeProvider;
        _unitOfWork = unitOfWork;
        _permissionService = permissionService;
        _deliveryEngine = deliveryEngine;
        _inAppSender = inAppSender;
        _signalRSender = signalRSender;
        _emailSender = emailSender;
        _teamsSender = teamsSender;
        _smsSender = smsSender;
        _webhookSender = webhookSender;
        _pushSender = pushSender;
    }

    // Types

    public async Task<Result<PaginatedList<NotificationTypeListItemDto>>> SearchTypesAsync(
        PaginationRequest pagination,
        string? keywords = null,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<NotificationTypeListItemDto>>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return AccessDenied<PaginatedList<NotificationTypeListItemDto>>();
        }

        var query = _dbContext.NotificationTypes.AsNoTracking().Where(t => t.TenantId == tenantId);

        if (!string.IsNullOrWhiteSpace(keywords))
        {
            var kw = keywords.Trim();
            query = query.Where(t =>
                EF.Functions.ILike(t.Name, $"%{kw}%") ||
                EF.Functions.ILike(t.Code, $"%{kw}%"));
        }

        var projected = query
            .OrderBy(t => t.Name)
            .Select(t => new NotificationTypeListItemDto(
                t.Id, t.Code, t.Name, t.DefaultPriority, t.IsActive, t.CreatedAt));

        return Result.Success(await projected.ToPaginatedListAsync(pagination, ct));
    }

    public async Task<Result<NotificationTypeDetailDto>> GetTypeByIdAsync(Guid typeId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<NotificationTypeDetailDto>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return AccessDenied<NotificationTypeDetailDto>();
        }

        var type = await _dbContext.NotificationTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == typeId, ct);

        if (type is null)
        {
            return Result.Failure<NotificationTypeDetailDto>(
                Error.NotFound("Notifications.TypeNotFound", "Notification type was not found."));
        }

        return Result.Success(new NotificationTypeDetailDto(
            type.Id, type.Code, type.Name, type.Description, type.DefaultPriority, type.IsActive,
            type.CreatedAt, type.UpdatedAt));
    }

    public async Task<Result<Guid>> CreateTypeAsync(CreateNotificationTypeRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return ManageAccessDenied<Guid>();
        }

        var code = request.Code.Trim().ToLowerInvariant();
        if (await _dbContext.NotificationTypes.AnyAsync(t => t.TenantId == tenantId && t.Code == code, ct))
        {
            return Result.Failure<Guid>(Error.Conflict("Notifications.TypeCodeExists", "Notification type code already exists."));
        }

        try
        {
            var now = _dateTimeProvider.UtcNow;
            var entity = NotificationTypeDefinition.Create(
                tenantId, request.Code, request.Name, userId, now,
                request.Description, request.DefaultPriority);

            await _dbContext.NotificationTypes.AddAsync(entity, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(entity.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Notifications.Invalid", ex.Message));
        }
    }

    public async Task<Result> UpdateTypeAsync(Guid typeId, UpdateNotificationTypeRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return ManageAccessDenied();
        }

        var type = await _dbContext.NotificationTypes.FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == typeId, ct);
        if (type is null)
        {
            return Result.Failure(Error.NotFound("Notifications.TypeNotFound", "Notification type was not found."));
        }

        try
        {
            type.Update(request.Name, request.Description, request.DefaultPriority, request.IsActive, userId, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Notifications.Invalid", ex.Message));
        }
    }

    public async Task<Result> DeleteTypeAsync(Guid typeId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return ManageAccessDenied();
        }

        var type = await _dbContext.NotificationTypes.FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == typeId, ct);
        if (type is null)
        {
            return Result.Failure(Error.NotFound("Notifications.TypeNotFound", "Notification type was not found."));
        }

        type.SoftDelete(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    // Categories

    public async Task<Result<PaginatedList<NotificationCategoryListItemDto>>> SearchCategoriesAsync(
        PaginationRequest pagination,
        string? keywords = null,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<NotificationCategoryListItemDto>>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return AccessDenied<PaginatedList<NotificationCategoryListItemDto>>();
        }

        var query = _dbContext.NotificationCategories.AsNoTracking().Where(c => c.TenantId == tenantId);

        if (!string.IsNullOrWhiteSpace(keywords))
        {
            var kw = keywords.Trim();
            query = query.Where(c =>
                EF.Functions.ILike(c.Name, $"%{kw}%") ||
                EF.Functions.ILike(c.Code, $"%{kw}%"));
        }

        var projected = query
            .OrderBy(c => c.Name)
            .Select(c => new NotificationCategoryListItemDto(
                c.Id, c.Code, c.Name, c.IsActive, c.CreatedAt));

        return Result.Success(await projected.ToPaginatedListAsync(pagination, ct));
    }

    public async Task<Result<NotificationCategoryDetailDto>> GetCategoryByIdAsync(Guid categoryId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<NotificationCategoryDetailDto>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return AccessDenied<NotificationCategoryDetailDto>();
        }

        var category = await _dbContext.NotificationCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Id == categoryId, ct);

        if (category is null)
        {
            return Result.Failure<NotificationCategoryDetailDto>(
                Error.NotFound("Notifications.CategoryNotFound", "Notification category was not found."));
        }

        return Result.Success(new NotificationCategoryDetailDto(
            category.Id, category.Code, category.Name, category.Description, category.IsActive,
            category.CreatedAt, category.UpdatedAt));
    }

    public async Task<Result<Guid>> CreateCategoryAsync(CreateNotificationCategoryRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return ManageAccessDenied<Guid>();
        }

        var code = request.Code.Trim().ToLowerInvariant();
        if (await _dbContext.NotificationCategories.AnyAsync(c => c.TenantId == tenantId && c.Code == code, ct))
        {
            return Result.Failure<Guid>(Error.Conflict("Notifications.CategoryCodeExists", "Notification category code already exists."));
        }

        try
        {
            var now = _dateTimeProvider.UtcNow;
            var entity = NotificationCategoryDefinition.Create(
                tenantId, request.Code, request.Name, userId, now, request.Description);

            await _dbContext.NotificationCategories.AddAsync(entity, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(entity.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Notifications.Invalid", ex.Message));
        }
    }

    public async Task<Result> UpdateCategoryAsync(Guid categoryId, UpdateNotificationCategoryRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return ManageAccessDenied();
        }

        var category = await _dbContext.NotificationCategories
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Id == categoryId, ct);

        if (category is null)
        {
            return Result.Failure(Error.NotFound("Notifications.CategoryNotFound", "Notification category was not found."));
        }

        try
        {
            category.Update(request.Name, request.Description, request.IsActive, userId, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Notifications.Invalid", ex.Message));
        }
    }

    public async Task<Result> DeleteCategoryAsync(Guid categoryId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return ManageAccessDenied();
        }

        var category = await _dbContext.NotificationCategories
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Id == categoryId, ct);

        if (category is null)
        {
            return Result.Failure(Error.NotFound("Notifications.CategoryNotFound", "Notification category was not found."));
        }

        category.SoftDelete(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    // Notifications

    public async Task<Result<PaginatedList<NotificationListItemDto>>> SearchNotificationsAsync(
        PaginationRequest pagination,
        NotificationSearchFilter filter,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<NotificationListItemDto>>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return AccessDenied<PaginatedList<NotificationListItemDto>>();
        }

        var query = ApplyNotificationFilter(_dbContext.Notifications.AsNoTracking().Where(n => n.TenantId == tenantId), filter);

        var projected = query
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new NotificationListItemDto(
                n.Id, n.Title, n.Summary, n.Priority, n.Status, n.SourceModule, n.SourceEventType,
                n.CorrelationId, n.ScheduledAt, n.DeliveredAt, n.CreatedAt));

        return Result.Success(await projected.ToPaginatedListAsync(pagination, ct));
    }

    public async Task<Result<NotificationDetailDto>> GetNotificationByIdAsync(Guid notificationId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<NotificationDetailDto>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return AccessDenied<NotificationDetailDto>();
        }

        var notification = await _dbContext.Notifications
            .AsNoTracking()
            .Include(n => n.Deliveries)
            .FirstOrDefaultAsync(n => n.TenantId == tenantId && n.Id == notificationId, ct);

        if (notification is null)
        {
            return Result.Failure<NotificationDetailDto>(
                Error.NotFound("Notifications.NotFound", "Notification was not found."));
        }

        return Result.Success(MapNotificationDetail(notification));
    }

    public async Task<Result<Guid>> CreateNotificationAsync(CreateNotificationRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return ManageAccessDenied<Guid>();
        }

        try
        {
            if (request.RecipientUserIds is { Count: > 0 })
            {
                return await DispatchNotificationAsync(
                    new DispatchNotificationRequest(
                        request.Title,
                        request.Body,
                        request.Priority,
                        request.SourceModule,
                        request.SourceEventType,
                        request.RecipientUserIds,
                        request.TypeId,
                        request.CategoryId,
                        request.Summary,
                        request.SourceObjectType,
                        request.SourceObjectId,
                        request.TemplateCode,
                        request.CorrelationId,
                        request.ActionUrl,
                        request.MetadataJson,
                        request.ScheduledAt),
                    ct);
            }

            var now = _dateTimeProvider.UtcNow;
            var notification = NotificationEntity.Create(
                tenantId,
                request.Title,
                request.Body,
                request.Priority,
                request.SourceModule,
                request.SourceEventType,
                userId,
                now,
                request.TypeId,
                request.CategoryId,
                request.Summary,
                request.SourceObjectType,
                request.SourceObjectId,
                request.TemplateCode,
                request.CorrelationId,
                request.ActionUrl,
                request.MetadataJson,
                request.ScheduledAt);

            await _dbContext.Notifications.AddAsync(notification, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(notification.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Notifications.Invalid", ex.Message));
        }
    }

    public async Task<Result> UpdateNotificationAsync(Guid notificationId, UpdateNotificationRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return ManageAccessDenied();
        }

        var notification = await _dbContext.Notifications
            .FirstOrDefaultAsync(n => n.TenantId == tenantId && n.Id == notificationId, ct);

        if (notification is null)
        {
            return Result.Failure(Error.NotFound("Notifications.NotFound", "Notification was not found."));
        }

        try
        {
            notification.Update(
                request.Title,
                request.Body,
                request.Summary,
                request.Priority,
                request.TypeId,
                request.CategoryId,
                request.ActionUrl,
                userId,
                _dateTimeProvider.UtcNow);

            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Notifications.Invalid", ex.Message));
        }
    }

    public async Task<Result> DeleteNotificationAsync(Guid notificationId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return ManageAccessDenied();
        }

        var notification = await _dbContext.Notifications
            .FirstOrDefaultAsync(n => n.TenantId == tenantId && n.Id == notificationId, ct);

        if (notification is null)
        {
            return Result.Failure(Error.NotFound("Notifications.NotFound", "Notification was not found."));
        }

        notification.SoftDelete(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<Guid>> DispatchNotificationAsync(DispatchNotificationRequest request, CancellationToken ct = default)
    {
        var tenantId = _tenantContext.TenantId ?? Guid.Empty;
        var actorId = _currentUserContext.UserId ?? SystemActorId;

        if (tenantId == Guid.Empty)
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (request.RecipientUserIds.Count == 0)
        {
            return Result.Failure<Guid>(Error.Validation("Notifications.NoRecipients", "At least one recipient is required."));
        }

        if (actorId != SystemActorId && !await HasManageAccessAsync(actorId, tenantId, ct))
        {
            return ManageAccessDenied<Guid>();
        }

        try
        {
            var now = _dateTimeProvider.UtcNow;
            NotificationEntity notification;

            var existing = request.CorrelationId is not null
                ? await _dbContext.Notifications
                    .Include(n => n.Deliveries)
                    .Include(n => n.InboxItems)
                    .FirstOrDefaultAsync(n => n.TenantId == tenantId && n.CorrelationId == request.CorrelationId, ct)
                : null;

            if (existing is not null)
            {
                notification = existing;
            }
            else
            {
                notification = NotificationEntity.Create(
                    tenantId,
                    request.Title,
                    request.Body,
                    request.Priority,
                    request.SourceModule,
                    request.SourceEventType,
                    actorId,
                    now,
                    request.TypeId,
                    request.CategoryId,
                    request.Summary,
                    request.SourceObjectType,
                    request.SourceObjectId,
                    request.TemplateCode,
                    request.CorrelationId,
                    request.ActionUrl,
                    request.MetadataJson,
                    request.ScheduledAt);

                await _dbContext.Notifications.AddAsync(notification, ct);
            }

            notification.MarkDelivering(actorId, now);
            TenantFilterContext.CurrentTenantId = tenantId;

            foreach (var recipientUserId in request.RecipientUserIds.Distinct())
            {
                if (!notification.InboxItems.Any(i => i.UserId == recipientUserId))
                {
                    var inboxItem = notification.AddInboxItem(recipientUserId, actorId, now);
                    await _dbContext.NotificationInboxItems.AddAsync(inboxItem, ct);
                }

                var preference = await GetOrCreatePreferenceEntityAsync(tenantId, recipientUserId, actorId, now, ct);
                var channels = ResolveChannels(request.Channels, preference);

                foreach (var channel in channels)
                {
                    if (notification.Deliveries.Any(d => d.UserId == recipientUserId && d.Channel == channel))
                    {
                        continue;
                    }

                    var scheduledAt = ResolveDeliverySchedule(preference, request.Priority, request.ScheduledAt, now);
                    if (scheduledAt is null)
                    {
                        continue;
                    }

                    var delivery = notification.AddDelivery(
                        recipientUserId,
                        channel,
                        actorId,
                        now,
                        scheduledAt,
                        maxAttempts: 3);

                    await _dbContext.NotificationDeliveries.AddAsync(delivery, ct);
                }
            }

            await _unitOfWork.SaveChangesAsync(ct);

            foreach (var delivery in notification.Deliveries
                         .Where(d => d.Status is NotificationDeliveryStatus.Pending or NotificationDeliveryStatus.Queued))
            {
                await _deliveryEngine.ScheduleDeliveryAsync(delivery, request.CorrelationId, ct);
            }

            await UpdateNotificationStatusAsync(notification, actorId, ct);
            return Result.Success(notification.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Notifications.Invalid", ex.Message));
        }
    }

    // Inbox

    public async Task<Result<PaginatedList<NotificationInboxItemDto>>> SearchInboxAsync(
        PaginationRequest pagination,
        NotificationInboxSearchFilter filter,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<NotificationInboxItemDto>>();
        }

        var canManage = await HasManageAccessAsync(userId, tenantId, ct);
        if (!canManage && !await HasReadAccessAsync(userId, tenantId, ct))
        {
            return AccessDenied<PaginatedList<NotificationInboxItemDto>>();
        }

        var query = _dbContext.NotificationInboxItems
            .AsNoTracking()
            .Where(i => i.TenantId == tenantId);

        if (!canManage)
        {
            query = query.Where(i => i.UserId == userId);
        }

        if (filter.InboxState.HasValue)
        {
            query = query.Where(i => i.InboxState == filter.InboxState.Value);
        }

        if (filter.IsPinned.HasValue)
        {
            query = query.Where(i => i.IsPinned == filter.IsPinned.Value);
        }

        if (!filter.IncludeSnoozed)
        {
            query = query.Where(i => i.InboxState != NotificationInboxState.Snoozed);
        }

        if (filter.From.HasValue)
        {
            query = query.Where(i => i.CreatedAt >= filter.From.Value);
        }

        if (filter.To.HasValue)
        {
            query = query.Where(i => i.CreatedAt <= filter.To.Value);
        }

        var projected = from inbox in query
                        join notification in _dbContext.Notifications.AsNoTracking()
                            on inbox.NotificationId equals notification.Id
                        where notification.TenantId == tenantId
                        select new { inbox, notification };

        if (filter.Priority.HasValue)
        {
            projected = projected.Where(x => x.notification.Priority == filter.Priority.Value);
        }

        if (filter.SourceModule.HasValue)
        {
            projected = projected.Where(x => x.notification.SourceModule == filter.SourceModule.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Keywords))
        {
            var kw = filter.Keywords.Trim();
            projected = projected.Where(x =>
                EF.Functions.ILike(x.notification.Title, $"%{kw}%") ||
                (x.notification.Summary != null && EF.Functions.ILike(x.notification.Summary, $"%{kw}%")));
        }

        var result = projected
            .OrderByDescending(x => x.inbox.IsPinned)
            .ThenByDescending(x => x.inbox.CreatedAt)
            .Select(x => new NotificationInboxItemDto(
                x.inbox.Id,
                x.inbox.NotificationId,
                x.notification.Title,
                x.notification.Summary,
                x.notification.Body,
                x.notification.Priority,
                x.inbox.InboxState,
                x.inbox.IsPinned,
                x.notification.SourceModule,
                x.notification.ActionUrl,
                x.inbox.SnoozedUntil,
                x.inbox.ReadAt,
                x.inbox.CreatedAt));

        return Result.Success(await result.ToPaginatedListAsync(pagination, ct));
    }

    public async Task<Result<NotificationInboxItemDto>> GetInboxItemByIdAsync(Guid inboxItemId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<NotificationInboxItemDto>();
        }

        var item = await LoadInboxItemDtoAsync(tenantId, inboxItemId, ct);
        if (item is null)
        {
            return Result.Failure<NotificationInboxItemDto>(
                Error.NotFound("Notifications.InboxNotFound", "Inbox item was not found."));
        }

        var canManage = await HasManageAccessAsync(userId, tenantId, ct);
        if (!canManage && !await HasReadAccessAsync(userId, tenantId, ct))
        {
            return AccessDenied<NotificationInboxItemDto>();
        }

        var inboxEntity = await _dbContext.NotificationInboxItems
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.TenantId == tenantId && i.Id == inboxItemId, ct);

        if (inboxEntity is not null && !canManage && inboxEntity.UserId != userId)
        {
            return AccessDenied<NotificationInboxItemDto>();
        }

        return Result.Success(item);
    }

    public async Task<Result> MarkInboxReadAsync(Guid inboxItemId, CancellationToken ct = default)
        => await MutateInboxItemAsync(inboxItemId, (item, now, actorId) => item.MarkRead(now, actorId), ct);

    public async Task<Result> MarkInboxUnreadAsync(Guid inboxItemId, CancellationToken ct = default)
        => await MutateInboxItemAsync(inboxItemId, (item, now, actorId) => item.MarkUnread(actorId, now), ct);

    public async Task<Result> ArchiveInboxItemAsync(Guid inboxItemId, CancellationToken ct = default)
        => await MutateInboxItemAsync(inboxItemId, (item, now, actorId) => item.Archive(now, actorId), ct);

    public async Task<Result> SnoozeInboxItemAsync(Guid inboxItemId, DateTimeOffset snoozedUntil, CancellationToken ct = default)
        => await MutateInboxItemAsync(inboxItemId, (item, now, actorId) => item.Snooze(snoozedUntil, actorId), ct);

    public async Task<Result> PinInboxItemAsync(Guid inboxItemId, CancellationToken ct = default)
        => await MutateInboxItemAsync(inboxItemId, (item, now, actorId) => item.Pin(actorId, now), ct);

    public async Task<Result> UnpinInboxItemAsync(Guid inboxItemId, CancellationToken ct = default)
        => await MutateInboxItemAsync(inboxItemId, (item, now, actorId) => item.Unpin(actorId, now), ct);

    public async Task<Result> DeleteInboxItemAsync(Guid inboxItemId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        var item = await _dbContext.NotificationInboxItems
            .FirstOrDefaultAsync(i => i.TenantId == tenantId && i.Id == inboxItemId, ct);

        if (item is null)
        {
            return Result.Failure(Error.NotFound("Notifications.InboxNotFound", "Inbox item was not found."));
        }

        var canManage = await HasManageAccessAsync(userId, tenantId, ct);
        if (!canManage && item.UserId != userId)
        {
            return AccessDenied();
        }

        item.SoftDelete(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<int>> GetUnreadCountAsync(CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<int>();
        }

        var count = await _dbContext.NotificationInboxItems
            .AsNoTracking()
            .CountAsync(i => i.TenantId == tenantId && i.UserId == userId && i.InboxState == NotificationInboxState.Unread, ct);

        return Result.Success(count);
    }

    // Preferences

    public async Task<Result<NotificationUserPreferenceDto>> GetMyPreferencesAsync(CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<NotificationUserPreferenceDto>();
        }

        if (!await HasPreferencesAccessAsync(userId, tenantId, ct))
        {
            return PreferencesAccessDenied<NotificationUserPreferenceDto>();
        }

        var now = _dateTimeProvider.UtcNow;
        var preference = await GetOrCreatePreferenceEntityAsync(tenantId, userId, userId, now, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success(MapPreference(preference));
    }

    public async Task<Result> UpdateMyPreferencesAsync(UpdateNotificationUserPreferenceRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasPreferencesAccessAsync(userId, tenantId, ct))
        {
            return PreferencesAccessDenied();
        }

        var now = _dateTimeProvider.UtcNow;
        var preference = await GetOrCreatePreferenceEntityAsync(tenantId, userId, userId, now, ct);

        preference.Update(
            SerializeChannels(request.EnabledChannels),
            request.DeliveryMode,
            request.QuietHoursStart,
            request.QuietHoursEnd,
            request.WorkingDaysBitmask,
            request.MinPriorityForInstant,
            request.DigestTimeUtc,
            request.IsActive,
            userId,
            now);

        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    // Deliveries

    public async Task<Result<PaginatedList<NotificationDeliveryListItemDto>>> SearchDeliveriesAsync(
        PaginationRequest pagination,
        NotificationDeliverySearchFilter filter,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<NotificationDeliveryListItemDto>>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return ManageAccessDenied<PaginatedList<NotificationDeliveryListItemDto>>();
        }

        var query = _dbContext.NotificationDeliveries.AsNoTracking().Where(d => d.TenantId == tenantId);

        if (filter.Status.HasValue)
        {
            query = query.Where(d => d.Status == filter.Status.Value);
        }

        if (filter.Channel.HasValue)
        {
            query = query.Where(d => d.Channel == filter.Channel.Value);
        }

        if (filter.UserId.HasValue)
        {
            query = query.Where(d => d.UserId == filter.UserId.Value);
        }

        if (filter.NotificationId.HasValue)
        {
            query = query.Where(d => d.NotificationId == filter.NotificationId.Value);
        }

        if (filter.From.HasValue)
        {
            query = query.Where(d => d.CreatedAt >= filter.From.Value);
        }

        if (filter.To.HasValue)
        {
            query = query.Where(d => d.CreatedAt <= filter.To.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Keywords))
        {
            var kw = filter.Keywords.Trim();
            query = from delivery in query
                    join notification in _dbContext.Notifications.AsNoTracking()
                        on delivery.NotificationId equals notification.Id
                    where EF.Functions.ILike(notification.Title, $"%{kw}%")
                    select delivery;
        }

        var projected = from delivery in query
                        join notification in _dbContext.Notifications.AsNoTracking()
                            on delivery.NotificationId equals notification.Id
                        where notification.TenantId == tenantId
                        select new NotificationDeliveryListItemDto(
                            delivery.Id,
                            delivery.NotificationId,
                            delivery.UserId,
                            notification.Title,
                            delivery.Channel,
                            delivery.Status,
                            delivery.AttemptCount,
                            delivery.MaxAttempts,
                            delivery.ScheduledAt,
                            delivery.DeliveredAt,
                            delivery.FailedAt,
                            delivery.LastErrorMessage,
                            delivery.CreatedAt);

        var ordered = projected.OrderByDescending(d => d.CreatedAt);
        return Result.Success(await ordered.ToPaginatedListAsync(pagination, ct));
    }

    public async Task<Result> RetryDeliveryAsync(Guid deliveryId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return ManageAccessDenied();
        }

        var delivery = await _dbContext.NotificationDeliveries
            .FirstOrDefaultAsync(d => d.TenantId == tenantId && d.Id == deliveryId, ct);

        if (delivery is null)
        {
            return Result.Failure(Error.NotFound("Notifications.DeliveryNotFound", "Notification delivery was not found."));
        }

        if (delivery.Status is not (NotificationDeliveryStatus.Failed or NotificationDeliveryStatus.Retrying))
        {
            return Result.Failure(Error.Validation("Notifications.DeliveryNotRetryable", "Only failed deliveries can be retried."));
        }

        await _deliveryEngine.ScheduleDeliveryAsync(delivery, delivery.NotificationId.ToString(), ct);
        return Result.Success();
    }

    public async Task<Result> ProcessDeliveryAsync(Guid deliveryId, CancellationToken ct = default)
    {
        var delivery = await _dbContext.NotificationDeliveries
            .FirstOrDefaultAsync(d => d.Id == deliveryId, ct);

        if (delivery is null)
        {
            return Result.Failure(Error.NotFound("Notifications.DeliveryNotFound", "Notification delivery was not found."));
        }

        TenantFilterContext.CurrentTenantId = delivery.TenantId;

        var notification = await _dbContext.Notifications
            .FirstOrDefaultAsync(n => n.TenantId == delivery.TenantId && n.Id == delivery.NotificationId, ct);

        if (notification is null)
        {
            return Result.Failure(Error.NotFound("Notifications.NotFound", "Notification was not found."));
        }

        var now = _dateTimeProvider.UtcNow;
        delivery.MarkSending(SystemActorId, now);
        await _unitOfWork.SaveChangesAsync(ct);

        try
        {
            await SendViaChannelAsync(delivery, notification, now, ct);
            delivery.MarkDelivered(now, SystemActorId);
        }
        catch (Exception ex)
        {
            var willRetry = delivery.CanRetry();
            var nextRetry = willRetry ? now.Add(TimeSpan.FromMinutes(5)) : (DateTimeOffset?)null;
            delivery.MarkFailed(ex.Message, now, SystemActorId, nextRetry, willRetry);
            await _unitOfWork.SaveChangesAsync(ct);
            await UpdateNotificationStatusAsync(notification, SystemActorId, ct);

            if (willRetry)
            {
                throw;
            }

            return Result.Failure(Error.Failure("Notifications.DeliveryFailed", ex.Message));
        }

        await _unitOfWork.SaveChangesAsync(ct);
        await UpdateNotificationStatusAsync(notification, SystemActorId, ct);
        return Result.Success();
    }

    // Dashboard

    public async Task<Result<NotificationDashboardDto>> GetDashboardAsync(CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<NotificationDashboardDto>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return AccessDenied<NotificationDashboardDto>();
        }

        var now = _dateTimeProvider.UtcNow;
        var last24Hours = now.AddHours(-24);

        var unreadCount = await _dbContext.NotificationInboxItems
            .AsNoTracking()
            .CountAsync(i => i.TenantId == tenantId && i.UserId == userId && i.InboxState == NotificationInboxState.Unread, ct);

        var recentInbox = await (
            from inbox in _dbContext.NotificationInboxItems.AsNoTracking()
            join notification in _dbContext.Notifications.AsNoTracking() on inbox.NotificationId equals notification.Id
            where inbox.TenantId == tenantId && inbox.UserId == userId
            orderby inbox.CreatedAt descending
            select new NotificationInboxItemDto(
                inbox.Id,
                inbox.NotificationId,
                notification.Title,
                notification.Summary,
                notification.Body,
                notification.Priority,
                inbox.InboxState,
                inbox.IsPinned,
                notification.SourceModule,
                notification.ActionUrl,
                inbox.SnoozedUntil,
                inbox.ReadAt,
                inbox.CreatedAt))
            .Take(5)
            .ToListAsync(ct);

        var failedQuery = _dbContext.NotificationDeliveries.AsNoTracking()
            .Where(d => d.TenantId == tenantId && d.Status == NotificationDeliveryStatus.Failed);

        var failedCount = await failedQuery.CountAsync(ct);
        var failedLast24 = await failedQuery.CountAsync(d => d.FailedAt >= last24Hours, ct);

        var recentFailed = await (
            from delivery in failedQuery
            join notification in _dbContext.Notifications.AsNoTracking() on delivery.NotificationId equals notification.Id
            orderby delivery.FailedAt descending
            select new NotificationDeliveryListItemDto(
                delivery.Id,
                delivery.NotificationId,
                delivery.UserId,
                notification.Title,
                delivery.Channel,
                delivery.Status,
                delivery.AttemptCount,
                delivery.MaxAttempts,
                delivery.ScheduledAt,
                delivery.DeliveredAt,
                delivery.FailedAt,
                delivery.LastErrorMessage,
                delivery.CreatedAt))
            .Take(5)
            .ToListAsync(ct);

        var deliveredCount = await _dbContext.NotificationDeliveries
            .AsNoTracking()
            .CountAsync(d => d.TenantId == tenantId && d.Status == NotificationDeliveryStatus.Delivered, ct);

        var failedDeliveryCount = await _dbContext.NotificationDeliveries
            .AsNoTracking()
            .CountAsync(d => d.TenantId == tenantId && d.Status == NotificationDeliveryStatus.Failed, ct);

        var skippedCount = await _dbContext.NotificationDeliveries
            .AsNoTracking()
            .CountAsync(d => d.TenantId == tenantId && d.Status == NotificationDeliveryStatus.Skipped, ct);

        var totalSent = deliveredCount + failedDeliveryCount + skippedCount;
        var last24Sent = await _dbContext.NotificationDeliveries
            .AsNoTracking()
            .CountAsync(d => d.TenantId == tenantId && d.DeliveredAt >= last24Hours, ct);

        var bySource = await _dbContext.Notifications.AsNoTracking()
            .Where(n => n.TenantId == tenantId)
            .GroupBy(n => n.SourceModule)
            .Select(g => new NotificationVolumeBySourceDto(g.Key, g.Count()))
            .ToListAsync(ct);

        var byChannel = await _dbContext.NotificationDeliveries.AsNoTracking()
            .Where(d => d.TenantId == tenantId)
            .GroupBy(d => d.Channel)
            .Select(g => new NotificationVolumeByChannelDto(g.Key, g.Count()))
            .ToListAsync(ct);

        var successRate = totalSent == 0
            ? 100d
            : Math.Round(deliveredCount * 100d / totalSent, 2);

        return Result.Success(new NotificationDashboardDto(
            new NotificationUnreadWidgetDto(unreadCount, recentInbox),
            new NotificationFailedDeliveriesWidgetDto(failedCount, failedLast24, recentFailed),
            new NotificationVolumeWidgetDto(totalSent, last24Sent, bySource, byChannel),
            new NotificationSuccessRateWidgetDto(successRate, deliveredCount, failedDeliveryCount, skippedCount)));
    }

    // Templates

    public async Task<Result<IReadOnlyList<NotificationTemplateListItemDto>>> GetTemplatesAsync(CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<NotificationTemplateListItemDto>>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return AccessDenied<IReadOnlyList<NotificationTemplateListItemDto>>();
        }

        var items = await _dbContext.NotificationTemplates
            .AsNoTracking()
            .Where(t => t.TenantId == tenantId && t.TemplateType == NotificationTemplateType.System)
            .OrderBy(t => t.Code)
            .Select(t => new NotificationTemplateListItemDto(
                t.Id, t.Code, t.Name, t.Subject, t.IsActive, t.CreatedAt))
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<NotificationTemplateListItemDto>>(items);
    }

    public async Task<Result<NotificationTemplateDetailDto>> GetTemplateByIdAsync(Guid templateId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<NotificationTemplateDetailDto>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return AccessDenied<NotificationTemplateDetailDto>();
        }

        var template = await _dbContext.NotificationTemplates
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == templateId, ct);

        if (template is null)
        {
            return Result.Failure<NotificationTemplateDetailDto>(
                Error.NotFound("Notifications.TemplateNotFound", "Notification template was not found."));
        }

        return Result.Success(new NotificationTemplateDetailDto(
            template.Id, template.Code, template.Name, template.Subject, template.Body,
            template.IsActive, template.CreatedAt, template.UpdatedAt));
    }

    public async Task<Result<Guid>> CreateTemplateAsync(CreateNotificationTemplateRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return ManageAccessDenied<Guid>();
        }

        var code = request.Code.Trim().ToLowerInvariant();
        if (await _dbContext.NotificationTemplates.AnyAsync(t => t.TenantId == tenantId && t.Code == code, ct))
        {
            return Result.Failure<Guid>(Error.Conflict("Notifications.TemplateCodeExists", "Template code already exists."));
        }

        try
        {
            var now = _dateTimeProvider.UtcNow;
            var template = NotificationTemplate.Create(
                tenantId,
                NotificationTemplateType.System,
                request.Code,
                request.Name,
                request.Subject,
                request.Body,
                userId,
                now);

            await _dbContext.NotificationTemplates.AddAsync(template, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(template.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Notifications.Invalid", ex.Message));
        }
    }

    public async Task<Result> UpdateTemplateAsync(Guid templateId, UpdateNotificationTemplateRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return ManageAccessDenied();
        }

        var template = await _dbContext.NotificationTemplates
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == templateId, ct);

        if (template is null)
        {
            return Result.Failure(Error.NotFound("Notifications.TemplateNotFound", "Notification template was not found."));
        }

        template.Update(request.Name, request.Subject, request.Body, request.IsActive, userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> DeleteTemplateAsync(Guid templateId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return ManageAccessDenied();
        }

        var template = await _dbContext.NotificationTemplates
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == templateId, ct);

        if (template is null)
        {
            return Result.Failure(Error.NotFound("Notifications.TemplateNotFound", "Notification template was not found."));
        }

        template.SoftDelete(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    // Private helpers

    private async Task SendViaChannelAsync(
        NotificationDelivery delivery,
        NotificationEntity notification,
        DateTimeOffset now,
        CancellationToken ct)
    {
        switch (delivery.Channel)
        {
            case NotificationChannelType.InApp:
                await _inAppSender.SendAsync(
                    delivery.Id,
                    delivery.TenantId,
                    delivery.UserId,
                    notification.Title,
                    notification.Summary,
                    notification.ActionUrl,
                    now,
                    ct);
                break;

            case NotificationChannelType.SignalR:
                await _signalRSender.SendNotificationAsync(
                    delivery.UserId,
                    new
                    {
                        notificationId = notification.Id,
                        deliveryId = delivery.Id,
                        notification.Title,
                        notification.Summary,
                        notification.Body,
                        notification.Priority,
                        notification.ActionUrl,
                        notification.SourceModule
                    },
                    ct);
                break;

            case NotificationChannelType.Email:
                await _emailSender.SendEmailAsync(delivery.UserId.ToString(), notification.Title, notification.Body, ct);
                break;

            case NotificationChannelType.Teams:
                await _teamsSender.SendAsync("stub-webhook", notification.Body, ct);
                break;

            case NotificationChannelType.Sms:
                await _smsSender.SendAsync(delivery.UserId.ToString(), notification.Body, ct);
                break;

            case NotificationChannelType.Webhook:
                await _webhookSender.SendAsync("stub-webhook", new { notification.Id, notification.Title, notification.Body }, ct);
                break;

            case NotificationChannelType.Push:
                await _pushSender.SendAsync(delivery.UserId, notification.Title, notification.Body, notification.ActionUrl, ct);
                break;

            default:
                throw new InvalidOperationException($"Unsupported channel: {delivery.Channel}");
        }
    }

    private async Task<Result> MutateInboxItemAsync(
        Guid inboxItemId,
        Action<NotificationInboxItem, DateTimeOffset, Guid> mutate,
        CancellationToken ct)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        var item = await _dbContext.NotificationInboxItems
            .FirstOrDefaultAsync(i => i.TenantId == tenantId && i.Id == inboxItemId, ct);

        if (item is null)
        {
            return Result.Failure(Error.NotFound("Notifications.InboxNotFound", "Inbox item was not found."));
        }

        var canManage = await HasManageAccessAsync(userId, tenantId, ct);
        if (!canManage && item.UserId != userId)
        {
            return AccessDenied();
        }

        mutate(item, _dateTimeProvider.UtcNow, userId);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    private async Task<NotificationInboxItemDto?> LoadInboxItemDtoAsync(Guid tenantId, Guid inboxItemId, CancellationToken ct) =>
        await (
            from inbox in _dbContext.NotificationInboxItems.AsNoTracking()
            join notification in _dbContext.Notifications.AsNoTracking() on inbox.NotificationId equals notification.Id
            where inbox.TenantId == tenantId && inbox.Id == inboxItemId
            select new NotificationInboxItemDto(
                inbox.Id,
                inbox.NotificationId,
                notification.Title,
                notification.Summary,
                notification.Body,
                notification.Priority,
                inbox.InboxState,
                inbox.IsPinned,
                notification.SourceModule,
                notification.ActionUrl,
                inbox.SnoozedUntil,
                inbox.ReadAt,
                inbox.CreatedAt))
            .FirstOrDefaultAsync(ct);

    private async Task UpdateNotificationStatusAsync(NotificationEntity notification, Guid actorId, CancellationToken ct)
    {
        var deliveries = await _dbContext.NotificationDeliveries
            .AsNoTracking()
            .Where(d => d.TenantId == notification.TenantId && d.NotificationId == notification.Id)
            .ToListAsync(ct);

        if (deliveries.Count == 0)
        {
            return;
        }

        var now = _dateTimeProvider.UtcNow;

        if (deliveries.All(d => d.Status == NotificationDeliveryStatus.Delivered))
        {
            notification.MarkDelivered(actorId, now);
        }
        else if (deliveries.Any(d => d.Status == NotificationDeliveryStatus.Delivered)
                 && deliveries.Any(d => d.Status is NotificationDeliveryStatus.Failed or NotificationDeliveryStatus.Retrying))
        {
            notification.MarkPartiallyDelivered(actorId, now);
        }
        else if (deliveries.All(d => d.Status == NotificationDeliveryStatus.Failed))
        {
            notification.MarkFailed(actorId, now);
        }

        await _unitOfWork.SaveChangesAsync(ct);
    }

    private async Task<NotificationUserPreference> GetOrCreatePreferenceEntityAsync(
        Guid tenantId,
        Guid userId,
        Guid actorId,
        DateTimeOffset now,
        CancellationToken ct)
    {
        var preference = await _dbContext.NotificationUserPreferences
            .FirstOrDefaultAsync(p => p.TenantId == tenantId && p.UserId == userId, ct);

        if (preference is not null)
        {
            return preference;
        }

        preference = NotificationUserPreference.CreateDefault(tenantId, userId, actorId, now);
        await _dbContext.NotificationUserPreferences.AddAsync(preference, ct);
        return preference;
    }

    private static IQueryable<NotificationEntity> ApplyNotificationFilter(
        IQueryable<NotificationEntity> query,
        NotificationSearchFilter filter)
    {
        if (filter.Status.HasValue)
        {
            query = query.Where(n => n.Status == filter.Status.Value);
        }

        if (filter.Priority.HasValue)
        {
            query = query.Where(n => n.Priority == filter.Priority.Value);
        }

        if (filter.SourceModule.HasValue)
        {
            query = query.Where(n => n.SourceModule == filter.SourceModule.Value);
        }

        if (filter.TypeId.HasValue)
        {
            query = query.Where(n => n.TypeId == filter.TypeId.Value);
        }

        if (filter.CategoryId.HasValue)
        {
            query = query.Where(n => n.CategoryId == filter.CategoryId.Value);
        }

        if (filter.From.HasValue)
        {
            query = query.Where(n => n.CreatedAt >= filter.From.Value);
        }

        if (filter.To.HasValue)
        {
            query = query.Where(n => n.CreatedAt <= filter.To.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Keywords))
        {
            var kw = filter.Keywords.Trim();
            query = query.Where(n =>
                EF.Functions.ILike(n.Title, $"%{kw}%") ||
                (n.Summary != null && EF.Functions.ILike(n.Summary, $"%{kw}%")));
        }

        return query;
    }

    private static NotificationDetailDto MapNotificationDetail(NotificationEntity notification) =>
        new(
            notification.Id,
            notification.Title,
            notification.Body,
            notification.Summary,
            notification.Priority,
            notification.Status,
            notification.TypeId,
            notification.CategoryId,
            notification.SourceModule,
            notification.SourceEventType,
            notification.SourceObjectType,
            notification.SourceObjectId,
            notification.TemplateCode,
            notification.CorrelationId,
            notification.ActionUrl,
            notification.MetadataJson,
            notification.ScheduledAt,
            notification.DeliveredAt,
            notification.Deliveries.Select(d => new NotificationDeliverySummaryDto(
                d.Id, d.UserId, d.Channel, d.Status, d.AttemptCount, d.DeliveredAt, d.LastErrorMessage)).ToList(),
            notification.CreatedAt,
            notification.UpdatedAt);

    private static NotificationUserPreferenceDto MapPreference(NotificationUserPreference preference) =>
        new(
            preference.Id,
            preference.UserId,
            ParseChannels(preference.EnabledChannelsJson),
            preference.DeliveryMode,
            preference.QuietHoursStart,
            preference.QuietHoursEnd,
            preference.WorkingDaysBitmask,
            preference.MinPriorityForInstant,
            preference.DigestTimeUtc,
            preference.IsActive);

    private static IReadOnlyList<NotificationChannelType> ResolveChannels(
        IReadOnlyList<NotificationChannelType>? requested,
        NotificationUserPreference preference)
    {
        if (requested is { Count: > 0 })
        {
            return requested;
        }

        if (!preference.IsActive)
        {
            return [NotificationChannelType.InApp];
        }

        return ParseChannels(preference.EnabledChannelsJson);
    }

    private static IReadOnlyList<NotificationChannelType> ParseChannels(string json)
    {
        try
        {
            var values = JsonSerializer.Deserialize<List<int>>(json) ?? [];
            return values.Select(v => (NotificationChannelType)v).Distinct().ToList();
        }
        catch (JsonException)
        {
            return [NotificationChannelType.InApp, NotificationChannelType.SignalR];
        }
    }

    private static string SerializeChannels(IReadOnlyList<NotificationChannelType> channels) =>
        JsonSerializer.Serialize(channels.Select(c => (int)c).Distinct().ToList());

    private static DateTimeOffset? ResolveDeliverySchedule(
        NotificationUserPreference preference,
        NotificationPriority priority,
        DateTimeOffset? requestedSchedule,
        DateTimeOffset now)
    {
        if (requestedSchedule.HasValue)
        {
            return requestedSchedule.Value;
        }

        if (!preference.IsActive)
        {
            return now;
        }

        return preference.DeliveryMode switch
        {
            NotificationDeliveryMode.Scheduled => now,
            NotificationDeliveryMode.Digest when preference.DigestTimeUtc.HasValue =>
                now.Date.Add(preference.DigestTimeUtc.Value),
            NotificationDeliveryMode.Digest => now.Date.AddDays(1),
            _ when priority < preference.MinPriorityForInstant => null,
            _ when IsQuietHours(preference, now) => now.AddHours(1),
            _ => now
        };
    }

    private static bool IsQuietHours(NotificationUserPreference preference, DateTimeOffset now)
    {
        if (!preference.QuietHoursStart.HasValue || !preference.QuietHoursEnd.HasValue)
        {
            return false;
        }

        var time = now.TimeOfDay;
        var start = preference.QuietHoursStart.Value;
        var end = preference.QuietHoursEnd.Value;

        return start <= end
            ? time >= start && time <= end
            : time >= start || time <= end;
    }

    private bool TryGetContext(out Guid tenantId, out Guid userId)
    {
        tenantId = _tenantContext.TenantId ?? Guid.Empty;
        userId = _currentUserContext.UserId ?? Guid.Empty;
        return tenantId != Guid.Empty && userId != Guid.Empty;
    }

    private Task<bool> HasReadAccessAsync(Guid userId, Guid tenantId, CancellationToken ct) =>
        HasAnyPermissionAsync(userId, tenantId, ct, ReadPermission, ManagePermission);

    private Task<bool> HasManageAccessAsync(Guid userId, Guid tenantId, CancellationToken ct) =>
        _permissionService.HasPermissionAsync(userId, tenantId, ManagePermission, ct);

    private Task<bool> HasPreferencesAccessAsync(Guid userId, Guid tenantId, CancellationToken ct) =>
        HasAnyPermissionAsync(userId, tenantId, ct, PreferencesPermission, ManagePermission);

    private async Task<bool> HasAnyPermissionAsync(
        Guid userId,
        Guid tenantId,
        CancellationToken ct,
        params string[] permissions)
    {
        foreach (var permission in permissions)
        {
            if (await _permissionService.HasPermissionAsync(userId, tenantId, permission, ct))
            {
                return true;
            }
        }

        return false;
    }

    private static Result TenantFailure() =>
        Result.Failure(Error.Validation("Admin.TenantRequired", "Tenant context is required."));

    private static Result ManageAccessDenied() =>
        Result.Failure(Error.Forbidden("Notifications.AccessDenied", "You do not have permission to manage notifications."));

    private static Result<T> ManageAccessDenied<T>() =>
        Result.Failure<T>(Error.Forbidden("Notifications.AccessDenied", "You do not have permission to manage notifications."));

    private static Result PreferencesAccessDenied() =>
        Result.Failure(Error.Forbidden("Notifications.PreferencesDenied", "You do not have permission to manage notification preferences."));

    private static Result<T> PreferencesAccessDenied<T>() =>
        Result.Failure<T>(Error.Forbidden("Notifications.PreferencesDenied", "You do not have permission to manage notification preferences."));

    private static Result AccessDenied() =>
        Result.Failure(Error.Forbidden("Notifications.AccessDenied", "You do not have access to notifications."));

    private static Result<T> AccessDenied<T>() =>
        Result.Failure<T>(Error.Forbidden("Notifications.AccessDenied", "You do not have access to notifications."));
}
