using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Application.Administration.Common;
using EOP.Application.Tasks;
using EOP.Application.Tasks.Models;
using EOP.Domain.Tasks.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Tasks;

[ApiController]
[Authorize]
[Route("api/tasks")]
[Tags("Tasks")]
public sealed class TasksController : ControllerBase
{
    private readonly IMediator _mediator;
    public TasksController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [RequirePermission("tasks.read")]
    public async Task<IActionResult> Search(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] WorkTaskStatus? status = null,
        [FromQuery] WorkTaskPriority? priority = null,
        [FromQuery] WorkTaskSource? source = null,
        [FromQuery] Guid? responsibleUserId = null,
        [FromQuery] Guid? responsibleDepartmentId = null,
        [FromQuery] Guid? responsibleTeamId = null,
        [FromQuery] Guid? typeId = null,
        [FromQuery] Guid? categoryId = null,
        [FromQuery] Guid? parentTaskId = null,
        [FromQuery] Guid? meetingId = null,
        [FromQuery] Guid? decisionId = null,
        [FromQuery] Guid? kanbanColumnId = null,
        [FromQuery] bool? isOverdue = null,
        [FromQuery] SlaEscalationLevel? escalationLevel = null,
        [FromQuery] DateTimeOffset? dueFrom = null,
        [FromQuery] DateTimeOffset? dueTo = null,
        [FromQuery] DateTimeOffset? from = null,
        [FromQuery] DateTimeOffset? to = null,
        [FromQuery] string? keywords = null,
        CancellationToken ct = default)
    {
        var pagination = new PaginationRequest(pageNumber, pageSize);
        var filter = BuildFilter(status, priority, source, responsibleUserId, responsibleDepartmentId, responsibleTeamId,
            typeId, categoryId, parentTaskId, meetingId, decisionId, kanbanColumnId, isOverdue, escalationLevel,
            dueFrom, dueTo, from, to, keywords);
        return (await _mediator.Send(new SearchTasksQuery(pagination, filter), ct)).ToActionResult();
    }

    [HttpGet("{taskId:guid}")]
    [RequirePermission("tasks.read")]
    public async Task<IActionResult> GetById(Guid taskId, CancellationToken ct)
        => (await _mediator.Send(new GetTaskByIdQuery(taskId), ct)).ToActionResult();

    [HttpPost]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> Create([FromBody] CreateTaskRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateTaskCommand(body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPut("{taskId:guid}")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> Update(Guid taskId, [FromBody] UpdateTaskRequest body, CancellationToken ct)
        => (await _mediator.Send(new UpdateTaskCommand(taskId, body), ct)).ToActionResult();

    [HttpDelete("{taskId:guid}")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> Delete(Guid taskId, CancellationToken ct)
        => (await _mediator.Send(new DeleteTaskCommand(taskId), ct)).ToActionResult();

    [HttpPost("from-pending/{pendingActionItemId:guid}")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> ConvertPending(Guid pendingActionItemId, CancellationToken ct)
    {
        var result = await _mediator.Send(new ConvertPendingActionItemCommand(pendingActionItemId), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPost("from-template/{templateId:guid}")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> CreateFromTemplate(Guid templateId, [FromBody] CreateTaskFromTemplateRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateTaskFromTemplateCommand(templateId, body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPost("{taskId:guid}/status")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> SetStatus(Guid taskId, [FromBody] SetTaskStatusRequest body, CancellationToken ct)
        => (await _mediator.Send(new SetTaskStatusCommand(taskId, body.Status), ct)).ToActionResult();

    [HttpPost("{taskId:guid}/cancel")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> Cancel(Guid taskId, [FromBody] CancelBody body, CancellationToken ct)
        => (await _mediator.Send(new CancelTaskCommand(taskId, body.Reason), ct)).ToActionResult();

    [HttpPost("{taskId:guid}/assign")]
    [RequirePermission("tasks.assign")]
    public async Task<IActionResult> Assign(Guid taskId, [FromBody] AssignTaskUserRequest body, CancellationToken ct)
        => (await _mediator.Send(new AssignTaskUserCommand(taskId, body), ct)).ToActionResult();

    [HttpDelete("{taskId:guid}/assign/{userId:guid}")]
    [RequirePermission("tasks.assign")]
    public async Task<IActionResult> Unassign(Guid taskId, Guid userId, [FromQuery] WorkTaskAssigneeRole role, CancellationToken ct)
        => (await _mediator.Send(new UnassignTaskUserCommand(taskId, userId, role), ct)).ToActionResult();

    [HttpPut("{taskId:guid}/responsible")]
    [RequirePermission("tasks.assign")]
    public async Task<IActionResult> SetResponsible(Guid taskId, [FromBody] SetTaskResponsibleRequest body, CancellationToken ct)
        => (await _mediator.Send(new SetTaskResponsibleCommand(taskId, body), ct)).ToActionResult();

    [HttpPut("{taskId:guid}/tags")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> SyncTags(Guid taskId, [FromBody] SyncTaskTagsRequest body, CancellationToken ct)
        => (await _mediator.Send(new SyncTaskTagsCommand(taskId, body), ct)).ToActionResult();

    [HttpPost("{taskId:guid}/checklist")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> AddChecklistItem(Guid taskId, [FromBody] AddTaskChecklistItemRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new AddTaskChecklistItemCommand(taskId, body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPut("{taskId:guid}/checklist/{checklistItemId:guid}")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> UpdateChecklistItem(Guid taskId, Guid checklistItemId, [FromBody] UpdateTaskChecklistItemRequest body, CancellationToken ct)
        => (await _mediator.Send(new UpdateTaskChecklistItemCommand(taskId, checklistItemId, body), ct)).ToActionResult();

    [HttpPost("{taskId:guid}/checklist/{checklistItemId:guid}/toggle")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> ToggleChecklistItem(Guid taskId, Guid checklistItemId, [FromBody] ToggleTaskChecklistItemRequest body, CancellationToken ct)
        => (await _mediator.Send(new ToggleTaskChecklistItemCommand(taskId, checklistItemId, body.IsCompleted), ct)).ToActionResult();

    [HttpDelete("{taskId:guid}/checklist/{checklistItemId:guid}")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> RemoveChecklistItem(Guid taskId, Guid checklistItemId, CancellationToken ct)
        => (await _mediator.Send(new RemoveTaskChecklistItemCommand(taskId, checklistItemId), ct)).ToActionResult();

    [HttpPost("{taskId:guid}/dependencies")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> AddDependency(Guid taskId, [FromBody] AddTaskDependencyRequest body, CancellationToken ct)
        => (await _mediator.Send(new AddTaskDependencyCommand(taskId, body), ct)).ToActionResult();

    [HttpDelete("{taskId:guid}/dependencies/{dependencyId:guid}")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> RemoveDependency(Guid taskId, Guid dependencyId, CancellationToken ct)
        => (await _mediator.Send(new RemoveTaskDependencyCommand(taskId, dependencyId), ct)).ToActionResult();

    [HttpPost("{taskId:guid}/comments")]
    [RequirePermission("tasks.read")]
    public async Task<IActionResult> AddComment(Guid taskId, [FromBody] AddTaskCommentRequest body, CancellationToken ct)
        => (await _mediator.Send(new AddTaskCommentCommand(taskId, body), ct)).ToActionResult();

    [HttpPost("{taskId:guid}/attachments")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> AddAttachment(Guid taskId, [FromBody] AddTaskAttachmentRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new AddTaskAttachmentCommand(taskId, body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpDelete("{taskId:guid}/attachments/{attachmentId:guid}")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> RemoveAttachment(Guid taskId, Guid attachmentId, CancellationToken ct)
        => (await _mediator.Send(new RemoveTaskAttachmentCommand(taskId, attachmentId), ct)).ToActionResult();

    [HttpPost("{taskId:guid}/links")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> LinkObject(Guid taskId, [FromBody] LinkObjectBody body, CancellationToken ct)
        => (await _mediator.Send(new LinkTaskObjectCommand(taskId, body.ObjectType, body.ObjectId), ct)).ToActionResult();

    [HttpDelete("{taskId:guid}/links")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> UnlinkObject(Guid taskId, [FromBody] LinkObjectBody body, CancellationToken ct)
        => (await _mediator.Send(new UnlinkTaskObjectCommand(taskId, body.ObjectType, body.ObjectId), ct)).ToActionResult();

    [HttpPost("{taskId:guid}/documents/{meetingDocumentId:guid}")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> LinkDocument(Guid taskId, Guid meetingDocumentId, CancellationToken ct)
        => (await _mediator.Send(new LinkTaskDocumentCommand(taskId, meetingDocumentId), ct)).ToActionResult();

    [HttpDelete("{taskId:guid}/documents/{meetingDocumentId:guid}")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> UnlinkDocument(Guid taskId, Guid meetingDocumentId, CancellationToken ct)
        => (await _mediator.Send(new UnlinkTaskDocumentCommand(taskId, meetingDocumentId), ct)).ToActionResult();

    [HttpPost("{taskId:guid}/kanban/move")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> MoveKanban(Guid taskId, [FromBody] MoveTaskKanbanRequest body, CancellationToken ct)
        => (await _mediator.Send(new MoveTaskKanbanCommand(taskId, body), ct)).ToActionResult();

    [HttpPost("{taskId:guid}/sla")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> ApplySla(Guid taskId, [FromBody] ApplyTaskSlaRequest body, CancellationToken ct)
        => (await _mediator.Send(new ApplyTaskSlaCommand(taskId, body), ct)).ToActionResult();

    [HttpPost("{taskId:guid}/assignment-requests")]
    [RequirePermission("tasks.assign")]
    public async Task<IActionResult> RequestAssignment(Guid taskId, [FromBody] CreateTaskAssignmentRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new RequestTaskAssignmentCommand(taskId, body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPost("{taskId:guid}/assignment-requests/{requestId:guid}/approve")]
    [RequirePermission("tasks.assign")]
    public async Task<IActionResult> ApproveAssignmentRequest(Guid taskId, Guid requestId, [FromBody] RespondTaskAssignmentRequest? body, CancellationToken ct)
        => (await _mediator.Send(new ApproveTaskAssignmentRequestCommand(taskId, requestId, body ?? new RespondTaskAssignmentRequest()), ct)).ToActionResult();

    [HttpPost("{taskId:guid}/assignment-requests/{requestId:guid}/reject")]
    [RequirePermission("tasks.assign")]
    public async Task<IActionResult> RejectAssignmentRequest(Guid taskId, Guid requestId, [FromBody] RespondTaskAssignmentRequest? body, CancellationToken ct)
        => (await _mediator.Send(new RejectTaskAssignmentRequestCommand(taskId, requestId, body ?? new RespondTaskAssignmentRequest()), ct)).ToActionResult();

    [HttpDelete("{taskId:guid}/assignment-requests/{requestId:guid}")]
    [RequirePermission("tasks.assign")]
    public async Task<IActionResult> CancelAssignmentRequest(Guid taskId, Guid requestId, CancellationToken ct)
        => (await _mediator.Send(new CancelTaskAssignmentRequestCommand(taskId, requestId), ct)).ToActionResult();

    [HttpPost("{taskId:guid}/workflow-integration")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> ConfigureWorkflowIntegration(Guid taskId, [FromBody] ConfigureTaskWorkflowIntegrationRequest body, CancellationToken ct)
        => (await _mediator.Send(new ConfigureTaskWorkflowIntegrationCommand(taskId, body), ct)).ToActionResult();

    [HttpGet("views/my")]
    [RequirePermission("tasks.read")]
    public async Task<IActionResult> MyTasks(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] WorkTaskStatus? status = null,
        [FromQuery] string? keywords = null,
        CancellationToken ct = default)
    {
        var pagination = new PaginationRequest(pageNumber, pageSize);
        var filter = new TaskSearchFilter(Status: status, Keywords: keywords);
        return (await _mediator.Send(new GetMyTasksQuery(pagination, filter), ct)).ToActionResult();
    }

    [HttpGet("views/department/{departmentId:guid}")]
    [RequirePermission("tasks.read")]
    public async Task<IActionResult> DepartmentTasks(
        Guid departmentId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] WorkTaskStatus? status = null,
        [FromQuery] string? keywords = null,
        CancellationToken ct = default)
    {
        var pagination = new PaginationRequest(pageNumber, pageSize);
        var filter = new TaskSearchFilter(Status: status, Keywords: keywords);
        return (await _mediator.Send(new GetDepartmentTasksQuery(departmentId, pagination, filter), ct)).ToActionResult();
    }

    [HttpGet("views/team/{teamId:guid}")]
    [RequirePermission("tasks.read")]
    public async Task<IActionResult> TeamTasks(
        Guid teamId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] WorkTaskStatus? status = null,
        [FromQuery] string? keywords = null,
        CancellationToken ct = default)
    {
        var pagination = new PaginationRequest(pageNumber, pageSize);
        var filter = new TaskSearchFilter(Status: status, Keywords: keywords);
        return (await _mediator.Send(new GetTeamTasksQuery(teamId, pagination, filter), ct)).ToActionResult();
    }

    [HttpGet("views/company")]
    [RequirePermission("tasks.read")]
    public async Task<IActionResult> CompanyTasks(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] WorkTaskStatus? status = null,
        [FromQuery] string? keywords = null,
        CancellationToken ct = default)
    {
        var pagination = new PaginationRequest(pageNumber, pageSize);
        var filter = new TaskSearchFilter(Status: status, Keywords: keywords);
        return (await _mediator.Send(new GetCompanyTasksQuery(pagination, filter), ct)).ToActionResult();
    }

    [HttpGet("views/overdue")]
    [RequirePermission("tasks.read")]
    public async Task<IActionResult> OverdueTasks(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var pagination = new PaginationRequest(pageNumber, pageSize);
        return (await _mediator.Send(new GetOverdueTasksQuery(pagination, new TaskSearchFilter()), ct)).ToActionResult();
    }

    [HttpGet("views/upcoming")]
    [RequirePermission("tasks.read")]
    public async Task<IActionResult> UpcomingTasks(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var pagination = new PaginationRequest(pageNumber, pageSize);
        return (await _mediator.Send(new GetUpcomingTasksQuery(pagination, new TaskSearchFilter()), ct)).ToActionResult();
    }

    [HttpGet("board")]
    [RequirePermission("tasks.read")]
    public async Task<IActionResult> Board(
        [FromQuery] string? swimlaneKey = null,
        [FromQuery] Guid? departmentId = null,
        [FromQuery] WorkTaskPriority? priority = null,
        CancellationToken ct = default)
        => (await _mediator.Send(new GetTaskBoardQuery(new TaskBoardQueryRequest(swimlaneKey, departmentId, priority)), ct)).ToActionResult();

    [HttpGet("calendar")]
    [RequirePermission("tasks.read")]
    public async Task<IActionResult> Calendar(
        [FromQuery] CalendarViewMode view = CalendarViewMode.Week,
        [FromQuery] DateTimeOffset? referenceDate = null,
        [FromQuery] Guid? responsibleUserId = null,
        [FromQuery] Guid? departmentId = null,
        [FromQuery] Guid? teamId = null,
        CancellationToken ct = default)
    {
        var request = new TaskCalendarQueryRequest(
            view,
            referenceDate ?? DateTimeOffset.UtcNow,
            responsibleUserId,
            departmentId,
            teamId);
        return (await _mediator.Send(new GetTaskCalendarQuery(request), ct)).ToActionResult();
    }

    [HttpGet("dashboard")]
    [RequirePermission("tasks.read")]
    public async Task<IActionResult> Dashboard(CancellationToken ct)
        => (await _mediator.Send(new GetTaskDashboardQuery(), ct)).ToActionResult();

    [HttpGet("{taskId:guid}/activity")]
    [RequirePermission("tasks.read")]
    public async Task<IActionResult> Activity(Guid taskId, CancellationToken ct)
        => (await _mediator.Send(new GetTaskActivityQuery(taskId), ct)).ToActionResult();

    [HttpGet("{taskId:guid}/change-history")]
    [RequirePermission("tasks.read")]
    public async Task<IActionResult> ChangeHistory(Guid taskId, CancellationToken ct)
        => (await _mediator.Send(new GetTaskChangeHistoryQuery(taskId), ct)).ToActionResult();

    [HttpGet("{taskId:guid}/assignment-requests")]
    [RequirePermission("tasks.read")]
    public async Task<IActionResult> AssignmentRequests(Guid taskId, CancellationToken ct)
        => (await _mediator.Send(new GetTaskAssignmentRequestsQuery(taskId), ct)).ToActionResult();

    [HttpGet("{taskId:guid}/workflow-integration")]
    [RequirePermission("tasks.read")]
    public async Task<IActionResult> WorkflowIntegrationPoints(Guid taskId, CancellationToken ct)
        => (await _mediator.Send(new GetTaskWorkflowIntegrationPointsQuery(taskId), ct)).ToActionResult();

    [HttpGet("catalog/types")]
    [RequirePermission("tasks.read")]
    public async Task<IActionResult> GetTypes(CancellationToken ct)
        => (await _mediator.Send(new GetTaskTypesQuery(), ct)).ToActionResult();

    [HttpPost("catalog/types")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> CreateType([FromBody] CreateTaskTypeRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateTaskTypeCommand(body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPut("catalog/types/{typeId:guid}")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> UpdateType(Guid typeId, [FromBody] UpdateTaskTypeRequest body, CancellationToken ct)
        => (await _mediator.Send(new UpdateTaskTypeCommand(typeId, body), ct)).ToActionResult();

    [HttpDelete("catalog/types/{typeId:guid}")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> DeleteType(Guid typeId, CancellationToken ct)
        => (await _mediator.Send(new DeleteTaskTypeCommand(typeId), ct)).ToActionResult();

    [HttpGet("catalog/categories")]
    [RequirePermission("tasks.read")]
    public async Task<IActionResult> GetCategories(CancellationToken ct)
        => (await _mediator.Send(new GetTaskCategoriesQuery(), ct)).ToActionResult();

    [HttpPost("catalog/categories")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> CreateCategory([FromBody] CreateTaskCategoryRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateTaskCategoryCommand(body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPut("catalog/categories/{categoryId:guid}")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> UpdateCategory(Guid categoryId, [FromBody] UpdateTaskCategoryRequest body, CancellationToken ct)
        => (await _mediator.Send(new UpdateTaskCategoryCommand(categoryId, body), ct)).ToActionResult();

    [HttpDelete("catalog/categories/{categoryId:guid}")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> DeleteCategory(Guid categoryId, CancellationToken ct)
        => (await _mediator.Send(new DeleteTaskCategoryCommand(categoryId), ct)).ToActionResult();

    [HttpGet("catalog/tags")]
    [RequirePermission("tasks.read")]
    public async Task<IActionResult> GetTags(CancellationToken ct)
        => (await _mediator.Send(new GetTaskTagsQuery(), ct)).ToActionResult();

    [HttpPost("catalog/tags")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> CreateTag([FromBody] CreateTaskTagRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateTaskTagCommand(body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPut("catalog/tags/{tagId:guid}")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> UpdateTag(Guid tagId, [FromBody] UpdateTaskTagRequest body, CancellationToken ct)
        => (await _mediator.Send(new UpdateTaskTagCommand(tagId, body), ct)).ToActionResult();

    [HttpDelete("catalog/tags/{tagId:guid}")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> DeleteTag(Guid tagId, CancellationToken ct)
        => (await _mediator.Send(new DeleteTaskTagCommand(tagId), ct)).ToActionResult();

    [HttpGet("catalog/templates")]
    [RequirePermission("tasks.read")]
    public async Task<IActionResult> GetTemplates(CancellationToken ct)
        => (await _mediator.Send(new GetTaskTemplatesQuery(), ct)).ToActionResult();

    [HttpPost("catalog/templates")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> CreateTemplate([FromBody] CreateTaskTemplateRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateTaskTemplateCommand(body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPut("catalog/templates/{templateId:guid}")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> UpdateTemplate(Guid templateId, [FromBody] UpdateTaskTemplateRequest body, CancellationToken ct)
        => (await _mediator.Send(new UpdateTaskTemplateCommand(templateId, body), ct)).ToActionResult();

    [HttpDelete("catalog/templates/{templateId:guid}")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> DeleteTemplate(Guid templateId, CancellationToken ct)
        => (await _mediator.Send(new DeleteTaskTemplateCommand(templateId), ct)).ToActionResult();

    [HttpGet("catalog/sla-policies")]
    [RequirePermission("tasks.read")]
    public async Task<IActionResult> GetSlaPolicies(CancellationToken ct)
        => (await _mediator.Send(new GetTaskSlaPoliciesQuery(), ct)).ToActionResult();

    [HttpPost("catalog/sla-policies")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> CreateSlaPolicy([FromBody] CreateTaskSlaPolicyRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateTaskSlaPolicyCommand(body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPut("catalog/sla-policies/{slaPolicyId:guid}")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> UpdateSlaPolicy(Guid slaPolicyId, [FromBody] UpdateTaskSlaPolicyRequest body, CancellationToken ct)
        => (await _mediator.Send(new UpdateTaskSlaPolicyCommand(slaPolicyId, body), ct)).ToActionResult();

    [HttpDelete("catalog/sla-policies/{slaPolicyId:guid}")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> DeleteSlaPolicy(Guid slaPolicyId, CancellationToken ct)
        => (await _mediator.Send(new DeleteTaskSlaPolicyCommand(slaPolicyId), ct)).ToActionResult();

    [HttpGet("catalog/kanban-columns")]
    [RequirePermission("tasks.read")]
    public async Task<IActionResult> GetKanbanColumns(CancellationToken ct)
        => (await _mediator.Send(new GetTaskKanbanColumnsQuery(), ct)).ToActionResult();

    [HttpPost("catalog/kanban-columns")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> CreateKanbanColumn([FromBody] CreateTaskKanbanColumnRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateTaskKanbanColumnCommand(body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPut("catalog/kanban-columns/{columnId:guid}")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> UpdateKanbanColumn(Guid columnId, [FromBody] UpdateTaskKanbanColumnRequest body, CancellationToken ct)
        => (await _mediator.Send(new UpdateTaskKanbanColumnCommand(columnId, body), ct)).ToActionResult();

    [HttpDelete("catalog/kanban-columns/{columnId:guid}")]
    [RequirePermission("tasks.manage")]
    public async Task<IActionResult> DeleteKanbanColumn(Guid columnId, CancellationToken ct)
        => (await _mediator.Send(new DeleteTaskKanbanColumnCommand(columnId), ct)).ToActionResult();

    private static TaskSearchFilter BuildFilter(
        WorkTaskStatus? status,
        WorkTaskPriority? priority,
        WorkTaskSource? source,
        Guid? responsibleUserId,
        Guid? responsibleDepartmentId,
        Guid? responsibleTeamId,
        Guid? typeId,
        Guid? categoryId,
        Guid? parentTaskId,
        Guid? meetingId,
        Guid? decisionId,
        Guid? kanbanColumnId,
        bool? isOverdue,
        SlaEscalationLevel? escalationLevel,
        DateTimeOffset? dueFrom,
        DateTimeOffset? dueTo,
        DateTimeOffset? from,
        DateTimeOffset? to,
        string? keywords)
        => new(status, priority, source, responsibleUserId, responsibleDepartmentId, responsibleTeamId,
            typeId, categoryId, parentTaskId, meetingId, decisionId, kanbanColumnId, isOverdue,
            escalationLevel, dueFrom, dueTo, from, to, keywords);

    public sealed record CancelBody(string Reason);
    public sealed record LinkObjectBody(string ObjectType, Guid ObjectId);
}
