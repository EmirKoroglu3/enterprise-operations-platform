using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Application.Tasks.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Tasks;

public sealed record SearchTasksQuery(PaginationRequest Pagination, TaskSearchFilter Filter) : IRequest<Result<PaginatedList<TaskListItemDto>>>;

public sealed class SearchTasksQueryValidator : AbstractValidator<SearchTasksQuery>
{
    public SearchTasksQueryValidator()
    {
        RuleFor(x => x.Pagination.PageNumber).GreaterThan(0);
        RuleFor(x => x.Pagination.PageSize).InclusiveBetween(1, 200);
        RuleFor(x => x.Filter.Keywords).MaximumLength(200).When(x => x.Filter.Keywords is not null);
    }
}

public sealed class SearchTasksQueryHandler : IRequestHandler<SearchTasksQuery, Result<PaginatedList<TaskListItemDto>>>
{
    private readonly ITaskService _service;
    public SearchTasksQueryHandler(ITaskService service) => _service = service;
    public Task<Result<PaginatedList<TaskListItemDto>>> Handle(SearchTasksQuery request, CancellationToken ct) =>
        _service.SearchAsync(request.Pagination, request.Filter, ct);
}

public sealed record GetTaskByIdQuery(Guid TaskId) : IRequest<Result<TaskDetailDto>>;

public sealed class GetTaskByIdQueryValidator : AbstractValidator<GetTaskByIdQuery>
{
    public GetTaskByIdQueryValidator() => RuleFor(x => x.TaskId).NotEmpty();
}

public sealed class GetTaskByIdQueryHandler : IRequestHandler<GetTaskByIdQuery, Result<TaskDetailDto>>
{
    private readonly ITaskService _service;
    public GetTaskByIdQueryHandler(ITaskService service) => _service = service;
    public Task<Result<TaskDetailDto>> Handle(GetTaskByIdQuery request, CancellationToken ct) =>
        _service.GetByIdAsync(request.TaskId, ct);
}

public sealed record GetMyTasksQuery(PaginationRequest Pagination, TaskSearchFilter Filter) : IRequest<Result<PaginatedList<TaskListItemDto>>>;

public sealed class GetMyTasksQueryValidator : AbstractValidator<GetMyTasksQuery>
{
    public GetMyTasksQueryValidator()
    {
        RuleFor(x => x.Pagination.PageNumber).GreaterThan(0);
        RuleFor(x => x.Pagination.PageSize).InclusiveBetween(1, 200);
    }
}

public sealed class GetMyTasksQueryHandler : IRequestHandler<GetMyTasksQuery, Result<PaginatedList<TaskListItemDto>>>
{
    private readonly ITaskService _service;
    public GetMyTasksQueryHandler(ITaskService service) => _service = service;
    public Task<Result<PaginatedList<TaskListItemDto>>> Handle(GetMyTasksQuery request, CancellationToken ct) =>
        _service.GetMyTasksAsync(request.Pagination, request.Filter, ct);
}

public sealed record GetDepartmentTasksQuery(Guid DepartmentId, PaginationRequest Pagination, TaskSearchFilter Filter) : IRequest<Result<PaginatedList<TaskListItemDto>>>;

public sealed class GetDepartmentTasksQueryValidator : AbstractValidator<GetDepartmentTasksQuery>
{
    public GetDepartmentTasksQueryValidator()
    {
        RuleFor(x => x.DepartmentId).NotEmpty();
        RuleFor(x => x.Pagination.PageNumber).GreaterThan(0);
        RuleFor(x => x.Pagination.PageSize).InclusiveBetween(1, 200);
    }
}

public sealed class GetDepartmentTasksQueryHandler : IRequestHandler<GetDepartmentTasksQuery, Result<PaginatedList<TaskListItemDto>>>
{
    private readonly ITaskService _service;
    public GetDepartmentTasksQueryHandler(ITaskService service) => _service = service;
    public Task<Result<PaginatedList<TaskListItemDto>>> Handle(GetDepartmentTasksQuery request, CancellationToken ct) =>
        _service.GetDepartmentTasksAsync(request.DepartmentId, request.Pagination, request.Filter, ct);
}

public sealed record GetTeamTasksQuery(Guid TeamId, PaginationRequest Pagination, TaskSearchFilter Filter) : IRequest<Result<PaginatedList<TaskListItemDto>>>;

public sealed class GetTeamTasksQueryValidator : AbstractValidator<GetTeamTasksQuery>
{
    public GetTeamTasksQueryValidator()
    {
        RuleFor(x => x.TeamId).NotEmpty();
        RuleFor(x => x.Pagination.PageNumber).GreaterThan(0);
        RuleFor(x => x.Pagination.PageSize).InclusiveBetween(1, 200);
    }
}

