using System.Text.Json;
using EOP.Application.Meetings.AgendaMinutes;
using EOP.Application.Meetings.AgendaMinutes.Models;
using EOP.BuildingBlocks.Authorization;
using EOP.BuildingBlocks.Context;
using EOP.BuildingBlocks.Persistence;
using EOP.BuildingBlocks.Time;
using EOP.Domain.Meetings.Entities;
using EOP.Domain.Meetings.Enums;
using EOP.Infrastructure.Administration;
using EOP.Infrastructure.Persistence;
using EOP.SharedKernel.Exceptions;
using EOP.SharedKernel.Results;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Meetings;

internal sealed class AgendaMinutesService : IAgendaMinutesService
{
    private const string AgendaReadPermission = "meetings.agenda.read";
    private const string AgendaManagePermission = "meetings.agenda.manage";
    private const string MinutesReadPermission = "meetings.minutes.read";
    private const string MinutesManagePermission = "meetings.minutes.manage";
    private const string SessionManagePermission = "meetings.session.manage";

    private readonly ApplicationDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IUnitOfWork _unitOfWork;
    private readonly MeetingAuthorizationHelper _authorization;
    private readonly IPermissionService _permissionService;

    public AgendaMinutesService(
        ApplicationDbContext dbContext,
        ITenantContext tenantContext,
        ICurrentUserContext currentUserContext,
        IDateTimeProvider dateTimeProvider,
        IUnitOfWork unitOfWork,
        MeetingAuthorizationHelper authorization,
        IPermissionService permissionService)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
        _dateTimeProvider = dateTimeProvider;
        _unitOfWork = unitOfWork;
        _authorization = authorization;
        _permissionService = permissionService;
    }

    public async Task<Result<IReadOnlyList<AgendaItemDto>>> GetAgendaItemsAsync(Guid meetingId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<AgendaItemDto>>();
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure<IReadOnlyList<AgendaItemDto>>(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await CanReadAgendaAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure<IReadOnlyList<AgendaItemDto>>(Error.Forbidden("Meetings.AccessDenied", "You do not have access to this meeting agenda."));
        }

        var canManage = await CanManageAgendaAsync(meeting, userId, tenantId, ct);
        var items = await WithAgendaDetails(_dbContext.AgendaItems)
            .Where(item => item.MeetingId == meetingId)
            .OrderBy(item => item.OrderIndex)
            .ToListAsync(ct);

        var visible = items
            .Where(item => item.CanBeViewedBy(userId, canManage))
            .Select(MapAgendaItem)
            .ToList();

        return Result.Success<IReadOnlyList<AgendaItemDto>>(visible);
    }

    public async Task<Result<AgendaItemDto>> GetAgendaItemByIdAsync(Guid meetingId, Guid itemId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<AgendaItemDto>();
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure<AgendaItemDto>(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await CanReadAgendaAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure<AgendaItemDto>(Error.Forbidden("Meetings.AccessDenied", "You do not have access to this meeting agenda."));
        }

        var item = await WithAgendaDetails(_dbContext.AgendaItems)
            .FirstOrDefaultAsync(i => i.MeetingId == meetingId && i.Id == itemId, ct);

        if (item is null)
        {
            return Result.Failure<AgendaItemDto>(Error.NotFound("Agenda.NotFound", "Agenda item was not found."));
        }

        var canManage = await CanManageAgendaAsync(meeting, userId, tenantId, ct);
        if (!item.CanBeViewedBy(userId, canManage))
        {
            return Result.Failure<AgendaItemDto>(Error.Forbidden("Agenda.AccessDenied", "You do not have access to this agenda item."));
        }

        return Result.Success(MapAgendaItem(item));
    }

    public async Task<Result<Guid>> CreateAgendaItemAsync(Guid meetingId, CreateAgendaItemRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await CanManageAgendaAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure<Guid>(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to manage this meeting agenda."));
        }

        var timestamp = _dateTimeProvider.UtcNow;

        try
        {
            var item = AgendaItem.Create(
                tenantId,
                meetingId,
                request.Title,
                request.OrderIndex,
                userId,
                userId,
                timestamp,
                request.Notes,
                request.EstimatedDurationMinutes,
                request.ParentAgendaItemId,
                request.DepartmentId,
                request.CategoryId,
                request.IsPrivate);

            if (request.TagIds is not null)
            {
                item.SyncTags(request.TagIds, userId, timestamp);
            }

            SyncPrivateViewers(item, request.PrivateViewerUserIds, userId, timestamp);

            await _dbContext.AgendaItems.AddAsync(item, ct);
            await RecordTimelineAsync(
                tenantId, meetingId, TimelineEventType.MinutesUpdated,
                $"Agenda item created: {item.Title}", userId, timestamp, item.Id, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success(item.Id);
        }
        catch (DomainException exception)
        {
            return Result.Failure<Guid>(Error.Validation("Agenda.Validation", exception.Message));
        }
    }

    public async Task<Result> UpdateAgendaItemAsync(Guid meetingId, Guid itemId, UpdateAgendaItemRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await CanManageAgendaAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to manage this meeting agenda."));
        }

        var item = await WithAgendaDetails(_dbContext.AgendaItems)
            .FirstOrDefaultAsync(i => i.MeetingId == meetingId && i.Id == itemId, ct);

        if (item is null)
        {
            return Result.Failure(Error.NotFound("Agenda.NotFound", "Agenda item was not found."));
        }

        var timestamp = _dateTimeProvider.UtcNow;

        try
        {
            item.Update(
                request.Title,
                request.Notes,
                request.EstimatedDurationMinutes,
                request.OwnerUserId,
                request.DepartmentId,
                request.CategoryId,
                request.IsPrivate,
                userId,
                timestamp);

            if (request.TagIds is not null)
            {
                item.SyncTags(request.TagIds, userId, timestamp);
            }

            SyncPrivateViewers(item, request.PrivateViewerUserIds, userId, timestamp);

            await RecordTimelineAsync(
                tenantId, meetingId, TimelineEventType.MinutesUpdated,
                $"Agenda item updated: {item.Title}", userId, timestamp, item.Id, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException exception)
        {
            return Result.Failure(Error.Validation("Agenda.Validation", exception.Message));
        }
    }

    public async Task<Result> DeleteAgendaItemAsync(Guid meetingId, Guid itemId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await CanManageAgendaAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to manage this meeting agenda."));
        }

        var item = await _dbContext.AgendaItems
            .FirstOrDefaultAsync(i => i.MeetingId == meetingId && i.Id == itemId, ct);

        if (item is null)
        {
            return Result.Failure(Error.NotFound("Agenda.NotFound", "Agenda item was not found."));
        }

        var timestamp = _dateTimeProvider.UtcNow;
        item.SoftDelete(userId, timestamp);

        await RecordTimelineAsync(
            tenantId, meetingId, TimelineEventType.MinutesUpdated,
            $"Agenda item deleted: {item.Title}", userId, timestamp, item.Id, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> ReorderAgendaItemsAsync(Guid meetingId, ReorderAgendaItemsRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await CanManageAgendaAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to manage this meeting agenda."));
        }

        var itemIds = request.Items.Select(i => i.AgendaItemId).ToHashSet();
        var items = await _dbContext.AgendaItems
            .Where(i => i.MeetingId == meetingId && itemIds.Contains(i.Id))
            .ToListAsync(ct);

        if (items.Count != request.Items.Count)
        {
            return Result.Failure(Error.Validation("Agenda.Validation", "One or more agenda items were not found."));
        }

        var timestamp = _dateTimeProvider.UtcNow;
        foreach (var entry in request.Items)
        {
            var item = items.First(i => i.Id == entry.AgendaItemId);
            item.SetOrder(entry.OrderIndex, userId, timestamp);
        }

        await RecordTimelineAsync(
            tenantId, meetingId, TimelineEventType.MinutesUpdated,
            "Agenda items reordered", userId, timestamp, null, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> StartAgendaItemAsync(Guid meetingId, Guid itemId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await CanManageSessionAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to manage this meeting session."));
        }

        var item = await _dbContext.AgendaItems
            .FirstOrDefaultAsync(i => i.MeetingId == meetingId && i.Id == itemId, ct);

        if (item is null)
        {
            return Result.Failure(Error.NotFound("Agenda.NotFound", "Agenda item was not found."));
        }

        var timestamp = _dateTimeProvider.UtcNow;

        try
        {
            item.Start(userId, timestamp);
            var session = await GetOrCreateSessionAsync(tenantId, meetingId, userId, timestamp, ct);
            session.SetCurrentAgendaItem(itemId, userId, timestamp);

            await RecordTimelineAsync(
                tenantId, meetingId, TimelineEventType.AgendaStarted,
                $"Agenda item started: {item.Title}", userId, timestamp, itemId, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException exception)
        {
            return Result.Failure(Error.Validation("Agenda.Validation", exception.Message));
        }
    }

    public async Task<Result> FinishAgendaItemAsync(Guid meetingId, Guid itemId, int? actualDurationMinutes, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await CanManageSessionAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to manage this meeting session."));
        }

        var item = await _dbContext.AgendaItems
            .FirstOrDefaultAsync(i => i.MeetingId == meetingId && i.Id == itemId, ct);

        if (item is null)
        {
            return Result.Failure(Error.NotFound("Agenda.NotFound", "Agenda item was not found."));
        }

        var timestamp = _dateTimeProvider.UtcNow;

        try
        {
            item.Finish(actualDurationMinutes, userId, timestamp);

            var session = await _dbContext.MeetingLiveSessions
                .FirstOrDefaultAsync(s => s.MeetingId == meetingId, ct);

            if (session is not null && session.CurrentAgendaItemId == itemId)
            {
                session.SetCurrentAgendaItem(null, userId, timestamp);
            }

            await RecordTimelineAsync(
                tenantId, meetingId, TimelineEventType.AgendaFinished,
                $"Agenda item finished: {item.Title}", userId, timestamp, itemId, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException exception)
        {
            return Result.Failure(Error.Validation("Agenda.Validation", exception.Message));
        }
    }

    public async Task<Result<Guid>> AddAgendaAttachmentAsync(
        Guid meetingId,
        Guid itemId,
        AttachmentKind kind,
        string name,
        string? url,
        string? storageKey,
        string? contentType,
        long? sizeInBytes,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await CanManageAgendaAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure<Guid>(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to manage this meeting agenda."));
        }

        var item = await WithAgendaDetails(_dbContext.AgendaItems)
            .FirstOrDefaultAsync(i => i.MeetingId == meetingId && i.Id == itemId, ct);

        if (item is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Agenda.NotFound", "Agenda item was not found."));
        }

        var timestamp = _dateTimeProvider.UtcNow;

        try
        {
            var attachment = item.AddAttachment(kind, name, url, storageKey, contentType, sizeInBytes, userId, timestamp);
            await RecordTimelineAsync(
                tenantId, meetingId, TimelineEventType.MinutesUpdated,
                $"Attachment added to agenda item: {item.Title}", userId, timestamp, itemId, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(attachment.Id);
        }
        catch (DomainException exception)
        {
            return Result.Failure<Guid>(Error.Validation("Agenda.Validation", exception.Message));
        }
    }

    public async Task<Result<IReadOnlyList<AgendaCategoryDto>>> GetAgendaCategoriesAsync(CancellationToken ct = default)
    {
        if (!TryGetTenant(out _))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<AgendaCategoryDto>>();
        }

        var categories = await _dbContext.AgendaCategories
            .OrderBy(c => c.Name)
            .Select(c => new AgendaCategoryDto(c.Id, c.Name, c.Code, c.Color, c.IsActive))
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<AgendaCategoryDto>>(categories);
    }

    public async Task<Result<IReadOnlyList<AgendaTagDto>>> GetAgendaTagsAsync(CancellationToken ct = default)
    {
        if (!TryGetTenant(out _))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<AgendaTagDto>>();
        }

        var tags = await _dbContext.AgendaTags
            .OrderBy(t => t.Name)
            .Select(t => new AgendaTagDto(t.Id, t.Name, t.Color))
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<AgendaTagDto>>(tags);
    }

    public async Task<Result<IReadOnlyList<AgendaTemplateDto>>> GetAgendaTemplatesAsync(CancellationToken ct = default)
    {
        if (!TryGetTenant(out _))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<AgendaTemplateDto>>();
        }

        var templates = await _dbContext.AgendaTemplates
            .OrderBy(t => t.Name)
            .Select(t => new AgendaTemplateDto(t.Id, t.Name, t.Description, t.Status, t.Items.Count))
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<AgendaTemplateDto>>(templates);
    }

    public async Task<Result<Guid>> ApplyAgendaTemplateAsync(Guid meetingId, Guid templateId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await CanManageAgendaAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure<Guid>(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to manage this meeting agenda."));
        }

        var template = await _dbContext.AgendaTemplates
            .Include(t => t.Items)
            .FirstOrDefaultAsync(t => t.Id == templateId, ct);

        if (template is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Agenda.TemplateNotFound", "Agenda template was not found."));
        }

        var timestamp = _dateTimeProvider.UtcNow;
        var maxOrder = await _dbContext.AgendaItems
            .Where(i => i.MeetingId == meetingId)
            .MaxAsync(i => (int?)i.OrderIndex, ct) ?? -1;

        Guid? firstItemId = null;

        foreach (var templateItem in template.Items.OrderBy(i => i.OrderIndex))
        {
            maxOrder++;
            var item = AgendaItem.Create(
                tenantId,
                meetingId,
                templateItem.Title,
                maxOrder,
                userId,
                userId,
                timestamp,
                estimatedDurationMinutes: templateItem.EstimatedDurationMinutes,
                categoryId: templateItem.CategoryId);
            firstItemId ??= item.Id;
            await _dbContext.AgendaItems.AddAsync(item, ct);
        }

        await RecordTimelineAsync(
            tenantId, meetingId, TimelineEventType.MinutesUpdated,
            $"Agenda template applied: {template.Name}", userId, timestamp, firstItemId, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success(templateId);
    }

    public async Task<Result<MeetingSessionDto>> GetSessionAsync(Guid meetingId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<MeetingSessionDto>();
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure<MeetingSessionDto>(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await CanReadAgendaAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure<MeetingSessionDto>(Error.Forbidden("Meetings.AccessDenied", "You do not have access to this meeting session."));
        }

        var session = await _dbContext.MeetingLiveSessions
            .FirstOrDefaultAsync(s => s.MeetingId == meetingId, ct);

        if (session is null)
        {
            return Result.Failure<MeetingSessionDto>(Error.NotFound("Session.NotFound", "Meeting session was not found."));
        }

        return Result.Success(MapSession(session));
    }

    public async Task<Result<Guid>> StartSessionAsync(Guid meetingId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await CanManageSessionAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure<Guid>(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to manage this meeting session."));
        }

        var timestamp = _dateTimeProvider.UtcNow;

        try
        {
            var session = await GetOrCreateSessionAsync(tenantId, meetingId, userId, timestamp, ct);
            session.Start(userId, timestamp);

            await RecordTimelineAsync(
                tenantId, meetingId, TimelineEventType.MeetingStarted,
                "Meeting session started", userId, timestamp, session.Id, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success(session.Id);
        }
        catch (DomainException exception)
        {
            return Result.Failure<Guid>(Error.Validation("Session.Validation", exception.Message));
        }
    }

    public async Task<Result> PauseSessionAsync(Guid meetingId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await CanManageSessionAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to manage this meeting session."));
        }

        var session = await _dbContext.MeetingLiveSessions
            .FirstOrDefaultAsync(s => s.MeetingId == meetingId, ct);

        if (session is null)
        {
            return Result.Failure(Error.NotFound("Session.NotFound", "Meeting session was not found."));
        }

        var timestamp = _dateTimeProvider.UtcNow;

        try
        {
            session.Pause(userId, timestamp);
            await RecordTimelineAsync(
                tenantId, meetingId, TimelineEventType.MeetingPaused,
                "Meeting session paused", userId, timestamp, session.Id, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException exception)
        {
            return Result.Failure(Error.Validation("Session.Validation", exception.Message));
        }
    }

    public async Task<Result> ResumeSessionAsync(Guid meetingId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await CanManageSessionAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to manage this meeting session."));
        }

        var session = await _dbContext.MeetingLiveSessions
            .FirstOrDefaultAsync(s => s.MeetingId == meetingId, ct);

        if (session is null)
        {
            return Result.Failure(Error.NotFound("Session.NotFound", "Meeting session was not found."));
        }

        var timestamp = _dateTimeProvider.UtcNow;

        try
        {
            session.Resume(userId, timestamp);
            await RecordTimelineAsync(
                tenantId, meetingId, TimelineEventType.MeetingResumed,
                "Meeting session resumed", userId, timestamp, session.Id, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException exception)
        {
            return Result.Failure(Error.Validation("Session.Validation", exception.Message));
        }
    }

    public async Task<Result> FinishSessionAsync(Guid meetingId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await CanManageSessionAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to manage this meeting session."));
        }

        var timestamp = _dateTimeProvider.UtcNow;

        try
        {
            var session = await GetOrCreateSessionAsync(tenantId, meetingId, userId, timestamp, ct);
            session.Finish(userId, timestamp);

            await RecordTimelineAsync(
                tenantId, meetingId, TimelineEventType.MeetingFinished,
                "Meeting session finished", userId, timestamp, session.Id, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException exception)
        {
            return Result.Failure(Error.Validation("Session.Validation", exception.Message));
        }
    }

    public async Task<Result<MeetingMinutesDto>> GetMinutesAsync(Guid meetingId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<MeetingMinutesDto>();
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure<MeetingMinutesDto>(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await CanReadMinutesAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure<MeetingMinutesDto>(Error.Forbidden("Meetings.AccessDenied", "You do not have access to meeting minutes."));
        }

        var minutes = await WithMinutesDetails(_dbContext.MeetingMinutes)
            .FirstOrDefaultAsync(m => m.MeetingId == meetingId, ct);

        if (minutes is null)
        {
            return Result.Failure<MeetingMinutesDto>(Error.NotFound("Minutes.NotFound", "Meeting minutes were not found."));
        }

        return Result.Success(MapMinutes(minutes));
    }

    public async Task<Result<Guid>> EnsureMinutesAsync(Guid meetingId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await CanManageMinutesAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure<Guid>(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to manage meeting minutes."));
        }

        var existing = await _dbContext.MeetingMinutes
            .FirstOrDefaultAsync(m => m.MeetingId == meetingId, ct);

        if (existing is not null)
        {
            return Result.Success(existing.Id);
        }

        var timestamp = _dateTimeProvider.UtcNow;
        var minutes = MeetingMinutes.Create(tenantId, meetingId, userId, timestamp);
        await _dbContext.MeetingMinutes.AddAsync(minutes, ct);

        await RecordTimelineAsync(
            tenantId, meetingId, TimelineEventType.MinutesUpdated,
            "Meeting minutes created", userId, timestamp, minutes.Id, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success(minutes.Id);
    }

    public async Task<Result<Guid>> AddMinutesSectionAsync(Guid meetingId, CreateMinutesSectionRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await CanManageMinutesAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure<Guid>(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to manage meeting minutes."));
        }

        var minutes = await WithMinutesDetails(_dbContext.MeetingMinutes)
            .FirstOrDefaultAsync(m => m.MeetingId == meetingId, ct);

        if (minutes is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Minutes.NotFound", "Meeting minutes were not found."));
        }

        var timestamp = _dateTimeProvider.UtcNow;

        try
        {
            var section = minutes.AddSection(
                request.Title,
                request.ContentHtml,
                request.OrderIndex,
                request.AgendaItemId,
                userId,
                timestamp);

            await RecordTimelineAsync(
                tenantId, meetingId, TimelineEventType.MinutesUpdated,
                $"Minutes section added: {section.Title}", userId, timestamp, section.Id, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(section.Id);
        }
        catch (DomainException exception)
        {
            return Result.Failure<Guid>(Error.Validation("Minutes.Validation", exception.Message));
        }
    }

    public async Task<Result> UpdateMinutesSectionAsync(
        Guid meetingId,
        Guid sectionId,
        UpdateMinutesSectionRequest request,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await CanManageMinutesAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to manage meeting minutes."));
        }

        var minutes = await WithMinutesDetails(_dbContext.MeetingMinutes)
            .FirstOrDefaultAsync(m => m.MeetingId == meetingId, ct);

        if (minutes is null)
        {
            return Result.Failure(Error.NotFound("Minutes.NotFound", "Meeting minutes were not found."));
        }

        var timestamp = _dateTimeProvider.UtcNow;

        try
        {
            minutes.UpdateSection(sectionId, request.Title, request.ContentHtml, request.AgendaItemId, userId, timestamp);
            await RecordTimelineAsync(
                tenantId, meetingId, TimelineEventType.MinutesUpdated,
                $"Minutes section updated: {request.Title}", userId, timestamp, sectionId, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException exception)
        {
            return Result.Failure(Error.Validation("Minutes.Validation", exception.Message));
        }
    }

    public async Task<Result> DeleteMinutesSectionAsync(Guid meetingId, Guid sectionId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await CanManageMinutesAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to manage meeting minutes."));
        }

        var minutes = await WithMinutesDetails(_dbContext.MeetingMinutes)
            .FirstOrDefaultAsync(m => m.MeetingId == meetingId, ct);

        if (minutes is null)
        {
            return Result.Failure(Error.NotFound("Minutes.NotFound", "Meeting minutes were not found."));
        }

        var timestamp = _dateTimeProvider.UtcNow;

        try
        {
            minutes.RemoveSection(sectionId, userId, timestamp);
            await RecordTimelineAsync(
                tenantId, meetingId, TimelineEventType.MinutesUpdated,
                "Minutes section deleted", userId, timestamp, sectionId, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException exception)
        {
            return Result.Failure(Error.Validation("Minutes.Validation", exception.Message));
        }
    }

    public async Task<Result> AutoSaveMinutesAsync(Guid meetingId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await CanManageMinutesAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to manage meeting minutes."));
        }

        var minutes = await _dbContext.MeetingMinutes
            .FirstOrDefaultAsync(m => m.MeetingId == meetingId, ct);

        if (minutes is null)
        {
            return Result.Failure(Error.NotFound("Minutes.NotFound", "Meeting minutes were not found."));
        }

        var timestamp = _dateTimeProvider.UtcNow;

        try
        {
            minutes.AutoSave(userId, timestamp);
            await RecordTimelineAsync(
                tenantId, meetingId, TimelineEventType.MinutesUpdated,
                "Meeting minutes auto-saved", userId, timestamp, minutes.Id, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException exception)
        {
            return Result.Failure(Error.Validation("Minutes.Validation", exception.Message));
        }
    }

    public async Task<Result> PublishMinutesAsync(Guid meetingId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await CanManageMinutesAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to manage meeting minutes."));
        }

        var minutes = await WithMinutesDetails(_dbContext.MeetingMinutes)
            .FirstOrDefaultAsync(m => m.MeetingId == meetingId, ct);

        if (minutes is null)
        {
            return Result.Failure(Error.NotFound("Minutes.NotFound", "Meeting minutes were not found."));
        }

        var timestamp = _dateTimeProvider.UtcNow;

        try
        {
            var version = minutes.Publish(userId, timestamp);
            await RecordTimelineAsync(
                tenantId, meetingId, TimelineEventType.MinutesUpdated,
                $"Meeting minutes published (version {version.VersionNumber})", userId, timestamp, version.Id, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException exception)
        {
            return Result.Failure(Error.Validation("Minutes.Validation", exception.Message));
        }
    }

    public async Task<Result<IReadOnlyList<MinutesVersionDto>>> GetMinutesVersionsAsync(Guid meetingId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<MinutesVersionDto>>();
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure<IReadOnlyList<MinutesVersionDto>>(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await CanReadMinutesAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure<IReadOnlyList<MinutesVersionDto>>(Error.Forbidden("Meetings.AccessDenied", "You do not have access to meeting minutes."));
        }

        var minutes = await _dbContext.MeetingMinutes
            .FirstOrDefaultAsync(m => m.MeetingId == meetingId, ct);

        if (minutes is null)
        {
            return Result.Failure<IReadOnlyList<MinutesVersionDto>>(Error.NotFound("Minutes.NotFound", "Meeting minutes were not found."));
        }

        var versions = await _dbContext.MinutesVersions
            .Where(v => v.MinutesId == minutes.Id)
            .OrderByDescending(v => v.VersionNumber)
            .Select(v => new MinutesVersionDto(v.Id, v.VersionNumber, v.CreatedAt))
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<MinutesVersionDto>>(versions);
    }

    public async Task<Result> RestoreMinutesVersionAsync(Guid meetingId, Guid versionId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await CanManageMinutesAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to manage meeting minutes."));
        }

        var minutes = await WithMinutesDetails(_dbContext.MeetingMinutes)
            .FirstOrDefaultAsync(m => m.MeetingId == meetingId, ct);

        if (minutes is null)
        {
            return Result.Failure(Error.NotFound("Minutes.NotFound", "Meeting minutes were not found."));
        }

        var version = await _dbContext.MinutesVersions
            .FirstOrDefaultAsync(v => v.Id == versionId && v.MinutesId == minutes.Id, ct);

        if (version is null)
        {
            return Result.Failure(Error.NotFound("Minutes.VersionNotFound", "Minutes version was not found."));
        }

        var timestamp = _dateTimeProvider.UtcNow;

        try
        {
            var snapshots = JsonSerializer.Deserialize<List<MinutesSectionSnapshot>>(version.SnapshotJson)
                ?? throw new DomainException("Invalid minutes version snapshot.");

            minutes.RestoreVersion(snapshots, userId, timestamp);
            await RecordTimelineAsync(
                tenantId, meetingId, TimelineEventType.MinutesUpdated,
                $"Meeting minutes restored to version {version.VersionNumber}", userId, timestamp, versionId, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException exception)
        {
            return Result.Failure(Error.Validation("Minutes.Validation", exception.Message));
        }
    }

    public async Task<Result<Guid>> AddSpeakerNoteAsync(
        Guid meetingId,
        Guid sectionId,
        AddSpeakerNoteRequest request,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await CanManageMinutesAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure<Guid>(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to manage meeting minutes."));
        }

        var section = await FindMinutesSectionAsync(meetingId, sectionId, ct);
        if (section is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Minutes.SectionNotFound", "Minutes section was not found."));
        }

        var timestamp = _dateTimeProvider.UtcNow;

        try
        {
            var entry = section.AddSpeakerNote(request.SpeakerUserId, request.Note, request.NotedAt, userId, timestamp);
            await RecordTimelineAsync(
                tenantId, meetingId, TimelineEventType.MinutesUpdated,
                "Speaker note added", userId, timestamp, sectionId, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(entry.Id);
        }
        catch (DomainException exception)
        {
            return Result.Failure<Guid>(Error.Validation("Minutes.Validation", exception.Message));
        }
    }

    public async Task<Result<Guid>> AddMinutesCommentAsync(
        Guid meetingId,
        Guid sectionId,
        AddMinutesCommentRequest request,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await CanManageMinutesAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure<Guid>(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to manage meeting minutes."));
        }

        var section = await FindMinutesSectionAsync(meetingId, sectionId, ct);
        if (section is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Minutes.SectionNotFound", "Minutes section was not found."));
        }

        var timestamp = _dateTimeProvider.UtcNow;

        try
        {
            var comment = section.AddComment(request.Content, request.MentionedUserId, userId, timestamp);
            await RecordTimelineAsync(
                tenantId, meetingId, TimelineEventType.MinutesUpdated,
                "Minutes comment added", userId, timestamp, sectionId, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(comment.Id);
        }
        catch (DomainException exception)
        {
            return Result.Failure<Guid>(Error.Validation("Minutes.Validation", exception.Message));
        }
    }

    public async Task<Result<IReadOnlyList<DiscussionItemDto>>> GetDiscussionsAsync(Guid meetingId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<DiscussionItemDto>>();
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure<IReadOnlyList<DiscussionItemDto>>(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await _authorization.CanReadMeetingAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure<IReadOnlyList<DiscussionItemDto>>(Error.Forbidden("Meetings.AccessDenied", "You do not have access to this meeting."));
        }

        var discussions = await _dbContext.DiscussionItems
            .Include(d => d.Participants)
            .Where(d => d.MeetingId == meetingId)
            .OrderBy(d => d.Title)
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<DiscussionItemDto>>(discussions.Select(MapDiscussion).ToList());
    }

    public async Task<Result<Guid>> CreateDiscussionAsync(Guid meetingId, CreateDiscussionRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await _authorization.CanManageMeetingAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure<Guid>(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to manage this meeting."));
        }

        var timestamp = _dateTimeProvider.UtcNow;

        try
        {
            var discussion = DiscussionItem.Create(
                tenantId,
                meetingId,
                request.Title,
                userId,
                timestamp,
                request.AgendaItemId,
                request.Summary);

            if (request.ParticipantUserIds is not null)
            {
                foreach (var participantId in request.ParticipantUserIds.Distinct())
                {
                    discussion.AddParticipant(participantId, userId, timestamp);
                }
            }

            await _dbContext.DiscussionItems.AddAsync(discussion, ct);
            await RecordTimelineAsync(
                tenantId, meetingId, TimelineEventType.DiscussionCreated,
                $"Discussion created: {discussion.Title}", userId, timestamp, discussion.Id, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(discussion.Id);
        }
        catch (DomainException exception)
        {
            return Result.Failure<Guid>(Error.Validation("Discussion.Validation", exception.Message));
        }
    }

    public async Task<Result> UpdateDiscussionAsync(
        Guid meetingId,
        Guid discussionId,
        UpdateDiscussionRequest request,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await _authorization.CanManageMeetingAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to manage this meeting."));
        }

        var discussion = await _dbContext.DiscussionItems
            .FirstOrDefaultAsync(d => d.MeetingId == meetingId && d.Id == discussionId, ct);

        if (discussion is null)
        {
            return Result.Failure(Error.NotFound("Discussion.NotFound", "Discussion was not found."));
        }

        var timestamp = _dateTimeProvider.UtcNow;

        try
        {
            discussion.Update(request.Title, request.Summary, request.Status, userId, timestamp);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException exception)
        {
            return Result.Failure(Error.Validation("Discussion.Validation", exception.Message));
        }
    }

    public async Task<Result<Guid>> CreatePendingDecisionAsync(
        Guid meetingId,
        CreatePendingDecisionRequest request,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await CanManageMinutesAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure<Guid>(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to create pending decisions."));
        }

        if (request.MinutesSectionId.HasValue &&
            await FindMinutesSectionAsync(meetingId, request.MinutesSectionId.Value, ct) is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Minutes.SectionNotFound", "Minutes section was not found."));
        }

        var timestamp = _dateTimeProvider.UtcNow;

        try
        {
            var decision = PendingDecision.Create(
                tenantId,
                meetingId,
                request.Title,
                userId,
                timestamp,
                request.Description,
                request.MinutesSectionId,
                request.DiscussionItemId);

            await _dbContext.PendingDecisions.AddAsync(decision, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(decision.Id);
        }
        catch (DomainException exception)
        {
            return Result.Failure<Guid>(Error.Validation("Foundation.Validation", exception.Message));
        }
    }

    public async Task<Result<IReadOnlyList<PendingDecisionDto>>> GetPendingDecisionsAsync(Guid meetingId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<PendingDecisionDto>>();
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure<IReadOnlyList<PendingDecisionDto>>(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await CanReadMinutesAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure<IReadOnlyList<PendingDecisionDto>>(Error.Forbidden("Meetings.AccessDenied", "You do not have access to pending decisions."));
        }

        var decisions = await _dbContext.PendingDecisions
            .Where(d => d.MeetingId == meetingId)
            .OrderBy(d => d.Title)
            .Select(d => new PendingDecisionDto(
                d.Id, d.MeetingId, d.Title, d.Description, d.Status, d.MinutesSectionId, d.DiscussionItemId))
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<PendingDecisionDto>>(decisions);
    }

    public async Task<Result<Guid>> CreatePendingActionItemAsync(
        Guid meetingId,
        CreatePendingActionItemRequest request,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await CanManageMinutesAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure<Guid>(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to create pending action items."));
        }

        if (request.MinutesSectionId.HasValue &&
            await FindMinutesSectionAsync(meetingId, request.MinutesSectionId.Value, ct) is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Minutes.SectionNotFound", "Minutes section was not found."));
        }

        var timestamp = _dateTimeProvider.UtcNow;

        try
        {
            var actionItem = PendingActionItem.Create(
                tenantId,
                meetingId,
                request.Title,
                userId,
                timestamp,
                request.Description,
                request.ResponsibleUserId,
                request.DueDate,
                request.Priority,
                request.MinutesSectionId);

            await _dbContext.PendingActionItems.AddAsync(actionItem, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(actionItem.Id);
        }
        catch (DomainException exception)
        {
            return Result.Failure<Guid>(Error.Validation("Foundation.Validation", exception.Message));
        }
    }

    public async Task<Result<IReadOnlyList<PendingActionItemDto>>> GetPendingActionItemsAsync(Guid meetingId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<PendingActionItemDto>>();
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure<IReadOnlyList<PendingActionItemDto>>(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await CanReadMinutesAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure<IReadOnlyList<PendingActionItemDto>>(Error.Forbidden("Meetings.AccessDenied", "You do not have access to pending action items."));
        }

        var items = await _dbContext.PendingActionItems
            .Where(a => a.MeetingId == meetingId)
            .OrderBy(a => a.Title)
            .Select(a => new PendingActionItemDto(
                a.Id, a.MeetingId, a.Title, a.Description,
                a.ResponsibleUserId, a.DueDate, a.Priority, a.Status, a.MinutesSectionId))
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<PendingActionItemDto>>(items);
    }

    public async Task<Result<IReadOnlyList<TimelineEventDto>>> GetTimelineAsync(Guid meetingId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<TimelineEventDto>>();
        }

        var meeting = await GetMeetingAsync(meetingId, ct);
        if (meeting is null)
        {
            return Result.Failure<IReadOnlyList<TimelineEventDto>>(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await _authorization.CanReadMeetingAsync(meeting, userId, tenantId, ct))
        {
            return Result.Failure<IReadOnlyList<TimelineEventDto>>(Error.Forbidden("Meetings.AccessDenied", "You do not have access to this meeting."));
        }

        var events = await _dbContext.MeetingTimelineEvents
            .Where(e => e.MeetingId == meetingId)
            .OrderByDescending(e => e.OccurredAt)
            .Select(e => new TimelineEventDto(
                e.Id, e.EventType, e.Description, e.OccurredAt, e.RelatedEntityId, e.ActorUserId))
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<TimelineEventDto>>(events);
    }

    private async Task<Meeting?> GetMeetingAsync(Guid meetingId, CancellationToken ct) =>
        await _dbContext.Meetings.FirstOrDefaultAsync(m => m.Id == meetingId, ct);

    private async Task<MeetingLiveSession> GetOrCreateSessionAsync(
        Guid tenantId,
        Guid meetingId,
        Guid userId,
        DateTimeOffset timestamp,
        CancellationToken ct)
    {
        var session = await _dbContext.MeetingLiveSessions
            .FirstOrDefaultAsync(s => s.MeetingId == meetingId, ct);

        if (session is not null)
        {
            return session;
        }

        session = MeetingLiveSession.Create(tenantId, meetingId, userId, timestamp);
        await _dbContext.MeetingLiveSessions.AddAsync(session, ct);
        return session;
    }

    private async Task<MinutesSection?> FindMinutesSectionAsync(Guid meetingId, Guid sectionId, CancellationToken ct)
    {
        var minutes = await WithMinutesDetails(_dbContext.MeetingMinutes)
            .FirstOrDefaultAsync(m => m.MeetingId == meetingId, ct);

        return minutes?.Sections.FirstOrDefault(s => s.Id == sectionId);
    }

    private async Task RecordTimelineAsync(
        Guid tenantId,
        Guid meetingId,
        TimelineEventType eventType,
        string description,
        Guid userId,
        DateTimeOffset timestamp,
        Guid? relatedEntityId,
        CancellationToken ct)
    {
        var timelineEvent = MeetingTimelineEvent.Record(
            tenantId, meetingId, eventType, description, timestamp, relatedEntityId, userId);
        await _dbContext.MeetingTimelineEvents.AddAsync(timelineEvent, ct);
    }

    private async Task<bool> CanReadAgendaAsync(Meeting meeting, Guid userId, Guid tenantId, CancellationToken ct) =>
        await _authorization.CanReadMeetingAsync(meeting, userId, tenantId, ct) ||
        await _permissionService.HasPermissionAsync(userId, tenantId, AgendaReadPermission, ct);

    private async Task<bool> CanManageAgendaAsync(Meeting meeting, Guid userId, Guid tenantId, CancellationToken ct) =>
        await _authorization.CanManageMeetingAsync(meeting, userId, tenantId, ct) ||
        await _permissionService.HasPermissionAsync(userId, tenantId, AgendaManagePermission, ct);

    private async Task<bool> CanReadMinutesAsync(Meeting meeting, Guid userId, Guid tenantId, CancellationToken ct) =>
        await _authorization.CanReadMeetingAsync(meeting, userId, tenantId, ct) ||
        await _permissionService.HasPermissionAsync(userId, tenantId, MinutesReadPermission, ct);

    private async Task<bool> CanManageMinutesAsync(Meeting meeting, Guid userId, Guid tenantId, CancellationToken ct) =>
        await _authorization.CanManageMeetingAsync(meeting, userId, tenantId, ct) ||
        await _permissionService.HasPermissionAsync(userId, tenantId, MinutesManagePermission, ct);

    private async Task<bool> CanManageSessionAsync(Meeting meeting, Guid userId, Guid tenantId, CancellationToken ct) =>
        await _authorization.CanManageMeetingAsync(meeting, userId, tenantId, ct) ||
        await _permissionService.HasPermissionAsync(userId, tenantId, SessionManagePermission, ct);

    private static IQueryable<AgendaItem> WithAgendaDetails(IQueryable<AgendaItem> query) =>
        query
            .Include(i => i.Attachments)
            .Include(i => i.Tags)
            .Include(i => i.PrivateViewers);

    private static IQueryable<MeetingMinutes> WithMinutesDetails(IQueryable<MeetingMinutes> query) =>
        query
            .Include(m => m.Sections).ThenInclude(s => s.SpeakerEntries)
            .Include(m => m.Sections).ThenInclude(s => s.Comments)
            .Include(m => m.Sections).ThenInclude(s => s.Attachments);

    private static AgendaItemDto MapAgendaItem(AgendaItem item) =>
        new(
            item.Id,
            item.MeetingId,
            item.ParentAgendaItemId,
            item.Title,
            item.Notes,
            item.Status,
            item.OrderIndex,
            item.EstimatedDurationMinutes,
            item.ActualDurationMinutes,
            item.OwnerUserId,
            item.DepartmentId,
            item.CategoryId,
            item.IsPrivate,
            item.StartedAt,
            item.FinishedAt,
            item.Tags.Select(t => t.TagId).ToList(),
            item.PrivateViewers.Select(v => v.UserId).ToList(),
            item.Attachments
                .Where(a => !a.IsDeleted)
                .Select(a => new AgendaAttachmentDto(a.Id, a.Kind, a.Name, a.Url, a.StorageKey, a.ContentType, a.SizeInBytes))
                .ToList());

    private static MeetingSessionDto MapSession(MeetingLiveSession session) =>
        new(
            session.Id,
            session.MeetingId,
            session.Status,
            session.ActualStartAt,
            session.ActualEndAt,
            session.GetTotalDurationSeconds(),
            session.TotalPausedSeconds,
            session.CurrentAgendaItemId);

    private static MeetingMinutesDto MapMinutes(MeetingMinutes minutes) =>
        new(
            minutes.Id,
            minutes.MeetingId,
            minutes.Status,
            minutes.PublishedAt,
            minutes.VersionNumber,
            minutes.Sections
                .Where(s => !s.IsDeleted)
                .OrderBy(s => s.OrderIndex)
                .Select(s => new MinutesSectionDto(
                    s.Id,
                    s.Title,
                    s.ContentHtml,
                    s.OrderIndex,
                    s.AgendaItemId,
                    s.SpeakerEntries
                        .Where(e => !e.IsDeleted)
                        .Select(e => new SpeakerEntryDto(e.Id, e.SpeakerUserId, e.Note, e.NotedAt))
                        .ToList(),
                    s.Comments
                        .Where(c => !c.IsDeleted)
                        .Select(c => new MinutesCommentDto(c.Id, c.Content, c.MentionedUserId, c.CreatedById, c.CreatedAt))
                        .ToList(),
                    s.Attachments
                        .Where(a => !a.IsDeleted)
                        .Select(a => new AgendaAttachmentDto(a.Id, a.Kind, a.Name, a.Url, a.StorageKey, null, null))
                        .ToList()))
                .ToList());

    private static DiscussionItemDto MapDiscussion(DiscussionItem discussion) =>
        new(
            discussion.Id,
            discussion.MeetingId,
            discussion.AgendaItemId,
            discussion.Title,
            discussion.Summary,
            discussion.Status,
            discussion.Participants.Select(p => p.UserId).ToList());

    private static void SyncPrivateViewers(
        AgendaItem item,
        IReadOnlyList<Guid>? viewerIds,
        Guid userId,
        DateTimeOffset timestamp)
    {
        if (viewerIds is null)
        {
            return;
        }

        var desired = viewerIds.Distinct().ToHashSet();
        foreach (var viewerId in item.PrivateViewers.Where(v => !desired.Contains(v.UserId)).Select(v => v.UserId).ToList())
        {
            item.RevokePrivateAccess(viewerId, userId, timestamp);
        }

        foreach (var viewerId in desired)
        {
            item.GrantPrivateAccess(viewerId, userId, timestamp);
        }
    }

    private bool TryGetTenant(out Guid tenantId)
    {
        if (!_tenantContext.HasTenant)
        {
            tenantId = Guid.Empty;
            return false;
        }

        tenantId = _tenantContext.TenantId!.Value;
        return true;
    }

    private bool TryGetContext(out Guid tenantId, out Guid userId)
    {
        if (!_tenantContext.HasTenant || !_currentUserContext.IsAuthenticated)
        {
            tenantId = Guid.Empty;
            userId = Guid.Empty;
            return false;
        }

        tenantId = _tenantContext.TenantId!.Value;
        userId = _currentUserContext.UserId!.Value;
        return true;
    }
}
