using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Application.Workflows.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Workflows;

public sealed record SearchWorkflowDefinitionsQuery(PaginationRequest Pagination, WorkflowSearchFilter Filter)
    : IRequest<Result<PaginatedList<WorkflowDefinitionListItemDto>>>;

public sealed class SearchWorkflowDefinitionsQueryValidator : AbstractValidator<SearchWorkflowDefinitionsQuery>
{
    public SearchWorkflowDefinitionsQueryValidator()
    {
        RuleFor(x => x.Pagination.PageNumber).GreaterThan(0);
        RuleFor(x => x.Pagination.PageSize).InclusiveBetween(1, 200);
        RuleFor(x => x.Filter.Keywords).MaximumLength(200).When(x => x.Filter.Keywords is not null);
    }
}

public sealed class SearchWorkflowDefinitionsQueryHandler
    : IRequestHandler<SearchWorkflowDefinitionsQuery, Result<PaginatedList<WorkflowDefinitionListItemDto>>>
{
    private readonly IWorkflowService _service;
    public SearchWorkflowDefinitionsQueryHandler(IWorkflowService service) => _service = service;
    public Task<Result<PaginatedList<WorkflowDefinitionListItemDto>>> Handle(SearchWorkflowDefinitionsQuery request, CancellationToken ct) =>
        _service.SearchDefinitionsAsync(request.Pagination, request.Filter, ct);
}

public sealed record GetWorkflowDefinitionByIdQuery(Guid WorkflowDefinitionId) : IRequest<Result<WorkflowDefinitionDetailDto>>;

public sealed class GetWorkflowDefinitionByIdQueryValidator : AbstractValidator<GetWorkflowDefinitionByIdQuery>
{
    public GetWorkflowDefinitionByIdQueryValidator() => RuleFor(x => x.WorkflowDefinitionId).NotEmpty();
}

public sealed class GetWorkflowDefinitionByIdQueryHandler : IRequestHandler<GetWorkflowDefinitionByIdQuery, Result<WorkflowDefinitionDetailDto>>
{
    private readonly IWorkflowService _service;
    public GetWorkflowDefinitionByIdQueryHandler(IWorkflowService service) => _service = service;
    public Task<Result<WorkflowDefinitionDetailDto>> Handle(GetWorkflowDefinitionByIdQuery request, CancellationToken ct) =>
        _service.GetDefinitionByIdAsync(request.WorkflowDefinitionId, ct);
}

public sealed record GetWorkflowVersionByIdQuery(Guid WorkflowVersionId) : IRequest<Result<WorkflowVersionDetailDto>>;

public sealed class GetWorkflowVersionByIdQueryValidator : AbstractValidator<GetWorkflowVersionByIdQuery>
{
    public GetWorkflowVersionByIdQueryValidator() => RuleFor(x => x.WorkflowVersionId).NotEmpty();
}

public sealed class GetWorkflowVersionByIdQueryHandler : IRequestHandler<GetWorkflowVersionByIdQuery, Result<WorkflowVersionDetailDto>>
{
    private readonly IWorkflowService _service;
    public GetWorkflowVersionByIdQueryHandler(IWorkflowService service) => _service = service;
    public Task<Result<WorkflowVersionDetailDto>> Handle(GetWorkflowVersionByIdQuery request, CancellationToken ct) =>
        _service.GetVersionByIdAsync(request.WorkflowVersionId, ct);
}

public sealed record GetWorkflowInstanceByIdQuery(Guid WorkflowInstanceId) : IRequest<Result<WorkflowInstanceDetailDto>>;

public sealed class GetWorkflowInstanceByIdQueryValidator : AbstractValidator<GetWorkflowInstanceByIdQuery>
{
    public GetWorkflowInstanceByIdQueryValidator() => RuleFor(x => x.WorkflowInstanceId).NotEmpty();
}

public sealed class GetWorkflowInstanceByIdQueryHandler : IRequestHandler<GetWorkflowInstanceByIdQuery, Result<WorkflowInstanceDetailDto>>
{
    private readonly IWorkflowService _service;
    public GetWorkflowInstanceByIdQueryHandler(IWorkflowService service) => _service = service;
    public Task<Result<WorkflowInstanceDetailDto>> Handle(GetWorkflowInstanceByIdQuery request, CancellationToken ct) =>
        _service.GetInstanceByIdAsync(request.WorkflowInstanceId, ct);
}

public sealed record GetWorkflowApprovalQueueQuery(Guid? AssigneeUserId = null) : IRequest<Result<IReadOnlyList<WorkflowApprovalQueueItemDto>>>;

public sealed class GetWorkflowApprovalQueueQueryValidator : AbstractValidator<GetWorkflowApprovalQueueQuery>
{
    public GetWorkflowApprovalQueueQueryValidator() { }
}

public sealed class GetWorkflowApprovalQueueQueryHandler
    : IRequestHandler<GetWorkflowApprovalQueueQuery, Result<IReadOnlyList<WorkflowApprovalQueueItemDto>>>
{
    private readonly IWorkflowService _service;
    public GetWorkflowApprovalQueueQueryHandler(IWorkflowService service) => _service = service;
    public Task<Result<IReadOnlyList<WorkflowApprovalQueueItemDto>>> Handle(GetWorkflowApprovalQueueQuery request, CancellationToken ct) =>
        _service.GetApprovalQueueAsync(request.AssigneeUserId, ct);
}

public sealed record GetWorkflowDashboardQuery() : IRequest<Result<WorkflowDashboardDto>>;

public sealed class GetWorkflowDashboardQueryValidator : AbstractValidator<GetWorkflowDashboardQuery>
{
    public GetWorkflowDashboardQueryValidator() { }
}

public sealed class GetWorkflowDashboardQueryHandler : IRequestHandler<GetWorkflowDashboardQuery, Result<WorkflowDashboardDto>>
{
    private readonly IWorkflowService _service;
    public GetWorkflowDashboardQueryHandler(IWorkflowService service) => _service = service;
    public Task<Result<WorkflowDashboardDto>> Handle(GetWorkflowDashboardQuery request, CancellationToken ct) =>
        _service.GetDashboardAsync(ct);
}

