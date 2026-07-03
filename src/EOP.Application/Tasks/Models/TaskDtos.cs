using EOP.Domain.Tasks.Enums;

namespace EOP.Application.Tasks.Models;

// List & detail

public sealed record TaskListItemDto(
    Guid Id,
    string Title,
    WorkTaskStatus Status,
    WorkTaskPriority Priority,
    WorkTaskSource Source,
    Guid? ResponsibleUserId,
    Guid? ResponsibleDepartmentId,
    Guid? ResponsibleTeamId,
    Guid? TypeId,
    Guid? CategoryId,
    DateTimeOffset? DueDate,
    int ProgressPercent,
    bool IsOverdue,
    SlaEscalationLevel EscalationLevel,
    Guid? KanbanColumnId,
    int KanbanOrderIndex,
    DateTimeOffset CreatedAt);

public sealed record TaskDetailDto(
    Guid Id,
    string Title,
    string? Description,
    WorkTaskStatus Status,
    WorkTaskPriority Priority,
    WorkTaskSource Source,
    Guid? ParentTaskId,
    Guid? TypeId,
    Guid? CategoryId,
    Guid? TemplateId,
    Guid? KanbanColumnId,
    int KanbanOrderIndex,
    Guid? ResponsibleUserId,
    Guid? ResponsibleDepartmentId,
    Guid? ResponsibleTeamId,
    DateTimeOffset? StartDate,
    DateTimeOffset? DueDate,
    decimal? PlannedHours,
    decimal? EstimatedHours,
    decimal? ActualHours,
    decimal? RemainingHours,
    int ProgressPercent,
    Guid? SlaPolicyId,
    bool IsOverdue,
    SlaEscalationLevel EscalationLevel,
    DateTimeOffset? ReminderDate,
    DateTimeOffset? CompletedAt,
    Guid? RelatedMeetingId,
    Guid? RelatedAgendaItemId,
    Guid? RelatedMinutesSectionId,
    Guid? RelatedDiscussionItemId,
    Guid? RelatedDecisionId,
    Guid? PendingActionItemId,
    IReadOnlyList<TaskAssigneeDto> Assignees,
    IReadOnlyList<Guid> TagIds,
    IReadOnlyList<TaskChecklistItemDto> ChecklistItems,
    IReadOnlyList<TaskDependencyDto> Dependencies,
    IReadOnlyList<TaskCommentDto> Comments,
    IReadOnlyList<TaskAttachmentDto> Attachments,
    IReadOnlyList<TaskLinkedObjectDto> Links,
    IReadOnlyList<TaskDocumentLinkDto> Documents,
    IReadOnlyList<TaskSubtaskSummaryDto> Subtasks,
    IReadOnlyList<TaskActivityEventDto> RecentActivity);

public sealed record TaskAssigneeDto(Guid UserId, WorkTaskAssigneeRole Role);
public sealed record TaskChecklistItemDto(Guid Id, string Title, bool IsCompleted, int OrderIndex);
public sealed record TaskDependencyDto(Guid Id, Guid RelatedTaskId, WorkTaskDependencyType DependencyType);
public sealed record TaskCommentDto(Guid Id, string Content, Guid? MentionedUserId, Guid AuthorUserId, DateTimeOffset CreatedAt);
public sealed record TaskAttachmentDto(Guid Id, string Name, string? Url, string? StorageKey, Guid UploadedByUserId, DateTimeOffset CreatedAt);
public sealed record TaskLinkedObjectDto(string ObjectType, Guid ObjectId);
public sealed record TaskDocumentLinkDto(Guid MeetingDocumentId);
public sealed record TaskSubtaskSummaryDto(Guid Id, string Title, WorkTaskStatus Status, int ProgressPercent);
public sealed record TaskActivityEventDto(WorkTaskActivityType ActivityType, Guid ActorUserId, DateTimeOffset OccurredAt, string Message);
public sealed record TaskChangeHistoryDto(Guid Id, string FieldName, string? OldValue, string? NewValue, Guid ChangedByUserId, DateTimeOffset ChangedAt);

// Create & update

public sealed record CreateTaskRequest(
    string Title,
    WorkTaskPriority Priority = WorkTaskPriority.Medium,
    WorkTaskSource Source = WorkTaskSource.Manual,
    Guid? ResponsibleUserId = null,
    Guid? ResponsibleDepartmentId = null,
    Guid? ResponsibleTeamId = null,
    Guid? ParentTaskId = null,
    Guid? TypeId = null,
    Guid? CategoryId = null,
    Guid? TemplateId = null,
    Guid? RelatedMeetingId = null,
    Guid? RelatedAgendaItemId = null,
    Guid? RelatedMinutesSectionId = null,
    Guid? RelatedDiscussionItemId = null,
    Guid? RelatedDecisionId = null,
    string? Description = null,
    DateTimeOffset? StartDate = null,
    DateTimeOffset? DueDate = null,
    IReadOnlyList<Guid>? TagIds = null);

