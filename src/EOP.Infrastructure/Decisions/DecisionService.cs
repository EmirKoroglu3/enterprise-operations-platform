using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Application.Decisions;
using EOP.Application.Decisions.Models;
using EOP.BuildingBlocks.Authorization;
using EOP.BuildingBlocks.Context;
using EOP.BuildingBlocks.Persistence;
using EOP.BuildingBlocks.Time;
using EOP.Domain.Decisions.Entities;
using EOP.Domain.Decisions.Enums;
using EOP.Domain.Meetings.Entities;
using EOP.Domain.Meetings.Enums;
using EOP.Infrastructure.Administration;
using EOP.Infrastructure.Meetings;
using EOP.Infrastructure.Persistence;
using EOP.SharedKernel.Exceptions;
using EOP.SharedKernel.Results;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Decisions;

internal sealed class DecisionService : IDecisionService
{
    private const string DecisionReadPermission = "decisions.read";
    private const string DecisionManagePermission = "decisions.manage";
    private const string DecisionApprovePermission = "decisions.approve";

    private readonly ApplicationDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPermissionService _permissionService;
    private readonly MeetingAuthorizationHelper _meetingAuthorization;

    public DecisionService(
        ApplicationDbContext dbContext,
        ITenantContext tenantContext,
        ICurrentUserContext currentUserContext,
        IDateTimeProvider dateTimeProvider,
        IUnitOfWork unitOfWork,
        IPermissionService permissionService,
        MeetingAuthorizationHelper meetingAuthorization)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
        _dateTimeProvider = dateTimeProvider;
        _unitOfWork = unitOfWork;
        _permissionService = permissionService;
        _meetingAuthorization = meetingAuthorization;
    }

    public async Task<Result<PaginatedList<DecisionListItemDto>>> SearchAsync(
        PaginationRequest pagination,
        DecisionSearchFilter filter,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<DecisionListItemDto>>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<PaginatedList<DecisionListItemDto>>(
                Error.Forbidden("Decisions.AccessDenied", "You do not have access to decisions."));
        }

        var query = _dbContext.Decisions.AsNoTracking().Where(d => d.TenantId == tenantId);

        if (filter.Status.HasValue) query = query.Where(d => d.Status == filter.Status.Value);
        if (filter.OwnerUserId.HasValue) query = query.Where(d => d.OwnerUserId == filter.OwnerUserId.Value);
        if (filter.MeetingId.HasValue) query = query.Where(d => d.RelatedMeetingId == filter.MeetingId.Value);
        if (filter.DepartmentId.HasValue) query = query.Where(d => d.ResponsibleDepartmentId == filter.DepartmentId.Value);
        if (filter.Priority.HasValue) query = query.Where(d => d.Priority == filter.Priority.Value);
        if (filter.From.HasValue) query = query.Where(d => d.CreatedAt >= filter.From.Value);
        if (filter.To.HasValue) query = query.Where(d => d.CreatedAt <= filter.To.Value);
        if (!string.IsNullOrWhiteSpace(filter.Keywords))
        {
            var kw = filter.Keywords.Trim();
            query = query.Where(d =>
                EF.Functions.ILike(d.Title, $"%{kw}%") ||
                (d.Summary != null && EF.Functions.ILike(d.Summary, $"%{kw}%")) ||
                (d.BusinessJustification != null && EF.Functions.ILike(d.BusinessJustification, $"%{kw}%")));
        }

        var totalCount = await query.CountAsync(ct);
        var page = await query
            .OrderByDescending(d => d.CreatedAt)
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .Select(d => new DecisionListItemDto(
                d.Id,
                d.Title,
                d.Status,
                d.Priority,
                d.OwnerUserId,
                d.ResponsibleDepartmentId,
                d.RelatedMeetingId,
                d.DueDate,
                d.ReviewDate,
                d.CreatedAt))
            .ToListAsync(ct);

        return Result.Success(new PaginatedList<DecisionListItemDto>(page, totalCount, pagination.PageNumber, pagination.PageSize));
    }

    public async Task<Result<DecisionDetailDto>> GetByIdAsync(Guid decisionId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<DecisionDetailDto>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<DecisionDetailDto>(
                Error.Forbidden("Decisions.AccessDenied", "You do not have access to decisions."));
        }

        var decision = await _dbContext.Decisions
            .Include(d => d.StateTransitions)
            .Include(d => d.ApprovalSteps)
            .Include(d => d.Approvals)
            .Include(d => d.Documents)
            .Include(d => d.Stakeholders)
            .AsSplitQuery()
            .FirstOrDefaultAsync(d => d.TenantId == tenantId && d.Id == decisionId, ct);

        if (decision is null)
        {
            return Result.Failure<DecisionDetailDto>(Error.NotFound("Decisions.NotFound", "Decision was not found."));
        }

        return Result.Success(MapDetail(decision));
    }

    public async Task<Result<Guid>> CreateAsync(CreateDecisionRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<Guid>(
                Error.Forbidden("Decisions.AccessDenied", "You do not have permission to manage decisions."));
        }

        var timestamp = _dateTimeProvider.UtcNow;
        try
        {
            var decision = Decision.CreateDraft(
                tenantId,
                request.Title,
                request.OwnerUserId,
                userId,
                timestamp,
                request.Priority,
                request.ApprovalMode,
                request.SponsorUserId,
                request.ResponsibleDepartmentId,
                request.CommitteeId,
                request.RelatedMeetingId,
                request.RelatedAgendaItemId,
                request.RelatedMinutesSectionId,
                request.RelatedDiscussionItemId,
                request.Summary);

            _dbContext.Decisions.Add(decision);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(decision.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Decisions.Invalid", ex.Message));
        }
    }

    public async Task<Result> UpdateAsync(Guid decisionId, UpdateDecisionRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Decisions.AccessDenied", "You do not have permission to manage decisions."));
        }

        var decision = await _dbContext.Decisions.FirstOrDefaultAsync(d => d.TenantId == tenantId && d.Id == decisionId, ct);
        if (decision is null)
        {
            return Result.Failure(Error.NotFound("Decisions.NotFound", "Decision was not found."));
        }

        var timestamp = _dateTimeProvider.UtcNow;
        try
        {
            decision.UpdateDetails(
                request.Title,
                request.Summary,
                request.Priority,
                request.OwnerUserId,
                request.SponsorUserId,
                request.ResponsibleDepartmentId,
                request.CommitteeId,
                request.BusinessJustification,
                request.ExpectedBenefits,
                request.Risks,
                request.Cost,
                request.Budget,
                request.BusinessImpact,
                request.TechnicalImpact,
                request.DueDate,
                request.ReviewDate,
                userId,
                timestamp);

            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Decisions.Invalid", ex.Message));
        }
    }

    public async Task<Result> DeleteAsync(Guid decisionId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Decisions.AccessDenied", "You do not have permission to manage decisions."));
        }

        var decision = await _dbContext.Decisions.FirstOrDefaultAsync(d => d.TenantId == tenantId && d.Id == decisionId, ct);
        if (decision is null)
        {
            return Result.Failure(Error.NotFound("Decisions.NotFound", "Decision was not found."));
        }

        _dbContext.Decisions.Remove(decision);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<Guid>> ConvertPendingDecisionAsync(Guid pendingDecisionId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<Guid>(
                Error.Forbidden("Decisions.AccessDenied", "You do not have permission to manage decisions."));
        }

        var pending = await _dbContext.PendingDecisions.FirstOrDefaultAsync(p => p.TenantId == tenantId && p.Id == pendingDecisionId, ct);
        if (pending is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Meetings.PendingDecisionNotFound", "Pending decision was not found."));
        }

        if (pending.DecisionId.HasValue)
        {
            return Result.Success(pending.DecisionId.Value);
        }

        // Validate meeting access if linked
        if (pending.MeetingId != Guid.Empty)
        {
            var meeting = await _dbContext.Meetings.AsNoTracking().FirstOrDefaultAsync(m => m.TenantId == tenantId && m.Id == pending.MeetingId, ct);
            if (meeting is not null)
            {
                var canReadMeeting = await _meetingAuthorization.CanReadMeetingAsync(meeting, userId, tenantId, ct);
                if (!canReadMeeting)
                {
                    return Result.Failure<Guid>(Error.Forbidden("Meetings.AccessDenied", "You do not have access to the related meeting."));
                }
            }
        }

        var timestamp = _dateTimeProvider.UtcNow;
        try
        {
            var decision = Decision.CreateDraft(
                tenantId,
                pending.Title,
                ownerUserId: userId,
                createdById: userId,
                createdAt: timestamp,
                relatedMeetingId: pending.MeetingId,
                relatedMinutesSectionId: pending.MinutesSectionId,
                relatedDiscussionItemId: pending.DiscussionItemId);

            _dbContext.Decisions.Add(decision);
            pending.MarkConverted(decision.Id, userId, timestamp);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(decision.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Decisions.Invalid", ex.Message));
        }
    }

    public async Task<Result> ConfigureApprovalAsync(Guid decisionId, ConfigureDecisionApprovalRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Decisions.AccessDenied", "You do not have permission to manage decisions."));
        }

        var decision = await _dbContext.Decisions
            .Include(d => d.ApprovalSteps)
            .Include(d => d.Approvals)
            .FirstOrDefaultAsync(d => d.TenantId == tenantId && d.Id == decisionId, ct);

        if (decision is null)
        {
            return Result.Failure(Error.NotFound("Decisions.NotFound", "Decision was not found."));
        }

        var timestamp = _dateTimeProvider.UtcNow;
        try
        {
            var steps = request.Steps.Select(s => new DecisionApprovalStepDefinition(s.Level, s.ParallelGroup, s.ApproverUserId)).ToList();
            decision.ConfigureApprovalMode(request.ApprovalMode, steps, userId, timestamp);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Decisions.Invalid", ex.Message));
        }
    }

    public async Task<Result> ProposeAsync(Guid decisionId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Decisions.AccessDenied", "You do not have permission to propose decisions."));
        }

        var decision = await _dbContext.Decisions.Include(d => d.StateTransitions).FirstOrDefaultAsync(d => d.TenantId == tenantId && d.Id == decisionId, ct);
        if (decision is null) return Result.Failure(Error.NotFound("Decisions.NotFound", "Decision was not found."));

        var timestamp = _dateTimeProvider.UtcNow;
        try
        {
            decision.Propose(userId, timestamp);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Decisions.Invalid", ex.Message));
        }
    }

    public async Task<Result> ApproveAsync(Guid decisionId, string? note, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasApproveAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Decisions.AccessDenied", "You do not have permission to approve decisions."));
        }

        var decision = await _dbContext.Decisions
            .Include(d => d.ApprovalSteps)
            .Include(d => d.Approvals)
            .Include(d => d.StateTransitions)
            .FirstOrDefaultAsync(d => d.TenantId == tenantId && d.Id == decisionId, ct);

        if (decision is null) return Result.Failure(Error.NotFound("Decisions.NotFound", "Decision was not found."));

        var timestamp = _dateTimeProvider.UtcNow;
        try
        {
            decision.Approve(userId, timestamp, note);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Decisions.Invalid", ex.Message));
        }
    }

    public async Task<Result> RejectAsync(Guid decisionId, string reason, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasApproveAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Decisions.AccessDenied", "You do not have permission to reject decisions."));
        }

        var decision = await _dbContext.Decisions
            .Include(d => d.ApprovalSteps)
            .Include(d => d.Approvals)
            .Include(d => d.StateTransitions)
            .FirstOrDefaultAsync(d => d.TenantId == tenantId && d.Id == decisionId, ct);

        if (decision is null) return Result.Failure(Error.NotFound("Decisions.NotFound", "Decision was not found."));

        var timestamp = _dateTimeProvider.UtcNow;
        try
        {
            decision.Reject(userId, timestamp, reason);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Decisions.Invalid", ex.Message));
        }
    }

    public async Task<Result> CancelAsync(Guid decisionId, string reason, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasApproveAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Decisions.AccessDenied", "You do not have permission to cancel decisions."));
        }

        var decision = await _dbContext.Decisions.Include(d => d.StateTransitions).FirstOrDefaultAsync(d => d.TenantId == tenantId && d.Id == decisionId, ct);
        if (decision is null) return Result.Failure(Error.NotFound("Decisions.NotFound", "Decision was not found."));

        var timestamp = _dateTimeProvider.UtcNow;
        try
        {
            decision.Cancel(userId, timestamp, reason);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Decisions.Invalid", ex.Message));
        }
    }

    public async Task<Result> ArchiveAsync(Guid decisionId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Decisions.AccessDenied", "You do not have permission to archive decisions."));
        }

        var decision = await _dbContext.Decisions.Include(d => d.StateTransitions).FirstOrDefaultAsync(d => d.TenantId == tenantId && d.Id == decisionId, ct);
        if (decision is null) return Result.Failure(Error.NotFound("Decisions.NotFound", "Decision was not found."));

        var timestamp = _dateTimeProvider.UtcNow;
        try
        {
            decision.Archive(userId, timestamp);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Decisions.Invalid", ex.Message));
        }
    }

    public async Task<Result> AddStakeholderAsync(Guid decisionId, Guid stakeholderUserId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Decisions.AccessDenied", "You do not have permission to manage decisions."));
        }

        var decision = await _dbContext.Decisions.Include(d => d.Stakeholders).FirstOrDefaultAsync(d => d.TenantId == tenantId && d.Id == decisionId, ct);
        if (decision is null) return Result.Failure(Error.NotFound("Decisions.NotFound", "Decision was not found."));

        decision.AddStakeholder(stakeholderUserId, userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> RemoveStakeholderAsync(Guid decisionId, Guid stakeholderUserId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Decisions.AccessDenied", "You do not have permission to manage decisions."));
        }

        var decision = await _dbContext.Decisions.Include(d => d.Stakeholders).FirstOrDefaultAsync(d => d.TenantId == tenantId && d.Id == decisionId, ct);
        if (decision is null) return Result.Failure(Error.NotFound("Decisions.NotFound", "Decision was not found."));

        decision.RemoveStakeholder(stakeholderUserId, userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> LinkMeetingDocumentAsync(Guid decisionId, Guid meetingDocumentId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Decisions.AccessDenied", "You do not have permission to manage decisions."));
        }

        var decision = await _dbContext.Decisions.Include(d => d.Documents).FirstOrDefaultAsync(d => d.TenantId == tenantId && d.Id == decisionId, ct);
        if (decision is null) return Result.Failure(Error.NotFound("Decisions.NotFound", "Decision was not found."));

        // validate doc exists in tenant
        var docExists = await _dbContext.MeetingDocuments.AnyAsync(d => d.TenantId == tenantId && d.Id == meetingDocumentId, ct);
        if (!docExists)
        {
            return Result.Failure(Error.NotFound("Meetings.DocumentNotFound", "Meeting document was not found."));
        }

        decision.LinkMeetingDocument(meetingDocumentId, userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> LinkObjectAsync(Guid decisionId, string objectType, Guid objectId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Decisions.AccessDenied", "You do not have permission to manage decisions."));
        }

        var decision = await _dbContext.Decisions.Include(d => d.Links).FirstOrDefaultAsync(d => d.TenantId == tenantId && d.Id == decisionId, ct);
        if (decision is null) return Result.Failure(Error.NotFound("Decisions.NotFound", "Decision was not found."));

        try
        {
            decision.LinkObject(objectType, objectId, userId, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Decisions.Invalid", ex.Message));
        }
    }

    public async Task<Result> UnlinkObjectAsync(Guid decisionId, string objectType, Guid objectId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Decisions.AccessDenied", "You do not have permission to manage decisions."));
        }

        var decision = await _dbContext.Decisions.Include(d => d.Links).FirstOrDefaultAsync(d => d.TenantId == tenantId && d.Id == decisionId, ct);
        if (decision is null) return Result.Failure(Error.NotFound("Decisions.NotFound", "Decision was not found."));

        decision.UnlinkObject(objectType, objectId, userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<Guid>> CreatePendingActionItemAsync(
        Guid decisionId,
        string title,
        string? description,
        Guid? responsibleUserId,
        DateTimeOffset? dueDate,
        MeetingPriority priority,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<Guid>(Error.Forbidden("Decisions.AccessDenied", "You do not have permission to manage decisions."));
        }

        var decision = await _dbContext.Decisions.AsNoTracking().FirstOrDefaultAsync(d => d.TenantId == tenantId && d.Id == decisionId, ct);
        if (decision is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Decisions.NotFound", "Decision was not found."));
        }

        if (!decision.RelatedMeetingId.HasValue)
        {
            return Result.Failure<Guid>(Error.Validation("Decisions.MeetingRequired", "Decision must be linked to a meeting to create pending action items."));
        }

        var timestamp = _dateTimeProvider.UtcNow;
        try
        {
            var pending = PendingActionItem.Create(
                tenantId,
                decision.RelatedMeetingId.Value,
                title,
                userId,
                timestamp,
                description,
                responsibleUserId,
                dueDate,
                priority,
                minutesSectionId: decision.RelatedMinutesSectionId,
                decisionId: decisionId);
            pending.MarkPending(userId, timestamp);
            _dbContext.PendingActionItems.Add(pending);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(pending.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Decisions.Invalid", ex.Message));
        }
    }

    public async Task<Result<DecisionDashboardDto>> GetDashboardAsync(CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<DecisionDashboardDto>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<DecisionDashboardDto>(Error.Forbidden("Decisions.AccessDenied", "You do not have access to decisions."));
        }

        var baseQuery = _dbContext.Decisions.AsNoTracking().Where(d => d.TenantId == tenantId);

        var byStatus = await baseQuery
            .GroupBy(d => d.Status)
            .Select(g => new DecisionCountByStatusDto(g.Key, g.Count()))
            .ToListAsync(ct);

        var byDepartment = await baseQuery
            .GroupBy(d => d.ResponsibleDepartmentId)
            .Select(g => new DecisionCountByDepartmentDto(g.Key, g.Count()))
            .ToListAsync(ct);

        var now = _dateTimeProvider.UtcNow;
        var upcoming = await baseQuery
            .Where(d => d.ReviewDate.HasValue && d.ReviewDate.Value >= now && d.Status == DecisionStatus.Approved)
            .OrderBy(d => d.ReviewDate)
            .Take(10)
            .Select(d => new DecisionListItemDto(
                d.Id,
                d.Title,
                d.Status,
                d.Priority,
                d.OwnerUserId,
                d.ResponsibleDepartmentId,
                d.RelatedMeetingId,
                d.DueDate,
                d.ReviewDate,
                d.CreatedAt))
            .ToListAsync(ct);

        var overdue = await baseQuery
            .Where(d => d.ReviewDate.HasValue && d.ReviewDate.Value < now && d.Status == DecisionStatus.Approved)
            .OrderByDescending(d => d.ReviewDate)
            .Take(10)
            .Select(d => new DecisionListItemDto(
                d.Id,
                d.Title,
                d.Status,
                d.Priority,
                d.OwnerUserId,
                d.ResponsibleDepartmentId,
                d.RelatedMeetingId,
                d.DueDate,
                d.ReviewDate,
                d.CreatedAt))
            .ToListAsync(ct);

        // Approval queue: Proposed decisions where user is an approver step (or has approve permission for single mode)
        var queue = await _dbContext.Decisions.AsNoTracking()
            .Where(d => d.TenantId == tenantId && d.Status == DecisionStatus.Proposed)
            .Where(d =>
                d.ApprovalMode == DecisionApprovalMode.Single ||
                _dbContext.DecisionApprovalSteps.Any(s => s.DecisionId == d.Id && s.TenantId == tenantId && s.ApproverUserId == userId))
            .OrderByDescending(d => d.CreatedAt)
            .Take(20)
            .Select(d => new DecisionListItemDto(
                d.Id,
                d.Title,
                d.Status,
                d.Priority,
                d.OwnerUserId,
                d.ResponsibleDepartmentId,
                d.RelatedMeetingId,
                d.DueDate,
                d.ReviewDate,
                d.CreatedAt))
            .ToListAsync(ct);

        return Result.Success(new DecisionDashboardDto(byStatus, byDepartment, upcoming, overdue, queue));
    }

    public async Task<Result<IReadOnlyList<DecisionTypeDto>>> GetTypesAsync(CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<DecisionTypeDto>>();
        }
        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<IReadOnlyList<DecisionTypeDto>>(Error.Forbidden("Decisions.AccessDenied", "You do not have access to decisions."));
        }

        var items = await _dbContext.DecisionTypes.AsNoTracking()
            .Where(t => t.TenantId == tenantId)
            .OrderBy(t => t.Name)
            .Select(t => new DecisionTypeDto(t.Id, t.Name, t.Code, t.IsActive))
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<DecisionTypeDto>>(items);
    }

    public async Task<Result<Guid>> CreateTypeAsync(string name, string code, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }
        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<Guid>(Error.Forbidden("Decisions.AccessDenied", "You do not have permission to manage decisions."));
        }

        var timestamp = _dateTimeProvider.UtcNow;
        try
        {
            var entity = DecisionType.Create(tenantId, name, code, userId, timestamp);
            _dbContext.DecisionTypes.Add(entity);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(entity.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Decisions.Invalid", ex.Message));
        }
    }

    public async Task<Result> UpdateTypeAsync(Guid typeId, string name, string code, bool isActive, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }
        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Decisions.AccessDenied", "You do not have permission to manage decisions."));
        }

        var entity = await _dbContext.DecisionTypes.FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == typeId, ct);
        if (entity is null)
        {
            return Result.Failure(Error.NotFound("Decisions.TypeNotFound", "Decision type was not found."));
        }

        try
        {
            entity.Update(name, code, isActive, userId, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Decisions.Invalid", ex.Message));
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
            return Result.Failure(Error.Forbidden("Decisions.AccessDenied", "You do not have permission to manage decisions."));
        }

        var entity = await _dbContext.DecisionTypes.FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == typeId, ct);
        if (entity is null) return Result.Failure(Error.NotFound("Decisions.TypeNotFound", "Decision type was not found."));
        _dbContext.DecisionTypes.Remove(entity);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<IReadOnlyList<DecisionCategoryDto>>> GetCategoriesAsync(CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<DecisionCategoryDto>>();
        }
        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<IReadOnlyList<DecisionCategoryDto>>(Error.Forbidden("Decisions.AccessDenied", "You do not have access to decisions."));
        }

        var items = await _dbContext.DecisionCategories.AsNoTracking()
            .Where(t => t.TenantId == tenantId)
            .OrderBy(t => t.Name)
            .Select(t => new DecisionCategoryDto(t.Id, t.Name, t.Code, t.Color, t.IsActive))
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<DecisionCategoryDto>>(items);
    }

    public async Task<Result<Guid>> CreateCategoryAsync(string name, string code, string? color, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }
        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<Guid>(Error.Forbidden("Decisions.AccessDenied", "You do not have permission to manage decisions."));
        }

        var timestamp = _dateTimeProvider.UtcNow;
        try
        {
            var entity = DecisionCategory.Create(tenantId, name, code, userId, timestamp, color);
            _dbContext.DecisionCategories.Add(entity);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(entity.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Decisions.Invalid", ex.Message));
        }
    }

    public async Task<Result> UpdateCategoryAsync(Guid categoryId, string name, string code, string? color, bool isActive, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }
        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Decisions.AccessDenied", "You do not have permission to manage decisions."));
        }

        var entity = await _dbContext.DecisionCategories.FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == categoryId, ct);
        if (entity is null) return Result.Failure(Error.NotFound("Decisions.CategoryNotFound", "Decision category was not found."));
        try
        {
            entity.Update(name, code, color, isActive, userId, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Decisions.Invalid", ex.Message));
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
            return Result.Failure(Error.Forbidden("Decisions.AccessDenied", "You do not have permission to manage decisions."));
        }

        var entity = await _dbContext.DecisionCategories.FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == categoryId, ct);
        if (entity is null) return Result.Failure(Error.NotFound("Decisions.CategoryNotFound", "Decision category was not found."));
        _dbContext.DecisionCategories.Remove(entity);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    private static DecisionListItemDto MapListItem(Decision d) =>
        new(
            d.Id,
            d.Title,
            d.Status,
            d.Priority,
            d.OwnerUserId,
            d.ResponsibleDepartmentId,
            d.RelatedMeetingId,
            d.DueDate,
            d.ReviewDate,
            d.CreatedAt);

    private static DecisionDetailDto MapDetail(Decision d) =>
        new(
            d.Id,
            d.Title,
            d.Summary,
            d.Status,
            d.Priority,
            d.ApprovalMode,
            d.OwnerUserId,
            d.SponsorUserId,
            d.ResponsibleDepartmentId,
            d.CommitteeId,
            d.RelatedMeetingId,
            d.RelatedAgendaItemId,
            d.RelatedMinutesSectionId,
            d.RelatedDiscussionItemId,
            d.BusinessJustification,
            d.ExpectedBenefits,
            d.Risks,
            d.Cost,
            d.Budget,
            d.BusinessImpact,
            d.TechnicalImpact,
            d.DueDate,
            d.ReviewDate,
            d.Stakeholders.Select(s => s.UserId).ToList(),
            d.ApprovalSteps.Select(s => new DecisionApprovalStepDto(s.Level, s.ParallelGroup, s.ApproverUserId)).ToList(),
            d.Approvals.Select(a => new DecisionApprovalRecordDto(a.ApproverUserId, a.IsApproved, a.Note, a.OccurredAt)).OrderBy(a => a.OccurredAt).ToList(),
            d.StateTransitions.Select(t => new DecisionStateTransitionDto(t.FromStatus, t.ToStatus, t.Reason, t.ActorUserId, t.OccurredAt)).OrderBy(t => t.OccurredAt).ToList(),
            d.Documents.Select(doc => new DecisionDocumentLinkDto(doc.MeetingDocumentId)).ToList());

    private bool TryGetContext(out Guid tenantId, out Guid userId)
    {
        tenantId = _tenantContext.TenantId ?? Guid.Empty;
        userId = _currentUserContext.UserId ?? Guid.Empty;
        return tenantId != Guid.Empty && userId != Guid.Empty;
    }

    private static Result TenantFailure() =>
        Result.Failure(Error.Validation("Admin.TenantRequired", "Tenant context is required."));

    private async Task<bool> HasReadAccessAsync(Guid userId, Guid tenantId, CancellationToken ct)
    {
        if (await _permissionService.HasPermissionAsync(userId, tenantId, DecisionReadPermission, ct))
        {
            return true;
        }

        return await _permissionService.HasPermissionAsync(userId, tenantId, DecisionManagePermission, ct);
    }

    private Task<bool> HasManageAccessAsync(Guid userId, Guid tenantId, CancellationToken ct) =>
        _permissionService.HasPermissionAsync(userId, tenantId, DecisionManagePermission, ct);

    private async Task<bool> HasApproveAccessAsync(Guid userId, Guid tenantId, CancellationToken ct)
    {
        if (await _permissionService.HasPermissionAsync(userId, tenantId, DecisionApprovePermission, ct))
        {
            return true;
        }

        return await _permissionService.HasPermissionAsync(userId, tenantId, DecisionManagePermission, ct);
    }
}

