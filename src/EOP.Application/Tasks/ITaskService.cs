using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Application.Tasks.Models;
using EOP.Domain.Tasks.Enums;
using EOP.SharedKernel.Results;

namespace EOP.Application.Tasks;

public interface ITaskService
{
    Task<Result<PaginatedList<TaskListItemDto>>> SearchAsync(
        PaginationRequest pagination,
        TaskSearchFilter filter,
        CancellationToken ct = default);

    Task<Result<TaskDetailDto>> GetByIdAsync(Guid taskId, CancellationToken ct = default);

    Task<Result<Guid>> CreateAsync(CreateTaskRequest request, CancellationToken ct = default);

    Task<Result> UpdateAsync(Guid taskId, UpdateTaskRequest request, CancellationToken ct = default);

    Task<Result> DeleteAsync(Guid taskId, CancellationToken ct = default);

    Task<Result<Guid>> ConvertPendingActionItemAsync(Guid pendingActionItemId, CancellationToken ct = default);

    Task<Result<Guid>> CreateFromTemplateAsync(Guid templateId, CreateTaskFromTemplateRequest request, CancellationToken ct = default);

    Task<Result> SetStatusAsync(Guid taskId, WorkTaskStatus status, CancellationToken ct = default);

    Task<Result> CancelAsync(Guid taskId, string reason, CancellationToken ct = default);

    Task<Result> AssignUserAsync(Guid taskId, AssignTaskUserRequest request, CancellationToken ct = default);

    Task<Result> UnassignUserAsync(Guid taskId, Guid userId, WorkTaskAssigneeRole role, CancellationToken ct = default);

    Task<Result> SetResponsibleAsync(Guid taskId, SetTaskResponsibleRequest request, CancellationToken ct = default);

    Task<Result> SyncTagsAsync(Guid taskId, SyncTaskTagsRequest request, CancellationToken ct = default);

    Task<Result<Guid>> AddChecklistItemAsync(Guid taskId, AddTaskChecklistItemRequest request, CancellationToken ct = default);

    Task<Result> UpdateChecklistItemAsync(Guid taskId, Guid checklistItemId, UpdateTaskChecklistItemRequest request, CancellationToken ct = default);

    Task<Result> ToggleChecklistItemAsync(Guid taskId, Guid checklistItemId, bool isCompleted, CancellationToken ct = default);

    Task<Result> RemoveChecklistItemAsync(Guid taskId, Guid checklistItemId, CancellationToken ct = default);

    Task<Result> AddDependencyAsync(Guid taskId, AddTaskDependencyRequest request, CancellationToken ct = default);

    Task<Result> RemoveDependencyAsync(Guid taskId, Guid dependencyId, CancellationToken ct = default);

    Task<Result> AddCommentAsync(Guid taskId, AddTaskCommentRequest request, CancellationToken ct = default);

    Task<Result<Guid>> AddAttachmentAsync(Guid taskId, AddTaskAttachmentRequest request, CancellationToken ct = default);

    Task<Result> RemoveAttachmentAsync(Guid taskId, Guid attachmentId, CancellationToken ct = default);

    Task<Result> LinkObjectAsync(Guid taskId, string objectType, Guid objectId, CancellationToken ct = default);

    Task<Result> UnlinkObjectAsync(Guid taskId, string objectType, Guid objectId, CancellationToken ct = default);

    Task<Result> LinkDocumentAsync(Guid taskId, Guid meetingDocumentId, CancellationToken ct = default);

    Task<Result> UnlinkDocumentAsync(Guid taskId, Guid meetingDocumentId, CancellationToken ct = default);

    Task<Result> MoveKanbanAsync(Guid taskId, MoveTaskKanbanRequest request, CancellationToken ct = default);

    Task<Result> ApplySlaAsync(Guid taskId, ApplyTaskSlaRequest request, CancellationToken ct = default);

    Task<Result<Guid>> RequestAssignmentAsync(Guid taskId, CreateTaskAssignmentRequest request, CancellationToken ct = default);

    Task<Result> ApproveAssignmentRequestAsync(Guid taskId, Guid requestId, RespondTaskAssignmentRequest request, CancellationToken ct = default);

    Task<Result> RejectAssignmentRequestAsync(Guid taskId, Guid requestId, RespondTaskAssignmentRequest request, CancellationToken ct = default);

    Task<Result> CancelAssignmentRequestAsync(Guid taskId, Guid requestId, CancellationToken ct = default);

    Task<Result> ConfigureWorkflowIntegrationPointAsync(Guid taskId, ConfigureTaskWorkflowIntegrationRequest request, CancellationToken ct = default);