public sealed record UpdateTaskRequest(
    string Title,
    string? Description,
    WorkTaskPriority Priority,
    Guid? TypeId,
    Guid? CategoryId,
    Guid? ResponsibleUserId,
    Guid? ResponsibleDepartmentId,
    Guid? ResponsibleTeamId,
    DateTimeOffset? StartDate,
    DateTimeOffset? DueDate,
    decimal? PlannedHours,
    decimal? EstimatedHours,
    decimal? ActualHours,
    decimal? RemainingHours,
    int ProgressPercent);

public sealed record SetTaskStatusRequest(WorkTaskStatus Status);

public sealed record AssignTaskUserRequest(Guid UserId, WorkTaskAssigneeRole Role);

public sealed record SetTaskResponsibleRequest(
    Guid? ResponsibleUserId,
    Guid? ResponsibleDepartmentId,
    Guid? ResponsibleTeamId);

public sealed record SyncTaskTagsRequest(IReadOnlyList<Guid> TagIds);

public sealed record AddTaskChecklistItemRequest(string Title, int OrderIndex);

public sealed record UpdateTaskChecklistItemRequest(string Title, int OrderIndex);

public sealed record ToggleTaskChecklistItemRequest(bool IsCompleted);

public sealed record AddTaskDependencyRequest(Guid RelatedTaskId, WorkTaskDependencyType DependencyType);

public sealed record AddTaskCommentRequest(string Content, Guid? MentionedUserId = null);

public sealed record AddTaskAttachmentRequest(string Name, string? Url = null, string? StorageKey = null);

public sealed record MoveTaskKanbanRequest(Guid? ColumnId, int OrderIndex);

public sealed record ApplyTaskSlaRequest(Guid? SlaPolicyId, DateTimeOffset? ReminderDate = null);

public sealed record CreateTaskFromTemplateRequest(
    Guid TemplateId,
    string? TitleOverride = null,
    Guid? ResponsibleUserId = null,
    DateTimeOffset? DueDate = null);

// Search & views

public sealed record TaskSearchFilter(
    WorkTaskStatus? Status = null,
    WorkTaskPriority? Priority = null,
    WorkTaskSource? Source = null,
    Guid? ResponsibleUserId = null,
    Guid? ResponsibleDepartmentId = null,
    Guid? ResponsibleTeamId = null,
    Guid? TypeId = null,
    Guid? CategoryId = null,
    Guid? ParentTaskId = null,
    Guid? MeetingId = null,
    Guid? DecisionId = null,
    Guid? KanbanColumnId = null,
    bool? IsOverdue = null,
    SlaEscalationLevel? EscalationLevel = null,
    DateTimeOffset? DueFrom = null,
    DateTimeOffset? DueTo = null,
    DateTimeOffset? From = null,
    DateTimeOffset? To = null,
    string? Keywords = null);

// Dashboard

public sealed record TaskDashboardDto(
    IReadOnlyList<TaskCountByStatusDto> ByStatus,
    IReadOnlyList<TaskCountByPriorityDto> ByPriority,
    IReadOnlyList<TaskCountByDepartmentDto> ByDepartment,
    IReadOnlyList<TaskListItemDto> OverdueTasks,
    IReadOnlyList<TaskListItemDto> UpcomingDeadlines,
    TaskPersonalWorkloadDto PersonalWorkload);

public sealed record TaskCountByStatusDto(WorkTaskStatus Status, int Count);
public sealed record TaskCountByPriorityDto(WorkTaskPriority Priority, int Count);
public sealed record TaskCountByDepartmentDto(Guid? DepartmentId, int Count);
public sealed record TaskPersonalWorkloadDto(int AssignedCount, int InProgressCount, int DueThisWeekCount, decimal? TotalRemainingHours);

// Board (Kanban)

public sealed record TaskBoardDto(
    IReadOnlyList<TaskBoardColumnDto> Columns,
    string? SwimlaneKey);

public sealed record TaskBoardColumnDto(
    Guid? ColumnId,
    string Name,
    WorkTaskStatus? MappedStatus,
    int OrderIndex,
    IReadOnlyList<TaskBoardCardDto> Cards);

public sealed record TaskBoardCardDto(
    Guid TaskId,
    string Title,
    WorkTaskStatus Status,
    WorkTaskPriority Priority,
    int ProgressPercent,
    bool IsOverdue,
    Guid? ResponsibleUserId,
    DateTimeOffset? DueDate,
    int KanbanOrderIndex,
    IReadOnlyList<Guid> TagIds);

