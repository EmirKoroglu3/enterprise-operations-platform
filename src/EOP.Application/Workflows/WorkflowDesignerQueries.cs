using EOP.Application.Workflows.Models;
using EOP.Domain.Workflows.Enums;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Workflows;

public sealed record GetWorkflowDesignerCanvasQuery(Guid WorkflowVersionId) : IRequest<Result<WorkflowDesignerCanvasDto>>;

public sealed class GetWorkflowDesignerCanvasQueryHandler : IRequestHandler<GetWorkflowDesignerCanvasQuery, Result<WorkflowDesignerCanvasDto>>
{
    private readonly IWorkflowDesignerService _service;
    public GetWorkflowDesignerCanvasQueryHandler(IWorkflowDesignerService service) => _service = service;
    public Task<Result<WorkflowDesignerCanvasDto>> Handle(GetWorkflowDesignerCanvasQuery request, CancellationToken ct) =>
        _service.GetCanvasAsync(request.WorkflowVersionId, ct);
}

public sealed record ValidateWorkflowDesignerCanvasQuery(Guid WorkflowVersionId) : IRequest<Result<WorkflowDesignerValidationResultDto>>;

public sealed class ValidateWorkflowDesignerCanvasQueryHandler : IRequestHandler<ValidateWorkflowDesignerCanvasQuery, Result<WorkflowDesignerValidationResultDto>>
{
    private readonly IWorkflowDesignerService _service;
    public ValidateWorkflowDesignerCanvasQueryHandler(IWorkflowDesignerService service) => _service = service;
    public Task<Result<WorkflowDesignerValidationResultDto>> Handle(ValidateWorkflowDesignerCanvasQuery request, CancellationToken ct) =>
        _service.ValidateCanvasAsync(request.WorkflowVersionId, ct);
}

public sealed record GetWorkflowDesignerSnapshotsQuery(Guid WorkflowVersionId) : IRequest<Result<IReadOnlyList<WorkflowDesignerSnapshotDto>>>;

public sealed class GetWorkflowDesignerSnapshotsQueryHandler : IRequestHandler<GetWorkflowDesignerSnapshotsQuery, Result<IReadOnlyList<WorkflowDesignerSnapshotDto>>>
{
    private readonly IWorkflowDesignerService _service;
    public GetWorkflowDesignerSnapshotsQueryHandler(IWorkflowDesignerService service) => _service = service;
    public Task<Result<IReadOnlyList<WorkflowDesignerSnapshotDto>>> Handle(GetWorkflowDesignerSnapshotsQuery request, CancellationToken ct) =>
        _service.GetSnapshotsAsync(request.WorkflowVersionId, ct);
}

public sealed record GetWorkflowDesignerSnapshotByIdQuery(Guid SnapshotId) : IRequest<Result<WorkflowDesignerSnapshotDetailDto>>;

public sealed class GetWorkflowDesignerSnapshotByIdQueryHandler : IRequestHandler<GetWorkflowDesignerSnapshotByIdQuery, Result<WorkflowDesignerSnapshotDetailDto>>
{
    private readonly IWorkflowDesignerService _service;
    public GetWorkflowDesignerSnapshotByIdQueryHandler(IWorkflowDesignerService service) => _service = service;
    public Task<Result<WorkflowDesignerSnapshotDetailDto>> Handle(GetWorkflowDesignerSnapshotByIdQuery request, CancellationToken ct) =>
        _service.GetSnapshotByIdAsync(request.SnapshotId, ct);
}

public sealed record CompareWorkflowVersionsQuery(Guid LeftVersionId, Guid RightVersionId) : IRequest<Result<WorkflowVersionDiffDto>>;

public sealed class CompareWorkflowVersionsQueryHandler : IRequestHandler<CompareWorkflowVersionsQuery, Result<WorkflowVersionDiffDto>>
{
    private readonly IWorkflowDesignerService _service;
    public CompareWorkflowVersionsQueryHandler(IWorkflowDesignerService service) => _service = service;
    public Task<Result<WorkflowVersionDiffDto>> Handle(CompareWorkflowVersionsQuery request, CancellationToken ct) =>
        _service.CompareVersionsAsync(request.LeftVersionId, request.RightVersionId, ct);
}

public sealed record GetWorkflowDesignerTemplatesQuery(WorkflowTemplateScope? Scope = null) : IRequest<Result<IReadOnlyList<WorkflowDesignerTemplateDto>>>;

public sealed class GetWorkflowDesignerTemplatesQueryHandler : IRequestHandler<GetWorkflowDesignerTemplatesQuery, Result<IReadOnlyList<WorkflowDesignerTemplateDto>>>
{
    private readonly IWorkflowDesignerService _service;
    public GetWorkflowDesignerTemplatesQueryHandler(IWorkflowDesignerService service) => _service = service;
    public Task<Result<IReadOnlyList<WorkflowDesignerTemplateDto>>> Handle(GetWorkflowDesignerTemplatesQuery request, CancellationToken ct) =>
        _service.GetDesignerTemplatesAsync(request.Scope, ct);
}

public sealed record GetWorkflowDesignerLibraryQuery() : IRequest<Result<IReadOnlyList<WorkflowDesignerLibraryItemDto>>>;

public sealed class GetWorkflowDesignerLibraryQueryHandler : IRequestHandler<GetWorkflowDesignerLibraryQuery, Result<IReadOnlyList<WorkflowDesignerLibraryItemDto>>>
{
    private readonly IWorkflowDesignerService _service;
    public GetWorkflowDesignerLibraryQueryHandler(IWorkflowDesignerService service) => _service = service;
    public Task<Result<IReadOnlyList<WorkflowDesignerLibraryItemDto>>> Handle(GetWorkflowDesignerLibraryQuery request, CancellationToken ct) =>
        _service.GetLibraryAsync(ct);
}

public sealed record GetWorkflowSimulationQuery(Guid SessionId) : IRequest<Result<WorkflowSimulationSessionDto>>;

public sealed class GetWorkflowSimulationQueryHandler : IRequestHandler<GetWorkflowSimulationQuery, Result<WorkflowSimulationSessionDto>>
{
    private readonly IWorkflowDesignerService _service;
    public GetWorkflowSimulationQueryHandler(IWorkflowDesignerService service) => _service = service;
    public Task<Result<WorkflowSimulationSessionDto>> Handle(GetWorkflowSimulationQuery request, CancellationToken ct) =>
        _service.GetSimulationAsync(request.SessionId, ct);
}

public sealed record ExportWorkflowDesignerTemplateQuery(Guid TemplateId) : IRequest<Result<ExportWorkflowDesignerTemplateDto>>;

public sealed class ExportWorkflowDesignerTemplateQueryHandler : IRequestHandler<ExportWorkflowDesignerTemplateQuery, Result<ExportWorkflowDesignerTemplateDto>>
{
    private readonly IWorkflowDesignerService _service;
    public ExportWorkflowDesignerTemplateQueryHandler(IWorkflowDesignerService service) => _service = service;
    public Task<Result<ExportWorkflowDesignerTemplateDto>> Handle(ExportWorkflowDesignerTemplateQuery request, CancellationToken ct) =>
        _service.ExportDesignerTemplateAsync(request.TemplateId, ct);
}