    Task<Result<PaginatedList<TaskListItemDto>>> GetMyTasksAsync(
        PaginationRequest pagination,
        TaskSearchFilter filter,
        CancellationToken ct = default);

    Task<Result<PaginatedList<TaskListItemDto>>> GetDepartmentTasksAsync(
        Guid departmentId,
        PaginationRequest pagination,
        TaskSearchFilter filter,
        CancellationToken ct = default);

    Task<Result<PaginatedList<TaskListItemDto>>> GetTeamTasksAsync(
        Guid teamId,
        PaginationRequest pagination,
        TaskSearchFilter filter,
        CancellationToken ct = default);

    Task<Result<PaginatedList<TaskListItemDto>>> GetCompanyTasksAsync(
        PaginationRequest pagination,
        TaskSearchFilter filter,
        CancellationToken ct = default);

    Task<Result<PaginatedList<TaskListItemDto>>> GetOverdueTasksAsync(
        PaginationRequest pagination,
        TaskSearchFilter filter,
        CancellationToken ct = default);

    Task<Result<PaginatedList<TaskListItemDto>>> GetUpcomingTasksAsync(
        PaginationRequest pagination,
        TaskSearchFilter filter,
        CancellationToken ct = default);

    Task<Result<TaskBoardDto>> GetBoardAsync(TaskBoardQueryRequest request, CancellationToken ct = default);

    Task<Result<IReadOnlyList<TaskCalendarEventDto>>> GetCalendarAsync(TaskCalendarQueryRequest request, CancellationToken ct = default);

    Task<Result<TaskDashboardDto>> GetDashboardAsync(CancellationToken ct = default);

    Task<Result<IReadOnlyList<TaskActivityEventDto>>> GetActivityAsync(Guid taskId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<TaskChangeHistoryDto>>> GetChangeHistoryAsync(Guid taskId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<TaskAssignmentRequestDto>>> GetAssignmentRequestsAsync(Guid taskId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<TaskWorkflowIntegrationPointDto>>> GetWorkflowIntegrationPointsAsync(Guid taskId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<TaskTypeDto>>> GetTypesAsync(CancellationToken ct = default);
    Task<Result<Guid>> CreateTypeAsync(CreateTaskTypeRequest request, CancellationToken ct = default);
    Task<Result> UpdateTypeAsync(Guid typeId, UpdateTaskTypeRequest request, CancellationToken ct = default);
    Task<Result> DeleteTypeAsync(Guid typeId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<TaskCategoryDto>>> GetCategoriesAsync(CancellationToken ct = default);
    Task<Result<Guid>> CreateCategoryAsync(CreateTaskCategoryRequest request, CancellationToken ct = default);
    Task<Result> UpdateCategoryAsync(Guid categoryId, UpdateTaskCategoryRequest request, CancellationToken ct = default);
    Task<Result> DeleteCategoryAsync(Guid categoryId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<TaskTagDto>>> GetTagsAsync(CancellationToken ct = default);
    Task<Result<Guid>> CreateTagAsync(CreateTaskTagRequest request, CancellationToken ct = default);
    Task<Result> UpdateTagAsync(Guid tagId, UpdateTaskTagRequest request, CancellationToken ct = default);
    Task<Result> DeleteTagAsync(Guid tagId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<TaskTemplateDto>>> GetTemplatesAsync(CancellationToken ct = default);
    Task<Result<Guid>> CreateTemplateAsync(CreateTaskTemplateRequest request, CancellationToken ct = default);
    Task<Result> UpdateTemplateAsync(Guid templateId, UpdateTaskTemplateRequest request, CancellationToken ct = default);
    Task<Result> DeleteTemplateAsync(Guid templateId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<TaskSlaPolicyDto>>> GetSlaPoliciesAsync(CancellationToken ct = default);
    Task<Result<Guid>> CreateSlaPolicyAsync(CreateTaskSlaPolicyRequest request, CancellationToken ct = default);
    Task<Result> UpdateSlaPolicyAsync(Guid slaPolicyId, UpdateTaskSlaPolicyRequest request, CancellationToken ct = default);
    Task<Result> DeleteSlaPolicyAsync(Guid slaPolicyId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<TaskKanbanColumnDto>>> GetKanbanColumnsAsync(CancellationToken ct = default);
    Task<Result<Guid>> CreateKanbanColumnAsync(CreateTaskKanbanColumnRequest request, CancellationToken ct = default);
    Task<Result> UpdateKanbanColumnAsync(Guid columnId, UpdateTaskKanbanColumnRequest request, CancellationToken ct = default);
    Task<Result> DeleteKanbanColumnAsync(Guid columnId, CancellationToken ct = default);
}