public sealed record TaskBoardQueryRequest(
    string? SwimlaneKey = null,
    Guid? DepartmentId = null,
    WorkTaskPriority? Priority = null);

// Calendar

public sealed record TaskCalendarEventDto(
    Guid TaskId,
    string Title,
    WorkTaskStatus Status,
    WorkTaskPriority Priority,
    DateTimeOffset Start,
    DateTimeOffset End,
    bool IsAllDay,
    Guid? ResponsibleUserId,
    bool IsOverdue);

public sealed record TaskCalendarQueryRequest(
    CalendarViewMode View,
    DateTimeOffset ReferenceDate,
    Guid? ResponsibleUserId = null,
    Guid? DepartmentId = null,
    Guid? TeamId = null);

// Catalog

public sealed record TaskTypeDto(Guid Id, string Name, string? Description, bool IsActive);
public sealed record CreateTaskTypeRequest(string Name, string? Description = null);
public sealed record UpdateTaskTypeRequest(string Name, string? Description, bool IsActive);

public sealed record TaskCategoryDto(Guid Id, string Name, string? Description, string? Color, bool IsActive);
public sealed record CreateTaskCategoryRequest(string Name, string? Description = null, string? Color = null);
public sealed record UpdateTaskCategoryRequest(string Name, string? Description, string? Color, bool IsActive);

public sealed record TaskTagDto(Guid Id, string Name, string? Color, bool IsActive);
public sealed record CreateTaskTagRequest(string Name, string? Color = null);
public sealed record UpdateTaskTagRequest(string Name, string? Color, bool IsActive);

public sealed record TaskTemplateDto(
    Guid Id,
    string Name,
    string? Description,
    Guid? TypeId,
    Guid? CategoryId,
    WorkTaskPriority DefaultPriority,
    decimal? DefaultEstimatedHours,
    string? ChecklistJson,
    bool IsActive);

public sealed record CreateTaskTemplateRequest(
    string Name,
    string? Description = null,
    Guid? TypeId = null,
    Guid? CategoryId = null,
    WorkTaskPriority DefaultPriority = WorkTaskPriority.Medium,
    decimal? DefaultEstimatedHours = null,
    string? ChecklistJson = null);

public sealed record UpdateTaskTemplateRequest(
    string Name,
    string? Description,
    Guid? TypeId,
    Guid? CategoryId,
    WorkTaskPriority DefaultPriority,
    decimal? DefaultEstimatedHours,
    string? ChecklistJson,
    bool IsActive);

public sealed record TaskSlaPolicyDto(
    Guid Id,
    string Name,
    string? Description,
    int WarningHoursBeforeDue,
    int EscalationHoursAfterDue,
    bool IsActive);

public sealed record CreateTaskSlaPolicyRequest(
    string Name,
    string? Description = null,
    int WarningHoursBeforeDue = 24,
    int EscalationHoursAfterDue = 0);

public sealed record UpdateTaskSlaPolicyRequest(
    string Name,
    string? Description,
    int WarningHoursBeforeDue,
    int EscalationHoursAfterDue,
    bool IsActive);

public sealed record TaskKanbanColumnDto(
    Guid Id,
    string Name,
    WorkTaskStatus? MappedStatus,
    int OrderIndex,
    string? SwimlaneKey,
    bool IsActive);

public sealed record CreateTaskKanbanColumnRequest(
    string Name,
    WorkTaskStatus? MappedStatus = null,
    int OrderIndex = 0,
    string? SwimlaneKey = null);

public sealed record UpdateTaskKanbanColumnRequest(
    string Name,
    WorkTaskStatus? MappedStatus,
    int OrderIndex,
    string? SwimlaneKey,
    bool IsActive);

// Assignment requests

public enum TaskAssignmentRequestStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2,
    Cancelled = 3
}

public sealed record TaskAssignmentRequestDto(
    Guid Id,
    Guid TaskId,
    Guid RequestedByUserId,
    Guid TargetUserId,
    WorkTaskAssigneeRole RequestedRole,
    TaskAssignmentRequestStatus Status,
    string? Note,
    Guid? RespondedByUserId,
    DateTimeOffset? RespondedAt,
    DateTimeOffset CreatedAt);

public sealed record CreateTaskAssignmentRequest(
    Guid TargetUserId,
    WorkTaskAssigneeRole RequestedRole,
    string? Note = null);

public sealed record RespondTaskAssignmentRequest(string? Note = null);

// Workflow integration (Phase 9+)

public sealed record TaskWorkflowIntegrationPointDto(
    Guid Id,
    Guid TaskId,
    string IntegrationKey,
    string? PayloadJson,
    bool IsEnabled);

public sealed record ConfigureTaskWorkflowIntegrationRequest(
    string IntegrationKey,
    string? PayloadJson,
    bool IsEnabled = true);
