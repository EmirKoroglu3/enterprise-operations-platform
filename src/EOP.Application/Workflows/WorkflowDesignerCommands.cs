using EOP.Application.Workflows.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Workflows;

public sealed record SaveWorkflowDesignerCanvasCommand(Guid WorkflowVersionId, SaveWorkflowDesignerCanvasRequest Request) : IRequest<Result<WorkflowDesignerCanvasDto>>;

public sealed class SaveWorkflowDesignerCanvasCommandValidator : AbstractValidator<SaveWorkflowDesignerCanvasCommand>
{
    public SaveWorkflowDesignerCanvasCommandValidator() =>
        RuleFor(x => x.WorkflowVersionId).NotEmpty();
}

public sealed class SaveWorkflowDesignerCanvasCommandHandler : IRequestHandler<SaveWorkflowDesignerCanvasCommand, Result<WorkflowDesignerCanvasDto>>
{
    private readonly IWorkflowDesignerService _service;
    public SaveWorkflowDesignerCanvasCommandHandler(IWorkflowDesignerService service) => _service = service;
    public Task<Result<WorkflowDesignerCanvasDto>> Handle(SaveWorkflowDesignerCanvasCommand request, CancellationToken ct) =>
        _service.SaveCanvasAsync(request.WorkflowVersionId, request.Request, ct);
}

public sealed record ArchiveWorkflowVersionCommand(Guid WorkflowVersionId) : IRequest<Result>;

public sealed class ArchiveWorkflowVersionCommandHandler : IRequestHandler<ArchiveWorkflowVersionCommand, Result>
{
    private readonly IWorkflowDesignerService _service;
    public ArchiveWorkflowVersionCommandHandler(IWorkflowDesignerService service) => _service = service;
    public Task<Result> Handle(ArchiveWorkflowVersionCommand request, CancellationToken ct) =>
        _service.ArchiveVersionAsync(request.WorkflowVersionId, ct);
}

public sealed record RollbackWorkflowVersionCommand(Guid WorkflowDefinitionId, RollbackWorkflowVersionRequest Request) : IRequest<Result<Guid>>;

public sealed class RollbackWorkflowVersionCommandHandler : IRequestHandler<RollbackWorkflowVersionCommand, Result<Guid>>
{
    private readonly IWorkflowDesignerService _service;
    public RollbackWorkflowVersionCommandHandler(IWorkflowDesignerService service) => _service = service;
    public Task<Result<Guid>> Handle(RollbackWorkflowVersionCommand request, CancellationToken ct) =>
        _service.RollbackVersionAsync(request.WorkflowDefinitionId, request.Request, ct);
}

public sealed record CreateWorkflowDesignerTemplateCommand(CreateWorkflowDesignerTemplateRequest Request) : IRequest<Result<Guid>>;

public sealed class CreateWorkflowDesignerTemplateCommandValidator : AbstractValidator<CreateWorkflowDesignerTemplateCommand>
{
    public CreateWorkflowDesignerTemplateCommandValidator() =>
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
}

public sealed class CreateWorkflowDesignerTemplateCommandHandler : IRequestHandler<CreateWorkflowDesignerTemplateCommand, Result<Guid>>
{
    private readonly IWorkflowDesignerService _service;
    public CreateWorkflowDesignerTemplateCommandHandler(IWorkflowDesignerService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateWorkflowDesignerTemplateCommand request, CancellationToken ct) =>
        _service.CreateDesignerTemplateAsync(request.Request, ct);
}

public sealed record CloneWorkflowDesignerTemplateCommand(Guid TemplateId, CloneWorkflowDesignerTemplateRequest Request) : IRequest<Result<Guid>>;

public sealed class CloneWorkflowDesignerTemplateCommandHandler : IRequestHandler<CloneWorkflowDesignerTemplateCommand, Result<Guid>>
{
    private readonly IWorkflowDesignerService _service;
    public CloneWorkflowDesignerTemplateCommandHandler(IWorkflowDesignerService service) => _service = service;
    public Task<Result<Guid>> Handle(CloneWorkflowDesignerTemplateCommand request, CancellationToken ct) =>
        _service.CloneDesignerTemplateAsync(request.TemplateId, request.Request, ct);
}

public sealed record ImportWorkflowDesignerTemplateCommand(ImportWorkflowDesignerTemplateRequest Request) : IRequest<Result<Guid>>;

public sealed class ImportWorkflowDesignerTemplateCommandValidator : AbstractValidator<ImportWorkflowDesignerTemplateCommand>
{
    public ImportWorkflowDesignerTemplateCommandValidator()
    {
        RuleFor(x => x.Request.Name).NotEmpty();
        RuleFor(x => x.Request.GraphJson).NotEmpty();
    }
}

public sealed class ImportWorkflowDesignerTemplateCommandHandler : IRequestHandler<ImportWorkflowDesignerTemplateCommand, Result<Guid>>
{
    private readonly IWorkflowDesignerService _service;
    public ImportWorkflowDesignerTemplateCommandHandler(IWorkflowDesignerService service) => _service = service;
    public Task<Result<Guid>> Handle(ImportWorkflowDesignerTemplateCommand request, CancellationToken ct) =>
        _service.ImportDesignerTemplateAsync(request.Request, ct);
}

public sealed record StartWorkflowSimulationCommand(StartWorkflowSimulationRequest Request) : IRequest<Result<WorkflowSimulationSessionDto>>;

public sealed class StartWorkflowSimulationCommandHandler : IRequestHandler<StartWorkflowSimulationCommand, Result<WorkflowSimulationSessionDto>>
{
    private readonly IWorkflowDesignerService _service;
    public StartWorkflowSimulationCommandHandler(IWorkflowDesignerService service) => _service = service;
    public Task<Result<WorkflowSimulationSessionDto>> Handle(StartWorkflowSimulationCommand request, CancellationToken ct) =>
        _service.StartSimulationAsync(request.Request, ct);
}

public sealed record AdvanceWorkflowSimulationCommand(Guid SessionId) : IRequest<Result<WorkflowSimulationSessionDto>>;

public sealed class AdvanceWorkflowSimulationCommandHandler : IRequestHandler<AdvanceWorkflowSimulationCommand, Result<WorkflowSimulationSessionDto>>
{
    private readonly IWorkflowDesignerService _service;
    public AdvanceWorkflowSimulationCommandHandler(IWorkflowDesignerService service) => _service = service;
    public Task<Result<WorkflowSimulationSessionDto>> Handle(AdvanceWorkflowSimulationCommand request, CancellationToken ct) =>
        _service.AdvanceSimulationAsync(request.SessionId, ct);
}

public sealed record CancelWorkflowSimulationCommand(Guid SessionId) : IRequest<Result>;

public sealed class CancelWorkflowSimulationCommandHandler : IRequestHandler<CancelWorkflowSimulationCommand, Result>
{
    private readonly IWorkflowDesignerService _service;
    public CancelWorkflowSimulationCommandHandler(IWorkflowDesignerService service) => _service = service;
    public Task<Result> Handle(CancelWorkflowSimulationCommand request, CancellationToken ct) =>
        _service.CancelSimulationAsync(request.SessionId, ct);
}