public sealed class GetTeamTasksQueryHandler : IRequestHandler<GetTeamTasksQuery, Result<PaginatedList<TaskListItemDto>>>
{
    private readonly ITaskService _service;
    public GetTeamTasksQueryHandler(ITaskService service) => _service = service;
    public Task<Result<PaginatedList<TaskListItemDto>>> Handle(GetTeamTasksQuery request, CancellationToken ct) =>
        _service.GetTeamTasksAsync(request.TeamId, request.Pagination, request.Filter, ct);
}

public sealed record GetCompanyTasksQuery(PaginationRequest Pagination, TaskSearchFilter Filter) : IRequest<Result<PaginatedList<TaskListItemDto>>>;

public sealed class GetCompanyTasksQueryValidator : AbstractValidator<GetCompanyTasksQuery>
{
    public GetCompanyTasksQueryValidator()
    {
        RuleFor(x => x.Pagination.PageNumber).GreaterThan(0);
        RuleFor(x => x.Pagination.PageSize).InclusiveBetween(1, 200);
    }
}

public sealed class GetCompanyTasksQueryHandler : IRequestHandler<GetCompanyTasksQuery, Result<PaginatedList<TaskListItemDto>>>
{
    private readonly ITaskService _service;
    public GetCompanyTasksQueryHandler(ITaskService service) => _service = service;
    public Task<Result<PaginatedList<TaskListItemDto>>> Handle(GetCompanyTasksQuery request, CancellationToken ct) =>
        _service.GetCompanyTasksAsync(request.Pagination, request.Filter, ct);
}

public sealed record GetOverdueTasksQuery(PaginationRequest Pagination, TaskSearchFilter Filter) : IRequest<Result<PaginatedList<TaskListItemDto>>>;

public sealed class GetOverdueTasksQueryValidator : AbstractValidator<GetOverdueTasksQuery>
{
    public GetOverdueTasksQueryValidator()
    {
        RuleFor(x => x.Pagination.PageNumber).GreaterThan(0);
        RuleFor(x => x.Pagination.PageSize).InclusiveBetween(1, 200);
    }
}

public sealed class GetOverdueTasksQueryHandler : IRequestHandler<GetOverdueTasksQuery, Result<PaginatedList<TaskListItemDto>>>
{
    private readonly ITaskService _service;
    public GetOverdueTasksQueryHandler(ITaskService service) => _service = service;
    public Task<Result<PaginatedList<TaskListItemDto>>> Handle(GetOverdueTasksQuery request, CancellationToken ct) =>
        _service.GetOverdueTasksAsync(request.Pagination, request.Filter, ct);
}

public sealed record GetUpcomingTasksQuery(PaginationRequest Pagination, TaskSearchFilter Filter) : IRequest<Result<PaginatedList<TaskListItemDto>>>;

public sealed class GetUpcomingTasksQueryValidator : AbstractValidator<GetUpcomingTasksQuery>
{
    public GetUpcomingTasksQueryValidator()
    {
        RuleFor(x => x.Pagination.PageNumber).GreaterThan(0);
        RuleFor(x => x.Pagination.PageSize).InclusiveBetween(1, 200);
    }
}

public sealed class GetUpcomingTasksQueryHandler : IRequestHandler<GetUpcomingTasksQuery, Result<PaginatedList<TaskListItemDto>>>
{
    private readonly ITaskService _service;
    public GetUpcomingTasksQueryHandler(ITaskService service) => _service = service;
    public Task<Result<PaginatedList<TaskListItemDto>>> Handle(GetUpcomingTasksQuery request, CancellationToken ct) =>
        _service.GetUpcomingTasksAsync(request.Pagination, request.Filter, ct);
}

public sealed record GetTaskBoardQuery(TaskBoardQueryRequest Request) : IRequest<Result<TaskBoardDto>>;

public sealed class GetTaskBoardQueryHandler : IRequestHandler<GetTaskBoardQuery, Result<TaskBoardDto>>
{
    private readonly ITaskService _service;
    public GetTaskBoardQueryHandler(ITaskService service) => _service = service;
    public Task<Result<TaskBoardDto>> Handle(GetTaskBoardQuery request, CancellationToken ct) =>
        _service.GetBoardAsync(request.Request, ct);
}

public sealed record GetTaskCalendarQuery(TaskCalendarQueryRequest Request) : IRequest<Result<IReadOnlyList<TaskCalendarEventDto>>>;

public sealed class GetTaskCalendarQueryValidator : AbstractValidator<GetTaskCalendarQuery>
{
    public GetTaskCalendarQueryValidator() => RuleFor(x => x.Request.ReferenceDate).NotEmpty();
}

