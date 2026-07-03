using System.Text.Json;
using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Application.Tasks;
using EOP.Application.Tasks.Models;
using EOP.BuildingBlocks.Authorization;
using EOP.BuildingBlocks.Context;
using EOP.BuildingBlocks.Persistence;
using EOP.BuildingBlocks.Time;
using EOP.Domain.Meetings.Entities;
using EOP.Domain.Meetings.Enums;
using EOP.Domain.Tasks.Entities;
using EOP.Domain.Tasks.Enums;
using EOP.Infrastructure.Administration;
using EOP.Infrastructure.Persistence;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;
using EOP.SharedKernel.Results;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Tasks;

internal sealed class TaskService : ITaskService
{
    private const string TaskReadPermission = "tasks.read";
    private const string TaskManagePermission = "tasks.manage";
    private const string TaskAssignPermission = "tasks.assign";
    private const string AssignmentRequestIntegrationKey = "assignment-request";

    private readonly ApplicationDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPermissionService _permissionService;

    public TaskService(
        ApplicationDbContext dbContext,
        ITenantContext tenantContext,
        ICurrentUserContext currentUserContext,
        IDateTimeProvider dateTimeProvider,
        IUnitOfWork unitOfWork,
        IPermissionService permissionService)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
        _dateTimeProvider = dateTimeProvider;
        _unitOfWork = unitOfWork;
        _permissionService = permissionService;
    }

    public async Task<Result<PaginatedList<TaskListItemDto>>> SearchAsync(
        PaginationRequest pagination,
        TaskSearchFilter filter,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<TaskListItemDto>>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<PaginatedList<TaskListItemDto>>(
                Error.Forbidden("Tasks.AccessDenied", "You do not have access to tasks."));
        }

        var query = ApplyTaskSearchFilter(
            _dbContext.WorkTasks.AsNoTracking().Where(t => t.TenantId == tenantId),
            filter);

        return await ToPaginatedListResultAsync(query, pagination, ct);
    }

    public async Task<Result<TaskDetailDto>> GetByIdAsync(Guid taskId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<TaskDetailDto>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<TaskDetailDto>(
                Error.Forbidden("Tasks.AccessDenied", "You do not have access to tasks."));
        }

        var task = await _dbContext.WorkTasks
            .Include(t => t.Assignees)
            .Include(t => t.Tags)
            .Include(t => t.ChecklistItems)
            .Include(t => t.Dependencies)
            .Include(t => t.Comments)
            .Include(t => t.Attachments)
            .Include(t => t.Links)
            .Include(t => t.Documents)
            .Include(t => t.ActivityEvents)
            .AsSplitQuery()
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == taskId, ct);

        if (task is null)
        {
            return Result.Failure<TaskDetailDto>(Error.NotFound("Tasks.NotFound", "Task was not found."));
        }

        var subtasks = await _dbContext.WorkTasks
            .AsNoTracking()
            .Where(t => t.TenantId == tenantId && t.ParentTaskId == task.Id)
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new TaskSubtaskSummaryDto(t.Id, t.Title, t.Status, t.ProgressPercent))
            .ToListAsync(ct);

        var detail = new TaskDetailDto(
            task.Id,
            task.Title,
            task.Description,
            task.Status,
            task.Priority,
            task.Source,
            task.ParentTaskId,
            task.TypeId,
            task.CategoryId,
            task.TemplateId,
            task.KanbanColumnId,
            task.KanbanOrderIndex,
            task.ResponsibleUserId,
            task.ResponsibleDepartmentId,
            task.ResponsibleTeamId,
            task.StartDate,
            task.DueDate,
            task.PlannedHours,
            task.EstimatedHours,
            task.ActualHours,
            task.RemainingHours,
            task.ProgressPercent,
            task.SlaPolicyId,
            task.IsOverdue,
            task.EscalationLevel,
            task.ReminderDate,
            task.CompletedAt,
            task.RelatedMeetingId,
            task.RelatedAgendaItemId,
            task.RelatedMinutesSectionId,
            task.RelatedDiscussionItemId,
            task.RelatedDecisionId,
            task.PendingActionItemId,
            task.Assignees
                .Select(a => new TaskAssigneeDto(a.UserId, a.Role))
                .ToList(),
            task.Tags.Select(t => t.TagId).ToList(),
            task.ChecklistItems
                .OrderBy(c => c.OrderIndex)
                .Select(c => new TaskChecklistItemDto(c.Id, c.Title, c.IsCompleted, c.OrderIndex))
                .ToList(),
            task.Dependencies
                .Select(d => new TaskDependencyDto(d.Id, d.RelatedTaskId, d.DependencyType))
                .ToList(),
            task.Comments
                .OrderBy(c => c.CreatedAt)
                .Select(c => new TaskCommentDto(c.Id, c.Content, c.MentionedUserId, c.CreatedById, c.CreatedAt))
                .ToList(),
            task.Attachments
                .Select(a => new TaskAttachmentDto(a.Id, a.Name, a.Url, a.StorageKey, a.CreatedById, a.CreatedAt))
                .ToList(),
            task.Links
                .Select(l => new TaskLinkedObjectDto(l.ObjectType, l.ObjectId))
                .ToList(),
            task.Documents
                .Select(d => new TaskDocumentLinkDto(d.MeetingDocumentId))
                .ToList(),
            subtasks,
            task.ActivityEvents
                .OrderByDescending(e => e.OccurredAt)
                .Take(50)
                .Select(e => new TaskActivityEventDto(e.ActivityType, e.ActorUserId, e.OccurredAt, e.Message))
                .ToList());

        return Result.Success(detail);
    }

    public async Task<Result<Guid>> CreateAsync(CreateTaskRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<Guid>(
                Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        var now = _dateTimeProvider.UtcNow;
        try
        {
            var task = WorkTask.Create(
                tenantId,
                request.Title,
                userId,
                now,
                request.Source,
                request.Priority,
                request.ResponsibleUserId,
                request.ResponsibleDepartmentId,
                request.ResponsibleTeamId,
                request.ParentTaskId,
                request.TypeId,
                request.CategoryId,
                request.RelatedMeetingId,
                request.RelatedAgendaItemId,
                request.RelatedMinutesSectionId,
                request.RelatedDiscussionItemId,
                request.RelatedDecisionId,
                pendingActionItemId: null,
                request.Description,
                request.DueDate);

            if (request.TemplateId.HasValue)
            {
                var template = await _dbContext.WorkTaskTemplates
                    .AsNoTracking()
                    .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == request.TemplateId.Value, ct);

                if (template is not null)
                {
                    task.UpdateDetails(
                        task.Title,
                        task.Description,
                        template.DefaultPriority,
                        template.TypeId ?? request.TypeId,
                        template.CategoryId ?? request.CategoryId,
                        request.ResponsibleUserId,
                        request.ResponsibleDepartmentId,
                        request.ResponsibleTeamId,
                        request.StartDate,
                        request.DueDate,
                        plannedHours: null,
                        template.DefaultEstimatedHours,
                        actualHours: null,
                        remainingHours: template.DefaultEstimatedHours,
                        progressPercent: 0,
                        userId,
                        now);

                    task.ApplySlaPolicy(task.SlaPolicyId, task.ReminderDate, userId, now);
                }
            }

            if (request.TagIds is { Count: > 0 })
            {
                task.SyncTags(request.TagIds, userId, now);
            }

            _dbContext.WorkTasks.Add(task);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(task.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Tasks.Invalid", ex.Message));
        }
    }

    public async Task<Result> UpdateAsync(Guid taskId, UpdateTaskRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        var task = await _dbContext.WorkTasks.FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == taskId, ct);
        if (task is null)
        {
            return Result.Failure(Error.NotFound("Tasks.NotFound", "Task was not found."));
        }

        try
        {
            task.UpdateDetails(
                request.Title,
                request.Description,
                request.Priority,
                request.TypeId,
                request.CategoryId,
                request.ResponsibleUserId,
                request.ResponsibleDepartmentId,
                request.ResponsibleTeamId,
                request.StartDate,
                request.DueDate,
                request.PlannedHours,
                request.EstimatedHours,
                request.ActualHours,
                request.RemainingHours,
                request.ProgressPercent,
                userId,
                _dateTimeProvider.UtcNow);

            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Tasks.Invalid", ex.Message));
        }
    }

    public async Task<Result> DeleteAsync(Guid taskId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        var task = await _dbContext.WorkTasks.FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == taskId, ct);
        if (task is null)
        {
            return Result.Failure(Error.NotFound("Tasks.NotFound", "Task was not found."));
        }

        task.MarkDeleted(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<Guid>> ConvertPendingActionItemAsync(Guid pendingActionItemId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<Guid>(
                Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        var pending = await _dbContext.PendingActionItems
            .FirstOrDefaultAsync(p => p.TenantId == tenantId && p.Id == pendingActionItemId, ct);

        if (pending is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Tasks.PendingActionNotFound", "Pending action item was not found."));
        }

        if (pending.TaskId.HasValue)
        {
            return Result.Success(pending.TaskId.Value);
        }

        var now = _dateTimeProvider.UtcNow;
        try
        {
            var task = WorkTask.Create(
                tenantId,
                pending.Title,
                userId,
                now,
                WorkTaskSource.PendingActionItem,
                MapPriority(pending.Priority),
                pending.ResponsibleUserId,
                relatedMeetingId: pending.MeetingId,
                relatedMinutesSectionId: pending.MinutesSectionId,
                relatedDecisionId: pending.DecisionId,
                pendingActionItemId: pending.Id,
                description: pending.Description,
                dueDate: pending.DueDate);

            pending.MarkConverted(task.Id, userId, now);
            _dbContext.WorkTasks.Add(task);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(task.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Tasks.Invalid", ex.Message));
        }
    }

    public async Task<Result<Guid>> CreateFromTemplateAsync(Guid templateId, CreateTaskFromTemplateRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<Guid>(
                Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        var template = await _dbContext.WorkTaskTemplates
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == templateId && t.IsActive, ct);

        if (template is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Tasks.TemplateNotFound", "Task template was not found."));
        }

        var now = _dateTimeProvider.UtcNow;
        try
        {
            var task = WorkTask.Create(
                tenantId,
                request.TitleOverride?.Trim() ?? template.Name,
                userId,
                now,
                WorkTaskSource.Manual,
                template.DefaultPriority,
                request.ResponsibleUserId,
                parentTaskId: null,
                typeId: template.TypeId,
                categoryId: template.CategoryId,
                dueDate: request.DueDate);

            task.UpdateDetails(
                task.Title,
                template.Description,
                template.DefaultPriority,
                template.TypeId,
                template.CategoryId,
                request.ResponsibleUserId,
                responsibleDepartmentId: null,
                responsibleTeamId: null,
                startDate: null,
                request.DueDate,
                plannedHours: null,
                template.DefaultEstimatedHours,
                actualHours: null,
                remainingHours: template.DefaultEstimatedHours,
                progressPercent: 0,
                userId,
                now);

            _dbContext.WorkTasks.Add(task);
            if (!string.IsNullOrWhiteSpace(template.ChecklistJson))
            {
                var checklistItems = ParseTemplateChecklistItems(template.ChecklistJson);
                var orderIndex = 0;
                foreach (var checklistItem in checklistItems)
                {
                    task.AddChecklistItem(checklistItem, orderIndex, userId, now);
                    orderIndex++;
                }
            }

            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(task.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Tasks.Invalid", ex.Message));
        }
    }

    public async Task<Result> SetStatusAsync(Guid taskId, WorkTaskStatus status, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        var task = await _dbContext.WorkTasks.FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == taskId, ct);
        if (task is null)
        {
            return Result.Failure(Error.NotFound("Tasks.NotFound", "Task was not found."));
        }

        task.SetStatus(status, userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> CancelAsync(Guid taskId, string reason, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        var task = await _dbContext.WorkTasks
            .Include(t => t.Comments)
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == taskId, ct);
        if (task is null)
        {
            return Result.Failure(Error.NotFound("Tasks.NotFound", "Task was not found."));
        }

        try
        {
            task.SetStatus(WorkTaskStatus.Cancelled, userId, _dateTimeProvider.UtcNow);
            if (!string.IsNullOrWhiteSpace(reason))
            {
                task.AddComment($"Cancellation reason: {reason.Trim()}", null, userId, _dateTimeProvider.UtcNow);
            }

            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Tasks.Invalid", ex.Message));
        }
    }

    public async Task<Result> AssignUserAsync(Guid taskId, AssignTaskUserRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasAssignAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to assign tasks."));
        }

        var task = await _dbContext.WorkTasks
            .Include(t => t.Assignees)
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == taskId, ct);
        if (task is null)
        {
            return Result.Failure(Error.NotFound("Tasks.NotFound", "Task was not found."));
        }

        task.AssignUser(request.UserId, request.Role, userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> UnassignUserAsync(Guid taskId, Guid userIdToRemove, WorkTaskAssigneeRole role, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasAssignAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to assign tasks."));
        }

        var task = await _dbContext.WorkTasks
            .Include(t => t.Assignees)
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == taskId, ct);
        if (task is null)
        {
            return Result.Failure(Error.NotFound("Tasks.NotFound", "Task was not found."));
        }

        task.UnassignUser(userIdToRemove, role, userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> SetResponsibleAsync(Guid taskId, SetTaskResponsibleRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        var task = await _dbContext.WorkTasks.FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == taskId, ct);
        if (task is null)
        {
            return Result.Failure(Error.NotFound("Tasks.NotFound", "Task was not found."));
        }

        try
        {
            task.UpdateDetails(
                task.Title,
                task.Description,
                task.Priority,
                task.TypeId,
                task.CategoryId,
                request.ResponsibleUserId,
                request.ResponsibleDepartmentId,
                request.ResponsibleTeamId,
                task.StartDate,
                task.DueDate,
                task.PlannedHours,
                task.EstimatedHours,
                task.ActualHours,
                task.RemainingHours,
                task.ProgressPercent,
                userId,
                _dateTimeProvider.UtcNow);

            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Tasks.Invalid", ex.Message));
        }
    }

    public async Task<Result> SyncTagsAsync(Guid taskId, SyncTaskTagsRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        var task = await _dbContext.WorkTasks
            .Include(t => t.Tags)
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == taskId, ct);
        if (task is null)
        {
            return Result.Failure(Error.NotFound("Tasks.NotFound", "Task was not found."));
        }

        task.SyncTags(request.TagIds, userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<Guid>> AddChecklistItemAsync(Guid taskId, AddTaskChecklistItemRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<Guid>(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        var task = await _dbContext.WorkTasks
            .Include(t => t.ChecklistItems)
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == taskId, ct);
        if (task is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Tasks.NotFound", "Task was not found."));
        }

        try
        {
            var item = task.AddChecklistItem(request.Title, request.OrderIndex, userId, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(item.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Tasks.Invalid", ex.Message));
        }
    }

    public async Task<Result> UpdateChecklistItemAsync(
        Guid taskId,
        Guid checklistItemId,
        UpdateTaskChecklistItemRequest request,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        var item = await _dbContext.WorkTaskChecklistItems
            .FirstOrDefaultAsync(i => i.TenantId == tenantId && i.TaskId == taskId && i.Id == checklistItemId, ct);
        if (item is null)
        {
            return Result.Failure(Error.NotFound("Tasks.ChecklistItemNotFound", "Checklist item was not found."));
        }

        try
        {
            item.UpdateTitle(request.Title, request.OrderIndex, userId, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Tasks.Invalid", ex.Message));
        }
    }

    public async Task<Result> ToggleChecklistItemAsync(
        Guid taskId,
        Guid checklistItemId,
        bool isCompleted,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        var item = await _dbContext.WorkTaskChecklistItems
            .FirstOrDefaultAsync(i => i.TenantId == tenantId && i.TaskId == taskId && i.Id == checklistItemId, ct);
        if (item is null)
        {
            return Result.Failure(Error.NotFound("Tasks.ChecklistItemNotFound", "Checklist item was not found."));
        }

        item.Toggle(isCompleted, userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> RemoveChecklistItemAsync(Guid taskId, Guid checklistItemId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        var item = await _dbContext.WorkTaskChecklistItems
            .FirstOrDefaultAsync(i => i.TenantId == tenantId && i.TaskId == taskId && i.Id == checklistItemId, ct);
        if (item is null)
        {
            return Result.Failure(Error.NotFound("Tasks.ChecklistItemNotFound", "Checklist item was not found."));
        }

        _dbContext.WorkTaskChecklistItems.Remove(item);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> AddDependencyAsync(Guid taskId, AddTaskDependencyRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        var task = await _dbContext.WorkTasks
            .Include(t => t.Dependencies)
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == taskId, ct);
        if (task is null)
        {
            return Result.Failure(Error.NotFound("Tasks.NotFound", "Task was not found."));
        }

        var relatedExists = await _dbContext.WorkTasks
            .AsNoTracking()
            .AnyAsync(t => t.TenantId == tenantId && t.Id == request.RelatedTaskId, ct);
        if (!relatedExists)
        {
            return Result.Failure(Error.NotFound("Tasks.RelatedTaskNotFound", "Related task was not found."));
        }

        try
        {
            task.AddDependency(request.RelatedTaskId, request.DependencyType, userId, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Tasks.Invalid", ex.Message));
        }
    }

    public async Task<Result> RemoveDependencyAsync(Guid taskId, Guid dependencyId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        var dependency = await _dbContext.WorkTaskDependencies
            .FirstOrDefaultAsync(d => d.TenantId == tenantId && d.TaskId == taskId && d.Id == dependencyId, ct);
        if (dependency is null)
        {
            return Result.Failure(Error.NotFound("Tasks.DependencyNotFound", "Task dependency was not found."));
        }

        _dbContext.WorkTaskDependencies.Remove(dependency);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> AddCommentAsync(Guid taskId, AddTaskCommentRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Tasks.AccessDenied", "You do not have access to tasks."));
        }

        var task = await _dbContext.WorkTasks
            .Include(t => t.Comments)
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == taskId, ct);
        if (task is null)
        {
            return Result.Failure(Error.NotFound("Tasks.NotFound", "Task was not found."));
        }

        try
        {
            task.AddComment(request.Content, request.MentionedUserId, userId, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Tasks.Invalid", ex.Message));
        }
    }

    public async Task<Result<Guid>> AddAttachmentAsync(Guid taskId, AddTaskAttachmentRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<Guid>(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        var task = await _dbContext.WorkTasks
            .Include(t => t.Attachments)
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == taskId, ct);
        if (task is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Tasks.NotFound", "Task was not found."));
        }

        try
        {
            var attachment = task.AddAttachment(request.Name, request.Url, request.StorageKey, userId, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(attachment.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Tasks.Invalid", ex.Message));
        }
    }

    public async Task<Result> RemoveAttachmentAsync(Guid taskId, Guid attachmentId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        var attachment = await _dbContext.WorkTaskAttachments
            .FirstOrDefaultAsync(a => a.TenantId == tenantId && a.TaskId == taskId && a.Id == attachmentId, ct);
        if (attachment is null)
        {
            return Result.Failure(Error.NotFound("Tasks.AttachmentNotFound", "Attachment was not found."));
        }

        _dbContext.WorkTaskAttachments.Remove(attachment);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> LinkObjectAsync(Guid taskId, string objectType, Guid objectId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        var task = await _dbContext.WorkTasks
            .Include(t => t.Links)
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == taskId, ct);
        if (task is null)
        {
            return Result.Failure(Error.NotFound("Tasks.NotFound", "Task was not found."));
        }

        task.LinkObject(objectType, objectId, userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> UnlinkObjectAsync(Guid taskId, string objectType, Guid objectId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        var link = await _dbContext.WorkTaskLinkedObjects
            .FirstOrDefaultAsync(
                l => l.TenantId == tenantId && l.TaskId == taskId && l.ObjectType == objectType && l.ObjectId == objectId,
                ct);
        if (link is null)
        {
            return Result.Failure(Error.NotFound("Tasks.LinkNotFound", "Linked object was not found."));
        }

        _dbContext.WorkTaskLinkedObjects.Remove(link);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> LinkDocumentAsync(Guid taskId, Guid meetingDocumentId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        var task = await _dbContext.WorkTasks
            .Include(t => t.Documents)
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == taskId, ct);
        if (task is null)
        {
            return Result.Failure(Error.NotFound("Tasks.NotFound", "Task was not found."));
        }

        var docExists = await _dbContext.MeetingDocuments
            .AsNoTracking()
            .AnyAsync(d => d.TenantId == tenantId && d.Id == meetingDocumentId, ct);
        if (!docExists)
        {
            return Result.Failure(Error.NotFound("Meetings.DocumentNotFound", "Meeting document was not found."));
        }

        task.LinkDocument(meetingDocumentId, userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> UnlinkDocumentAsync(Guid taskId, Guid meetingDocumentId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        var link = await _dbContext.WorkTaskDocumentLinks
            .FirstOrDefaultAsync(
                l => l.TenantId == tenantId && l.TaskId == taskId && l.MeetingDocumentId == meetingDocumentId,
                ct);
        if (link is null)
        {
            return Result.Failure(Error.NotFound("Tasks.DocumentLinkNotFound", "Linked document was not found."));
        }

        _dbContext.WorkTaskDocumentLinks.Remove(link);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> MoveKanbanAsync(Guid taskId, MoveTaskKanbanRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        if (request.ColumnId.HasValue)
        {
            var columnExists = await _dbContext.WorkTaskKanbanColumns
                .AsNoTracking()
                .AnyAsync(c => c.TenantId == tenantId && c.Id == request.ColumnId.Value, ct);
            if (!columnExists)
            {
                return Result.Failure(Error.NotFound("Tasks.KanbanColumnNotFound", "Kanban column was not found."));
            }
        }

        var task = await _dbContext.WorkTasks.FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == taskId, ct);
        if (task is null)
        {
            return Result.Failure(Error.NotFound("Tasks.NotFound", "Task was not found."));
        }

        task.SetKanbanPosition(request.ColumnId, request.OrderIndex, userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> ApplySlaAsync(Guid taskId, ApplyTaskSlaRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        var task = await _dbContext.WorkTasks.FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == taskId, ct);
        if (task is null)
        {
            return Result.Failure(Error.NotFound("Tasks.NotFound", "Task was not found."));
        }

        DateTimeOffset? reminderDate = request.ReminderDate;
        if (request.SlaPolicyId.HasValue)
        {
            var policy = await _dbContext.WorkTaskSlaPolicies
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.TenantId == tenantId && p.Id == request.SlaPolicyId.Value && p.IsActive, ct);
            if (policy is null)
            {
                return Result.Failure(Error.NotFound("Tasks.SlaPolicyNotFound", "SLA policy was not found."));
            }

            if (!reminderDate.HasValue && task.DueDate.HasValue)
            {
                reminderDate = task.DueDate.Value.AddHours(-policy.WarningHoursBeforeDue);
            }
        }

        task.ApplySlaPolicy(request.SlaPolicyId, reminderDate, userId, _dateTimeProvider.UtcNow);
        task.EvaluateSla(_dateTimeProvider.UtcNow, userId);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<Guid>> RequestAssignmentAsync(Guid taskId, CreateTaskAssignmentRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<Guid>(Error.Forbidden("Tasks.AccessDenied", "You do not have access to tasks."));
        }

        var task = await _dbContext.WorkTasks
            .Include(t => t.Assignees)
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == taskId, ct);
        if (task is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Tasks.NotFound", "Task was not found."));
        }

        var requestId = Guid.NewGuid();
        var now = _dateTimeProvider.UtcNow;
        var canAssignDirectly = await HasAssignAccessAsync(userId, tenantId, ct);

        var integrationPoint = await GetWorkflowPointAsync(tenantId, taskId, AssignmentRequestIntegrationKey, ct);
        var payload = DeserializeAssignmentPayload(integrationPoint?.PayloadJson);

        var item = new AssignmentRequestPayloadItem
        {
            Id = requestId,
            RequestedByUserId = userId,
            TargetUserId = request.TargetUserId,
            RequestedRole = request.RequestedRole,
            Status = canAssignDirectly ? TaskAssignmentRequestStatus.Approved : TaskAssignmentRequestStatus.Pending,
            Note = request.Note,
            RespondedByUserId = canAssignDirectly ? userId : null,
            RespondedAt = canAssignDirectly ? now : null,
            CreatedAt = now
        };

        payload.Requests.Add(item);

        if (canAssignDirectly)
        {
            task.AssignUser(request.TargetUserId, request.RequestedRole, userId, now);
        }

        await UpsertWorkflowPointAsync(
            tenantId,
            taskId,
            AssignmentRequestIntegrationKey,
            JsonSerializer.Serialize(payload),
            isEnabled: true,
            ct);

        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success(requestId);
    }

    public async Task<Result> ApproveAssignmentRequestAsync(
        Guid taskId,
        Guid requestId,
        RespondTaskAssignmentRequest request,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasAssignAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to approve assignment requests."));
        }

        var task = await _dbContext.WorkTasks
            .Include(t => t.Assignees)
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == taskId, ct);
        if (task is null)
        {
            return Result.Failure(Error.NotFound("Tasks.NotFound", "Task was not found."));
        }

        var point = await GetWorkflowPointAsync(tenantId, taskId, AssignmentRequestIntegrationKey, ct);
        if (point is null)
        {
            return Result.Failure(Error.NotFound("Tasks.AssignmentRequestNotFound", "Assignment request was not found."));
        }

        var payload = DeserializeAssignmentPayload(point.PayloadJson);
        var item = payload.Requests.FirstOrDefault(r => r.Id == requestId);
        if (item is null)
        {
            return Result.Failure(Error.NotFound("Tasks.AssignmentRequestNotFound", "Assignment request was not found."));
        }

        if (item.Status != TaskAssignmentRequestStatus.Pending)
        {
            return Result.Failure(Error.Validation("Tasks.AssignmentRequestInvalidState", "Assignment request is not pending."));
        }

        item.Status = TaskAssignmentRequestStatus.Approved;
        item.Note = request.Note ?? item.Note;
        item.RespondedByUserId = userId;
        item.RespondedAt = _dateTimeProvider.UtcNow;

        task.AssignUser(item.TargetUserId, item.RequestedRole, userId, _dateTimeProvider.UtcNow);
        _dbContext.Entry(point).Property(p => p.PayloadJson).CurrentValue = JsonSerializer.Serialize(payload);
        _dbContext.Entry(point).Property(p => p.IsEnabled).CurrentValue = true;

        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> RejectAssignmentRequestAsync(
        Guid taskId,
        Guid requestId,
        RespondTaskAssignmentRequest request,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasAssignAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to reject assignment requests."));
        }

        var point = await GetWorkflowPointAsync(tenantId, taskId, AssignmentRequestIntegrationKey, ct);
        if (point is null)
        {
            return Result.Failure(Error.NotFound("Tasks.AssignmentRequestNotFound", "Assignment request was not found."));
        }

        var payload = DeserializeAssignmentPayload(point.PayloadJson);
        var item = payload.Requests.FirstOrDefault(r => r.Id == requestId);
        if (item is null)
        {
            return Result.Failure(Error.NotFound("Tasks.AssignmentRequestNotFound", "Assignment request was not found."));
        }

        if (item.Status != TaskAssignmentRequestStatus.Pending)
        {
            return Result.Failure(Error.Validation("Tasks.AssignmentRequestInvalidState", "Assignment request is not pending."));
        }

        item.Status = TaskAssignmentRequestStatus.Rejected;
        item.Note = request.Note ?? item.Note;
        item.RespondedByUserId = userId;
        item.RespondedAt = _dateTimeProvider.UtcNow;

        _dbContext.Entry(point).Property(p => p.PayloadJson).CurrentValue = JsonSerializer.Serialize(payload);
        _dbContext.Entry(point).Property(p => p.IsEnabled).CurrentValue = true;
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> CancelAssignmentRequestAsync(Guid taskId, Guid requestId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Tasks.AccessDenied", "You do not have access to tasks."));
        }

        var point = await GetWorkflowPointAsync(tenantId, taskId, AssignmentRequestIntegrationKey, ct);
        if (point is null)
        {
            return Result.Failure(Error.NotFound("Tasks.AssignmentRequestNotFound", "Assignment request was not found."));
        }

        var payload = DeserializeAssignmentPayload(point.PayloadJson);
        var item = payload.Requests.FirstOrDefault(r => r.Id == requestId);
        if (item is null)
        {
            return Result.Failure(Error.NotFound("Tasks.AssignmentRequestNotFound", "Assignment request was not found."));
        }

        var canManage = await HasManageAccessAsync(userId, tenantId, ct) || await HasAssignAccessAsync(userId, tenantId, ct);
        if (!canManage && item.RequestedByUserId != userId)
        {
            return Result.Failure(Error.Forbidden("Tasks.AssignmentRequestCancelDenied", "You cannot cancel this assignment request."));
        }

        if (item.Status != TaskAssignmentRequestStatus.Pending)
        {
            return Result.Failure(Error.Validation("Tasks.AssignmentRequestInvalidState", "Assignment request is not pending."));
        }

        item.Status = TaskAssignmentRequestStatus.Cancelled;
        item.RespondedByUserId = userId;
        item.RespondedAt = _dateTimeProvider.UtcNow;

        _dbContext.Entry(point).Property(p => p.PayloadJson).CurrentValue = JsonSerializer.Serialize(payload);
        _dbContext.Entry(point).Property(p => p.IsEnabled).CurrentValue = true;
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> ConfigureWorkflowIntegrationPointAsync(
        Guid taskId,
        ConfigureTaskWorkflowIntegrationRequest request,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to configure workflow integrations."));
        }

        var taskExists = await _dbContext.WorkTasks
            .AsNoTracking()
            .AnyAsync(t => t.TenantId == tenantId && t.Id == taskId, ct);
        if (!taskExists)
        {
            return Result.Failure(Error.NotFound("Tasks.NotFound", "Task was not found."));
        }

        await UpsertWorkflowPointAsync(tenantId, taskId, request.IntegrationKey, request.PayloadJson, request.IsEnabled, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<PaginatedList<TaskListItemDto>>> GetMyTasksAsync(
        PaginationRequest pagination,
        TaskSearchFilter filter,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<TaskListItemDto>>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<PaginatedList<TaskListItemDto>>(
                Error.Forbidden("Tasks.AccessDenied", "You do not have access to tasks."));
        }

        var query = ApplyTaskSearchFilter(
            _dbContext.WorkTasks.AsNoTracking().Where(t =>
                t.TenantId == tenantId &&
                (t.ResponsibleUserId == userId || _dbContext.WorkTaskAssignees.Any(a => a.TaskId == t.Id && a.UserId == userId))),
            filter);

        return await ToPaginatedListResultAsync(query, pagination, ct);
    }

    public async Task<Result<PaginatedList<TaskListItemDto>>> GetDepartmentTasksAsync(
        Guid departmentId,
        PaginationRequest pagination,
        TaskSearchFilter filter,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<TaskListItemDto>>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<PaginatedList<TaskListItemDto>>(
                Error.Forbidden("Tasks.AccessDenied", "You do not have access to tasks."));
        }

        var query = ApplyTaskSearchFilter(
            _dbContext.WorkTasks.AsNoTracking()
                .Where(t => t.TenantId == tenantId && t.ResponsibleDepartmentId == departmentId),
            filter);

        return await ToPaginatedListResultAsync(query, pagination, ct);
    }

    public async Task<Result<PaginatedList<TaskListItemDto>>> GetTeamTasksAsync(
        Guid teamId,
        PaginationRequest pagination,
        TaskSearchFilter filter,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<TaskListItemDto>>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<PaginatedList<TaskListItemDto>>(
                Error.Forbidden("Tasks.AccessDenied", "You do not have access to tasks."));
        }

        var query = ApplyTaskSearchFilter(
            _dbContext.WorkTasks.AsNoTracking()
                .Where(t => t.TenantId == tenantId && t.ResponsibleTeamId == teamId),
            filter);

        return await ToPaginatedListResultAsync(query, pagination, ct);
    }

    public async Task<Result<PaginatedList<TaskListItemDto>>> GetCompanyTasksAsync(
        PaginationRequest pagination,
        TaskSearchFilter filter,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<TaskListItemDto>>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<PaginatedList<TaskListItemDto>>(
                Error.Forbidden("Tasks.AccessDenied", "You do not have access to tasks."));
        }

        var query = ApplyTaskSearchFilter(_dbContext.WorkTasks.AsNoTracking().Where(t => t.TenantId == tenantId), filter);
        return await ToPaginatedListResultAsync(query, pagination, ct);
    }

    public async Task<Result<PaginatedList<TaskListItemDto>>> GetOverdueTasksAsync(
        PaginationRequest pagination,
        TaskSearchFilter filter,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<TaskListItemDto>>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<PaginatedList<TaskListItemDto>>(
                Error.Forbidden("Tasks.AccessDenied", "You do not have access to tasks."));
        }

        var query = ApplyTaskSearchFilter(
            _dbContext.WorkTasks.AsNoTracking().Where(t => t.TenantId == tenantId && t.IsOverdue),
            filter with { IsOverdue = true });

        return await ToPaginatedListResultAsync(query, pagination, ct);
    }

    public async Task<Result<PaginatedList<TaskListItemDto>>> GetUpcomingTasksAsync(
        PaginationRequest pagination,
        TaskSearchFilter filter,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<TaskListItemDto>>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<PaginatedList<TaskListItemDto>>(
                Error.Forbidden("Tasks.AccessDenied", "You do not have access to tasks."));
        }

        var now = _dateTimeProvider.UtcNow;
        var cutOff = now.AddDays(7);
        var query = ApplyTaskSearchFilter(
            _dbContext.WorkTasks.AsNoTracking().Where(t =>
                t.TenantId == tenantId &&
                t.DueDate.HasValue &&
                t.DueDate.Value >= now &&
                t.DueDate.Value <= cutOff &&
                t.Status != WorkTaskStatus.Done &&
                t.Status != WorkTaskStatus.Cancelled),
            filter);

        return await ToPaginatedListResultAsync(query, pagination, ct);
    }

    public async Task<Result<TaskBoardDto>> GetBoardAsync(TaskBoardQueryRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<TaskBoardDto>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<TaskBoardDto>(Error.Forbidden("Tasks.AccessDenied", "You do not have access to tasks."));
        }

        var columns = await _dbContext.WorkTaskKanbanColumns
            .AsNoTracking()
            .Where(c => c.TenantId == tenantId && c.IsActive)
            .Where(c => request.SwimlaneKey == null || c.SwimlaneKey == request.SwimlaneKey)
            .OrderBy(c => c.OrderIndex)
            .ToListAsync(ct);

        var taskQuery = _dbContext.WorkTasks.AsNoTracking().Where(t => t.TenantId == tenantId);
        if (request.DepartmentId.HasValue)
        {
            taskQuery = taskQuery.Where(t => t.ResponsibleDepartmentId == request.DepartmentId);
        }

        if (request.Priority.HasValue)
        {
            taskQuery = taskQuery.Where(t => t.Priority == request.Priority.Value);
        }

        var tasks = await taskQuery
            .OrderBy(t => t.KanbanOrderIndex)
            .Select(t => new
            {
                t.Id,
                t.Title,
                t.Status,
                t.Priority,
                t.ProgressPercent,
                t.IsOverdue,
                t.ResponsibleUserId,
                t.DueDate,
                t.KanbanOrderIndex,
                t.KanbanColumnId
            })
            .ToListAsync(ct);

        var taskIds = tasks.Select(t => t.Id).ToList();
        var tagsByTask = await _dbContext.WorkTaskTagAssignments
            .AsNoTracking()
            .Where(t => t.TenantId == tenantId && taskIds.Contains(t.TaskId))
            .GroupBy(t => t.TaskId)
            .Select(g => new { TaskId = g.Key, TagIds = g.Select(x => x.TagId).ToList() })
            .ToDictionaryAsync(x => x.TaskId, x => (IReadOnlyList<Guid>)x.TagIds, ct);

        var columnDtos = columns
            .Select(column =>
            {
                var cards = tasks
                    .Where(t => t.KanbanColumnId == column.Id)
                    .OrderBy(t => t.KanbanOrderIndex)
                    .Select(t => new TaskBoardCardDto(
                        t.Id,
                        t.Title,
                        t.Status,
                        t.Priority,
                        t.ProgressPercent,
                        t.IsOverdue,
                        t.ResponsibleUserId,
                        t.DueDate,
                        t.KanbanOrderIndex,
                        tagsByTask.GetValueOrDefault(t.Id, [])))
                    .ToList();

                return new TaskBoardColumnDto(column.Id, column.Name, column.MappedStatus, column.OrderIndex, cards);
            })
            .ToList();

        var backlogCards = tasks
            .Where(t => !t.KanbanColumnId.HasValue)
            .OrderBy(t => t.KanbanOrderIndex)
            .Select(t => new TaskBoardCardDto(
                t.Id,
                t.Title,
                t.Status,
                t.Priority,
                t.ProgressPercent,
                t.IsOverdue,
                t.ResponsibleUserId,
                t.DueDate,
                t.KanbanOrderIndex,
                tagsByTask.GetValueOrDefault(t.Id, [])))
            .ToList();

        if (backlogCards.Count > 0)
        {
            columnDtos.Insert(0, new TaskBoardColumnDto(null, "Backlog", null, -1, backlogCards));
        }

        return Result.Success(new TaskBoardDto(columnDtos, request.SwimlaneKey));
    }

    public async Task<Result<IReadOnlyList<TaskCalendarEventDto>>> GetCalendarAsync(
        TaskCalendarQueryRequest request,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<TaskCalendarEventDto>>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<IReadOnlyList<TaskCalendarEventDto>>(
                Error.Forbidden("Tasks.AccessDenied", "You do not have access to tasks."));
        }

        var (rangeStart, rangeEnd) = GetCalendarRange(request.View, request.ReferenceDate);

        var query = _dbContext.WorkTasks.AsNoTracking().Where(t =>
            t.TenantId == tenantId &&
            (
                (t.StartDate.HasValue && t.StartDate.Value >= rangeStart && t.StartDate.Value <= rangeEnd) ||
                (t.DueDate.HasValue && t.DueDate.Value >= rangeStart && t.DueDate.Value <= rangeEnd)
            ));

        if (request.ResponsibleUserId.HasValue)
        {
            query = query.Where(t => t.ResponsibleUserId == request.ResponsibleUserId.Value);
        }

        if (request.DepartmentId.HasValue)
        {
            query = query.Where(t => t.ResponsibleDepartmentId == request.DepartmentId.Value);
        }

        if (request.TeamId.HasValue)
        {
            query = query.Where(t => t.ResponsibleTeamId == request.TeamId.Value);
        }

        var events = await query
            .OrderBy(t => t.StartDate ?? t.DueDate)
            .Select(t => new TaskCalendarEventDto(
                t.Id,
                t.Title,
                t.Status,
                t.Priority,
                t.StartDate ?? t.DueDate ?? t.CreatedAt,
                t.DueDate ?? t.StartDate ?? t.CreatedAt,
                !t.StartDate.HasValue || !t.DueDate.HasValue,
                t.ResponsibleUserId,
                t.IsOverdue))
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<TaskCalendarEventDto>>(events);
    }

    public async Task<Result<TaskDashboardDto>> GetDashboardAsync(CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<TaskDashboardDto>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<TaskDashboardDto>(Error.Forbidden("Tasks.AccessDenied", "You do not have access to tasks."));
        }

        var baseQuery = _dbContext.WorkTasks.AsNoTracking().Where(t => t.TenantId == tenantId);
        var now = _dateTimeProvider.UtcNow;
        var upcomingCutoff = now.AddDays(7);

        var byStatus = await baseQuery
            .GroupBy(t => t.Status)
            .Select(g => new TaskCountByStatusDto(g.Key, g.Count()))
            .ToListAsync(ct);

        var byPriority = await baseQuery
            .GroupBy(t => t.Priority)
            .Select(g => new TaskCountByPriorityDto(g.Key, g.Count()))
            .ToListAsync(ct);

        var byDepartment = await baseQuery
            .GroupBy(t => t.ResponsibleDepartmentId)
            .Select(g => new TaskCountByDepartmentDto(g.Key, g.Count()))
            .ToListAsync(ct);

        var overdueTasks = await baseQuery
            .Where(t => t.IsOverdue)
            .OrderByDescending(t => t.DueDate)
            .Take(10)
            .Select(t => new TaskListItemDto(
                t.Id,
                t.Title,
                t.Status,
                t.Priority,
                t.Source,
                t.ResponsibleUserId,
                t.ResponsibleDepartmentId,
                t.ResponsibleTeamId,
                t.TypeId,
                t.CategoryId,
                t.DueDate,
                t.ProgressPercent,
                t.IsOverdue,
                t.EscalationLevel,
                t.KanbanColumnId,
                t.KanbanOrderIndex,
                t.CreatedAt))
            .ToListAsync(ct);

        var upcomingTasks = await baseQuery
            .Where(t => t.DueDate.HasValue && t.DueDate.Value >= now && t.DueDate.Value <= upcomingCutoff)
            .Where(t => t.Status != WorkTaskStatus.Done && t.Status != WorkTaskStatus.Cancelled)
            .OrderBy(t => t.DueDate)
            .Take(10)
            .Select(t => new TaskListItemDto(
                t.Id,
                t.Title,
                t.Status,
                t.Priority,
                t.Source,
                t.ResponsibleUserId,
                t.ResponsibleDepartmentId,
                t.ResponsibleTeamId,
                t.TypeId,
                t.CategoryId,
                t.DueDate,
                t.ProgressPercent,
                t.IsOverdue,
                t.EscalationLevel,
                t.KanbanColumnId,
                t.KanbanOrderIndex,
                t.CreatedAt))
            .ToListAsync(ct);

        var personalQuery = baseQuery.Where(t =>
            t.ResponsibleUserId == userId || _dbContext.WorkTaskAssignees.Any(a => a.TaskId == t.Id && a.UserId == userId));

        var personalAssignedCount = await personalQuery.CountAsync(ct);
        var personalInProgressCount = await personalQuery.CountAsync(t => t.Status == WorkTaskStatus.InProgress, ct);
        var personalDueThisWeekCount = await personalQuery.CountAsync(t =>
            t.DueDate.HasValue &&
            t.DueDate.Value >= StartOfWeek(now) &&
            t.DueDate.Value <= StartOfWeek(now).AddDays(7).AddTicks(-1), ct);
        var personalRemainingHours = await personalQuery.SumAsync(t => t.RemainingHours, ct);

        var dto = new TaskDashboardDto(
            byStatus,
            byPriority,
            byDepartment,
            overdueTasks,
            upcomingTasks,
            new TaskPersonalWorkloadDto(
                personalAssignedCount,
                personalInProgressCount,
                personalDueThisWeekCount,
                personalRemainingHours));

        return Result.Success(dto);
    }

    public async Task<Result<IReadOnlyList<TaskActivityEventDto>>> GetActivityAsync(Guid taskId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<TaskActivityEventDto>>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<IReadOnlyList<TaskActivityEventDto>>(
                Error.Forbidden("Tasks.AccessDenied", "You do not have access to tasks."));
        }

        var exists = await _dbContext.WorkTasks
            .AsNoTracking()
            .AnyAsync(t => t.TenantId == tenantId && t.Id == taskId, ct);
        if (!exists)
        {
            return Result.Failure<IReadOnlyList<TaskActivityEventDto>>(Error.NotFound("Tasks.NotFound", "Task was not found."));
        }

        var events = await _dbContext.WorkTaskActivityEvents
            .AsNoTracking()
            .Where(e => e.TenantId == tenantId && e.TaskId == taskId)
            .OrderByDescending(e => e.OccurredAt)
            .Select(e => new TaskActivityEventDto(e.ActivityType, e.ActorUserId, e.OccurredAt, e.Message))
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<TaskActivityEventDto>>(events);
    }

    public async Task<Result<IReadOnlyList<TaskChangeHistoryDto>>> GetChangeHistoryAsync(Guid taskId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<TaskChangeHistoryDto>>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<IReadOnlyList<TaskChangeHistoryDto>>(
                Error.Forbidden("Tasks.AccessDenied", "You do not have access to tasks."));
        }

        var exists = await _dbContext.WorkTasks
            .AsNoTracking()
            .AnyAsync(t => t.TenantId == tenantId && t.Id == taskId, ct);
        if (!exists)
        {
            return Result.Failure<IReadOnlyList<TaskChangeHistoryDto>>(Error.NotFound("Tasks.NotFound", "Task was not found."));
        }

        var changes = await _dbContext.WorkTaskChangeHistories
            .AsNoTracking()
            .Where(h => h.TenantId == tenantId && h.TaskId == taskId)
            .OrderByDescending(h => h.ChangedAt)
            .Select(h => new TaskChangeHistoryDto(h.Id, h.FieldName, h.OldValue, h.NewValue, h.ChangedByUserId, h.ChangedAt))
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<TaskChangeHistoryDto>>(changes);
    }

    public async Task<Result<IReadOnlyList<TaskAssignmentRequestDto>>> GetAssignmentRequestsAsync(Guid taskId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<TaskAssignmentRequestDto>>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<IReadOnlyList<TaskAssignmentRequestDto>>(
                Error.Forbidden("Tasks.AccessDenied", "You do not have access to tasks."));
        }

        var exists = await _dbContext.WorkTasks
            .AsNoTracking()
            .AnyAsync(t => t.TenantId == tenantId && t.Id == taskId, ct);
        if (!exists)
        {
            return Result.Failure<IReadOnlyList<TaskAssignmentRequestDto>>(Error.NotFound("Tasks.NotFound", "Task was not found."));
        }

        var point = await GetWorkflowPointAsync(tenantId, taskId, AssignmentRequestIntegrationKey, ct);
        if (point is null || string.IsNullOrWhiteSpace(point.PayloadJson))
        {
            return Result.Success<IReadOnlyList<TaskAssignmentRequestDto>>([]);
        }

        var payload = DeserializeAssignmentPayload(point.PayloadJson);
        var dto = payload.Requests
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new TaskAssignmentRequestDto(
                r.Id,
                taskId,
                r.RequestedByUserId,
                r.TargetUserId,
                r.RequestedRole,
                r.Status,
                r.Note,
                r.RespondedByUserId,
                r.RespondedAt,
                r.CreatedAt))
            .ToList();

        return Result.Success<IReadOnlyList<TaskAssignmentRequestDto>>(dto);
    }

    public async Task<Result<IReadOnlyList<TaskWorkflowIntegrationPointDto>>> GetWorkflowIntegrationPointsAsync(Guid taskId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<TaskWorkflowIntegrationPointDto>>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<IReadOnlyList<TaskWorkflowIntegrationPointDto>>(
                Error.Forbidden("Tasks.AccessDenied", "You do not have access to tasks."));
        }

        var exists = await _dbContext.WorkTasks
            .AsNoTracking()
            .AnyAsync(t => t.TenantId == tenantId && t.Id == taskId, ct);
        if (!exists)
        {
            return Result.Failure<IReadOnlyList<TaskWorkflowIntegrationPointDto>>(Error.NotFound("Tasks.NotFound", "Task was not found."));
        }

        var points = await _dbContext.WorkTaskWorkflowIntegrationPoints
            .AsNoTracking()
            .Where(p => p.TenantId == tenantId && p.TaskId == taskId)
            .OrderBy(p => p.IntegrationKey)
            .Select(p => new TaskWorkflowIntegrationPointDto(p.Id, p.TaskId, p.IntegrationKey, p.PayloadJson, p.IsEnabled))
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<TaskWorkflowIntegrationPointDto>>(points);
    }

    public async Task<Result<IReadOnlyList<TaskTypeDto>>> GetTypesAsync(CancellationToken ct = default) =>
        await GetCatalogAsync(
            _dbContext.WorkTaskTypes.AsNoTracking()
                .OrderBy(t => t.Name)
                .Select(t => new TaskTypeDto(t.Id, t.Name, t.Description, t.IsActive)),
            ct);

    public async Task<Result<Guid>> CreateTypeAsync(CreateTaskTypeRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<Guid>(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        try
        {
            var entity = WorkTaskType.Create(tenantId, request.Name, request.Description, userId, _dateTimeProvider.UtcNow);
            _dbContext.WorkTaskTypes.Add(entity);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(entity.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Tasks.Invalid", ex.Message));
        }
    }

    public async Task<Result> UpdateTypeAsync(Guid typeId, UpdateTaskTypeRequest request, CancellationToken ct = default) =>
        await UpdateCatalogEntityAsync(
            _dbContext.WorkTaskTypes,
            typeId,
            (entity, uid, ts) => entity.Update(request.Name, request.Description, request.IsActive, uid, ts),
            "Tasks.TypeNotFound",
            "Task type was not found.",
            ct);

    public async Task<Result> DeleteTypeAsync(Guid typeId, CancellationToken ct = default) =>
        await DeleteCatalogEntityAsync(_dbContext.WorkTaskTypes, typeId, "Tasks.TypeNotFound", "Task type was not found.", ct);

    public async Task<Result<IReadOnlyList<TaskCategoryDto>>> GetCategoriesAsync(CancellationToken ct = default) =>
        await GetCatalogAsync(
            _dbContext.WorkTaskCategories.AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new TaskCategoryDto(c.Id, c.Name, c.Description, c.Color, c.IsActive)),
            ct);

    public async Task<Result<Guid>> CreateCategoryAsync(CreateTaskCategoryRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<Guid>(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        try
        {
            var entity = WorkTaskCategory.Create(tenantId, request.Name, request.Description, request.Color, userId, _dateTimeProvider.UtcNow);
            _dbContext.WorkTaskCategories.Add(entity);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(entity.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Tasks.Invalid", ex.Message));
        }
    }

    public async Task<Result> UpdateCategoryAsync(Guid categoryId, UpdateTaskCategoryRequest request, CancellationToken ct = default) =>
        await UpdateCatalogEntityAsync(
            _dbContext.WorkTaskCategories,
            categoryId,
            (entity, uid, ts) => entity.Update(request.Name, request.Description, request.Color, request.IsActive, uid, ts),
            "Tasks.CategoryNotFound",
            "Task category was not found.",
            ct);

    public async Task<Result> DeleteCategoryAsync(Guid categoryId, CancellationToken ct = default) =>
        await DeleteCatalogEntityAsync(_dbContext.WorkTaskCategories, categoryId, "Tasks.CategoryNotFound", "Task category was not found.", ct);

    public async Task<Result<IReadOnlyList<TaskTagDto>>> GetTagsAsync(CancellationToken ct = default) =>
        await GetCatalogAsync(
            _dbContext.WorkTaskTags.AsNoTracking()
                .OrderBy(t => t.Name)
                .Select(t => new TaskTagDto(t.Id, t.Name, t.Color, t.IsActive)),
            ct);

    public async Task<Result<Guid>> CreateTagAsync(CreateTaskTagRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<Guid>(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        try
        {
            var entity = WorkTaskTag.Create(tenantId, request.Name, request.Color, userId, _dateTimeProvider.UtcNow);
            _dbContext.WorkTaskTags.Add(entity);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(entity.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Tasks.Invalid", ex.Message));
        }
    }

    public async Task<Result> UpdateTagAsync(Guid tagId, UpdateTaskTagRequest request, CancellationToken ct = default) =>
        await UpdateCatalogEntityAsync(
            _dbContext.WorkTaskTags,
            tagId,
            (entity, uid, ts) => entity.Update(request.Name, request.Color, request.IsActive, uid, ts),
            "Tasks.TagNotFound",
            "Task tag was not found.",
            ct);

    public async Task<Result> DeleteTagAsync(Guid tagId, CancellationToken ct = default) =>
        await DeleteCatalogEntityAsync(_dbContext.WorkTaskTags, tagId, "Tasks.TagNotFound", "Task tag was not found.", ct);

    public async Task<Result<IReadOnlyList<TaskTemplateDto>>> GetTemplatesAsync(CancellationToken ct = default) =>
        await GetCatalogAsync(
            _dbContext.WorkTaskTemplates.AsNoTracking()
                .OrderBy(t => t.Name)
                .Select(t => new TaskTemplateDto(
                    t.Id,
                    t.Name,
                    t.Description,
                    t.TypeId,
                    t.CategoryId,
                    t.DefaultPriority,
                    t.DefaultEstimatedHours,
                    t.ChecklistJson,
                    t.IsActive)),
            ct);

    public async Task<Result<Guid>> CreateTemplateAsync(CreateTaskTemplateRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<Guid>(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        try
        {
            var entity = WorkTaskTemplate.Create(
                tenantId,
                request.Name,
                request.Description,
                request.TypeId,
                request.CategoryId,
                request.DefaultPriority,
                request.DefaultEstimatedHours,
                request.ChecklistJson,
                userId,
                _dateTimeProvider.UtcNow);

            _dbContext.WorkTaskTemplates.Add(entity);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(entity.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Tasks.Invalid", ex.Message));
        }
    }

    public async Task<Result> UpdateTemplateAsync(Guid templateId, UpdateTaskTemplateRequest request, CancellationToken ct = default) =>
        await UpdateCatalogEntityAsync(
            _dbContext.WorkTaskTemplates,
            templateId,
            (entity, uid, ts) =>
                entity.Update(
                    request.Name,
                    request.Description,
                    request.TypeId,
                    request.CategoryId,
                    request.DefaultPriority,
                    request.DefaultEstimatedHours,
                    request.ChecklistJson,
                    request.IsActive,
                    uid,
                    ts),
            "Tasks.TemplateNotFound",
            "Task template was not found.",
            ct);

    public async Task<Result> DeleteTemplateAsync(Guid templateId, CancellationToken ct = default) =>
        await DeleteCatalogEntityAsync(_dbContext.WorkTaskTemplates, templateId, "Tasks.TemplateNotFound", "Task template was not found.", ct);

    public async Task<Result<IReadOnlyList<TaskSlaPolicyDto>>> GetSlaPoliciesAsync(CancellationToken ct = default) =>
        await GetCatalogAsync(
            _dbContext.WorkTaskSlaPolicies.AsNoTracking()
                .OrderBy(p => p.Name)
                .Select(p => new TaskSlaPolicyDto(
                    p.Id,
                    p.Name,
                    p.Description,
                    p.WarningHoursBeforeDue,
                    p.EscalationHoursAfterDue,
                    p.IsActive)),
            ct);

    public async Task<Result<Guid>> CreateSlaPolicyAsync(CreateTaskSlaPolicyRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<Guid>(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        try
        {
            var entity = WorkTaskSlaPolicy.Create(
                tenantId,
                request.Name,
                request.Description,
                request.WarningHoursBeforeDue,
                request.EscalationHoursAfterDue,
                userId,
                _dateTimeProvider.UtcNow);

            _dbContext.WorkTaskSlaPolicies.Add(entity);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(entity.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Tasks.Invalid", ex.Message));
        }
    }

    public async Task<Result> UpdateSlaPolicyAsync(Guid slaPolicyId, UpdateTaskSlaPolicyRequest request, CancellationToken ct = default) =>
        await UpdateCatalogEntityAsync(
            _dbContext.WorkTaskSlaPolicies,
            slaPolicyId,
            (entity, uid, ts) =>
                entity.Update(
                    request.Name,
                    request.Description,
                    request.WarningHoursBeforeDue,
                    request.EscalationHoursAfterDue,
                    request.IsActive,
                    uid,
                    ts),
            "Tasks.SlaPolicyNotFound",
            "SLA policy was not found.",
            ct);

    public async Task<Result> DeleteSlaPolicyAsync(Guid slaPolicyId, CancellationToken ct = default) =>
        await DeleteCatalogEntityAsync(_dbContext.WorkTaskSlaPolicies, slaPolicyId, "Tasks.SlaPolicyNotFound", "SLA policy was not found.", ct);

    public async Task<Result<IReadOnlyList<TaskKanbanColumnDto>>> GetKanbanColumnsAsync(CancellationToken ct = default) =>
        await GetCatalogAsync(
            _dbContext.WorkTaskKanbanColumns.AsNoTracking()
                .OrderBy(c => c.OrderIndex)
                .Select(c => new TaskKanbanColumnDto(
                    c.Id,
                    c.Name,
                    c.MappedStatus,
                    c.OrderIndex,
                    c.SwimlaneKey,
                    c.IsActive)),
            ct);

    public async Task<Result<Guid>> CreateKanbanColumnAsync(CreateTaskKanbanColumnRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<Guid>(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        try
        {
            var entity = WorkTaskKanbanColumn.Create(
                tenantId,
                request.Name,
                request.MappedStatus,
                request.OrderIndex,
                request.SwimlaneKey,
                userId,
                _dateTimeProvider.UtcNow);

            _dbContext.WorkTaskKanbanColumns.Add(entity);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(entity.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Tasks.Invalid", ex.Message));
        }
    }

    public async Task<Result> UpdateKanbanColumnAsync(Guid columnId, UpdateTaskKanbanColumnRequest request, CancellationToken ct = default) =>
        await UpdateCatalogEntityAsync(
            _dbContext.WorkTaskKanbanColumns,
            columnId,
            (entity, uid, ts) =>
                entity.Update(request.Name, request.MappedStatus, request.OrderIndex, request.SwimlaneKey, request.IsActive, uid, ts),
            "Tasks.KanbanColumnNotFound",
            "Kanban column was not found.",
            ct);

    public async Task<Result> DeleteKanbanColumnAsync(Guid columnId, CancellationToken ct = default) =>
        await DeleteCatalogEntityAsync(_dbContext.WorkTaskKanbanColumns, columnId, "Tasks.KanbanColumnNotFound", "Kanban column was not found.", ct);

    private async Task<Result<PaginatedList<TaskListItemDto>>> ToPaginatedListResultAsync(
        IQueryable<WorkTask> query,
        PaginationRequest pagination,
        CancellationToken ct)
    {
        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .Select(t => new TaskListItemDto(
                t.Id,
                t.Title,
                t.Status,
                t.Priority,
                t.Source,
                t.ResponsibleUserId,
                t.ResponsibleDepartmentId,
                t.ResponsibleTeamId,
                t.TypeId,
                t.CategoryId,
                t.DueDate,
                t.ProgressPercent,
                t.IsOverdue,
                t.EscalationLevel,
                t.KanbanColumnId,
                t.KanbanOrderIndex,
                t.CreatedAt))
            .ToListAsync(ct);

        return Result.Success(new PaginatedList<TaskListItemDto>(items, totalCount, pagination.PageNumber, pagination.PageSize));
    }

    private static IQueryable<WorkTask> ApplyTaskSearchFilter(IQueryable<WorkTask> query, TaskSearchFilter filter)
    {
        if (filter.Status.HasValue) query = query.Where(t => t.Status == filter.Status.Value);
        if (filter.Priority.HasValue) query = query.Where(t => t.Priority == filter.Priority.Value);
        if (filter.Source.HasValue) query = query.Where(t => t.Source == filter.Source.Value);
        if (filter.ResponsibleUserId.HasValue) query = query.Where(t => t.ResponsibleUserId == filter.ResponsibleUserId.Value);
        if (filter.ResponsibleDepartmentId.HasValue) query = query.Where(t => t.ResponsibleDepartmentId == filter.ResponsibleDepartmentId.Value);
        if (filter.ResponsibleTeamId.HasValue) query = query.Where(t => t.ResponsibleTeamId == filter.ResponsibleTeamId.Value);
        if (filter.TypeId.HasValue) query = query.Where(t => t.TypeId == filter.TypeId.Value);
        if (filter.CategoryId.HasValue) query = query.Where(t => t.CategoryId == filter.CategoryId.Value);
        if (filter.ParentTaskId.HasValue) query = query.Where(t => t.ParentTaskId == filter.ParentTaskId.Value);
        if (filter.MeetingId.HasValue) query = query.Where(t => t.RelatedMeetingId == filter.MeetingId.Value);
        if (filter.DecisionId.HasValue) query = query.Where(t => t.RelatedDecisionId == filter.DecisionId.Value);
        if (filter.KanbanColumnId.HasValue) query = query.Where(t => t.KanbanColumnId == filter.KanbanColumnId.Value);
        if (filter.IsOverdue.HasValue) query = query.Where(t => t.IsOverdue == filter.IsOverdue.Value);
        if (filter.EscalationLevel.HasValue) query = query.Where(t => t.EscalationLevel == filter.EscalationLevel.Value);
        if (filter.DueFrom.HasValue) query = query.Where(t => t.DueDate.HasValue && t.DueDate.Value >= filter.DueFrom.Value);
        if (filter.DueTo.HasValue) query = query.Where(t => t.DueDate.HasValue && t.DueDate.Value <= filter.DueTo.Value);
        if (filter.From.HasValue) query = query.Where(t => t.CreatedAt >= filter.From.Value);
        if (filter.To.HasValue) query = query.Where(t => t.CreatedAt <= filter.To.Value);

        if (!string.IsNullOrWhiteSpace(filter.Keywords))
        {
            var kw = filter.Keywords.Trim();
            query = query.Where(t =>
                EF.Functions.ILike(t.Title, $"%{kw}%") ||
                (t.Description != null && EF.Functions.ILike(t.Description, $"%{kw}%")));
        }

        return query;
    }

    private static (DateTimeOffset Start, DateTimeOffset End) GetCalendarRange(CalendarViewMode viewMode, DateTimeOffset referenceDate)
    {
        return viewMode switch
        {
            CalendarViewMode.Day => (referenceDate.Date, referenceDate.Date.AddDays(1).AddTicks(-1)),
            CalendarViewMode.Week => (StartOfWeek(referenceDate), StartOfWeek(referenceDate).AddDays(7).AddTicks(-1)),
            CalendarViewMode.Month => (
                new DateTimeOffset(referenceDate.Year, referenceDate.Month, 1, 0, 0, 0, referenceDate.Offset),
                new DateTimeOffset(referenceDate.Year, referenceDate.Month, 1, 0, 0, 0, referenceDate.Offset).AddMonths(1).AddTicks(-1)),
            CalendarViewMode.Timeline => (referenceDate.AddDays(-30), referenceDate.AddDays(30)),
            _ => (referenceDate.Date, referenceDate.Date.AddDays(1).AddTicks(-1))
        };
    }

    private static DateTimeOffset StartOfWeek(DateTimeOffset date)
    {
        var utc = date.ToUniversalTime();
        var diff = (7 + (utc.DayOfWeek - DayOfWeek.Monday)) % 7;
        return new DateTimeOffset(utc.Date.AddDays(-diff), TimeSpan.Zero);
    }

    private static WorkTaskPriority MapPriority(MeetingPriority priority) =>
        (WorkTaskPriority)(int)priority;

    private static IReadOnlyList<string> ParseTemplateChecklistItems(string checklistJson)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(checklistJson))
            {
                return [];
            }

            using var document = JsonDocument.Parse(checklistJson);
            if (document.RootElement.ValueKind == JsonValueKind.Array)
            {
                var items = new List<string>();
                foreach (var element in document.RootElement.EnumerateArray())
                {
                    if (element.ValueKind == JsonValueKind.String)
                    {
                        var value = element.GetString();
                        if (!string.IsNullOrWhiteSpace(value))
                        {
                            items.Add(value.Trim());
                        }
                    }
                    else if (element.ValueKind == JsonValueKind.Object && element.TryGetProperty("title", out var titleElement))
                    {
                        var value = titleElement.GetString();
                        if (!string.IsNullOrWhiteSpace(value))
                        {
                            items.Add(value.Trim());
                        }
                    }
                }

                return items;
            }
        }
        catch
        {
            // ignored intentionally; invalid template JSON should not block task creation
        }

        return [];
    }

    private async Task<WorkTaskWorkflowIntegrationPoint?> GetWorkflowPointAsync(
        Guid tenantId,
        Guid taskId,
        string integrationKey,
        CancellationToken ct)
    {
        return await _dbContext.WorkTaskWorkflowIntegrationPoints
            .FirstOrDefaultAsync(p =>
                p.TenantId == tenantId &&
                p.TaskId == taskId &&
                p.IntegrationKey == integrationKey,
                ct);
    }

    private async Task UpsertWorkflowPointAsync(
        Guid tenantId,
        Guid taskId,
        string integrationKey,
        string? payloadJson,
        bool isEnabled,
        CancellationToken ct)
    {
        var existing = await GetWorkflowPointAsync(tenantId, taskId, integrationKey, ct);
        if (existing is null)
        {
            var created = WorkTaskWorkflowIntegrationPoint.Create(tenantId, taskId, integrationKey, payloadJson);
            _dbContext.WorkTaskWorkflowIntegrationPoints.Add(created);
            _dbContext.Entry(created).Property(p => p.IsEnabled).CurrentValue = isEnabled;
            return;
        }

        _dbContext.Entry(existing).Property(p => p.PayloadJson).CurrentValue = payloadJson;
        _dbContext.Entry(existing).Property(p => p.IsEnabled).CurrentValue = isEnabled;
    }

    private static AssignmentRequestsPayload DeserializeAssignmentPayload(string? payloadJson)
    {
        if (string.IsNullOrWhiteSpace(payloadJson))
        {
            return new AssignmentRequestsPayload();
        }

        try
        {
            var payload = JsonSerializer.Deserialize<AssignmentRequestsPayload>(payloadJson);
            if (payload is not null)
            {
                payload.Requests ??= [];
                return payload;
            }
        }
        catch
        {
            // ignored intentionally; fallback to empty payload
        }

        return new AssignmentRequestsPayload();
    }

    private async Task<Result<IReadOnlyList<TDto>>> GetCatalogAsync<TDto>(IQueryable<TDto> query, CancellationToken ct)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<TDto>>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<IReadOnlyList<TDto>>(Error.Forbidden("Tasks.AccessDenied", "You do not have access to tasks."));
        }

        var items = await query.ToListAsync(ct);
        return Result.Success<IReadOnlyList<TDto>>(items);
    }

    private async Task<Result> UpdateCatalogEntityAsync<TEntity>(
        DbSet<TEntity> dbSet,
        Guid entityId,
        Action<TEntity, Guid, DateTimeOffset> updateAction,
        string notFoundCode,
        string notFoundMessage,
        CancellationToken ct)
        where TEntity : TenantEntity
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        var entity = await dbSet.FirstOrDefaultAsync(e => e.TenantId == tenantId && e.Id == entityId, ct);
        if (entity is null)
        {
            return Result.Failure(Error.NotFound(notFoundCode, notFoundMessage));
        }

        try
        {
            updateAction(entity, userId, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Tasks.Invalid", ex.Message));
        }
    }

    private async Task<Result> DeleteCatalogEntityAsync<TEntity>(
        DbSet<TEntity> dbSet,
        Guid entityId,
        string notFoundCode,
        string notFoundMessage,
        CancellationToken ct)
        where TEntity : TenantEntity
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Tasks.AccessDenied", "You do not have permission to manage tasks."));
        }

        var entity = await dbSet.FirstOrDefaultAsync(e => e.TenantId == tenantId && e.Id == entityId, ct);
        if (entity is null)
        {
            return Result.Failure(Error.NotFound(notFoundCode, notFoundMessage));
        }

        dbSet.Remove(entity);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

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
        if (await _permissionService.HasPermissionAsync(userId, tenantId, TaskReadPermission, ct))
        {
            return true;
        }

        return await _permissionService.HasPermissionAsync(userId, tenantId, TaskManagePermission, ct);
    }

    private Task<bool> HasManageAccessAsync(Guid userId, Guid tenantId, CancellationToken ct) =>
        _permissionService.HasPermissionAsync(userId, tenantId, TaskManagePermission, ct);

    private async Task<bool> HasAssignAccessAsync(Guid userId, Guid tenantId, CancellationToken ct)
    {
        if (await _permissionService.HasPermissionAsync(userId, tenantId, TaskAssignPermission, ct))
        {
            return true;
        }

        return await _permissionService.HasPermissionAsync(userId, tenantId, TaskManagePermission, ct);
    }

    private sealed class AssignmentRequestsPayload
    {
        public List<AssignmentRequestPayloadItem> Requests { get; set; } = [];
    }

    private sealed class AssignmentRequestPayloadItem
    {
        public Guid Id { get; set; }
        public Guid RequestedByUserId { get; set; }
        public Guid TargetUserId { get; set; }
        public WorkTaskAssigneeRole RequestedRole { get; set; }
        public TaskAssignmentRequestStatus Status { get; set; }
        public string? Note { get; set; }
        public Guid? RespondedByUserId { get; set; }
        public DateTimeOffset? RespondedAt { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
    }
}