public sealed class GetTaskCalendarQueryHandler : IRequestHandler<GetTaskCalendarQuery, Result<IReadOnlyList<TaskCalendarEventDto>>>
{
    private readonly ITaskService _service;
    public GetTaskCalendarQueryHandler(ITaskService service) => _service = service;
    public Task<Result<IReadOnlyList<TaskCalendarEventDto>>> Handle(GetTaskCalendarQuery request, CancellationToken ct) =>
        _service.GetCalendarAsync(request.Request, ct);
}

public sealed record GetTaskDashboardQuery() : IRequest<Result<TaskDashboardDto>>;

public sealed class GetTaskDashboardQueryHandler : IRequestHandler<GetTaskDashboardQuery, Result<TaskDashboardDto>>
{
    private readonly ITaskService _service;
    public GetTaskDashboardQueryHandler(ITaskService service) => _service = service;
    public Task<Result<TaskDashboardDto>> Handle(GetTaskDashboardQuery request, CancellationToken ct) =>
        _service.GetDashboardAsync(ct);
}

public sealed record GetTaskActivityQuery(Guid TaskId) : IRequest<Result<IReadOnlyList<TaskActivityEventDto>>>;

public sealed class GetTaskActivityQueryValidator : AbstractValidator<GetTaskActivityQuery>
{
    public GetTaskActivityQueryValidator() => RuleFor(x => x.TaskId).NotEmpty();
}

public sealed class GetTaskActivityQueryHandler : IRequestHandler<GetTaskActivityQuery, Result<IReadOnlyList<TaskActivityEventDto>>>
{
    private readonly ITaskService _service;
    public GetTaskActivityQueryHandler(ITaskService service) => _service = service;
    public Task<Result<IReadOnlyList<TaskActivityEventDto>>> Handle(GetTaskActivityQuery request, CancellationToken ct) =>
        _service.GetActivityAsync(request.TaskId, ct);
}

public sealed record GetTaskChangeHistoryQuery(Guid TaskId) : IRequest<Result<IReadOnlyList<TaskChangeHistoryDto>>>;

public sealed class GetTaskChangeHistoryQueryValidator : AbstractValidator<GetTaskChangeHistoryQuery>
{
    public GetTaskChangeHistoryQueryValidator() => RuleFor(x => x.TaskId).NotEmpty();
}

public sealed class GetTaskChangeHistoryQueryHandler : IRequestHandler<GetTaskChangeHistoryQuery, Result<IReadOnlyList<TaskChangeHistoryDto>>>
{
    private readonly ITaskService _service;
    public GetTaskChangeHistoryQueryHandler(ITaskService service) => _service = service;
    public Task<Result<IReadOnlyList<TaskChangeHistoryDto>>> Handle(GetTaskChangeHistoryQuery request, CancellationToken ct) =>
        _service.GetChangeHistoryAsync(request.TaskId, ct);
}

public sealed record GetTaskAssignmentRequestsQuery(Guid TaskId) : IRequest<Result<IReadOnlyList<TaskAssignmentRequestDto>>>;

public sealed class GetTaskAssignmentRequestsQueryValidator : AbstractValidator<GetTaskAssignmentRequestsQuery>
{
    public GetTaskAssignmentRequestsQueryValidator() => RuleFor(x => x.TaskId).NotEmpty();
}

public sealed class GetTaskAssignmentRequestsQueryHandler : IRequestHandler<GetTaskAssignmentRequestsQuery, Result<IReadOnlyList<TaskAssignmentRequestDto>>>
{
    private readonly ITaskService _service;
    public GetTaskAssignmentRequestsQueryHandler(ITaskService service) => _service = service;
    public Task<Result<IReadOnlyList<TaskAssignmentRequestDto>>> Handle(GetTaskAssignmentRequestsQuery request, CancellationToken ct) =>
        _service.GetAssignmentRequestsAsync(request.TaskId, ct);
}

public sealed record GetTaskWorkflowIntegrationPointsQuery(Guid TaskId) : IRequest<Result<IReadOnlyList<TaskWorkflowIntegrationPointDto>>>;

public sealed class GetTaskWorkflowIntegrationPointsQueryValidator : AbstractValidator<GetTaskWorkflowIntegrationPointsQuery>
{
    public GetTaskWorkflowIntegrationPointsQueryValidator() => RuleFor(x => x.TaskId).NotEmpty();
}

public sealed class GetTaskWorkflowIntegrationPointsQueryHandler : IRequestHandler<GetTaskWorkflowIntegrationPointsQuery, Result<IReadOnlyList<TaskWorkflowIntegrationPointDto>>>
{
    private readonly ITaskService _service;
    public GetTaskWorkflowIntegrationPointsQueryHandler(ITaskService service) => _service = service;
    public Task<Result<IReadOnlyList<TaskWorkflowIntegrationPointDto>>> Handle(GetTaskWorkflowIntegrationPointsQuery request, CancellationToken ct) =>
        _service.GetWorkflowIntegrationPointsAsync(request.TaskId, ct);
}
