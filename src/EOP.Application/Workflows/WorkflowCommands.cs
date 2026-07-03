using EOP.Application.Workflows.Models;
using EOP.Domain.Workflows.Enums;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Workflows;

// Definitions

public sealed record CreateWorkflowDefinitionCommand(CreateWorkflowDefinitionRequest Request) : IRequest<Result<Guid>>;

public sealed class CreateWorkflowDefinitionCommandValidator : AbstractValidator<CreateWorkflowDefinitionCommand>
{
    public CreateWorkflowDefinitionCommandValidator()
    {
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Request.Description).MaximumLength(2000).When(x => x.Request.Description is not null);
    }
}

public sealed class CreateWorkflowDefinitionCommandHandler : IRequestHandler<CreateWorkflowDefinitionCommand, Result<Guid>>
{
    private readonly IWorkflowService _service;
    public CreateWorkflowDefinitionCommandHandler(IWorkflowService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateWorkflowDefinitionCommand request, CancellationToken ct) =>
        _service.CreateDefinitionAsync(request.Request, ct);
}

public sealed record UpdateWorkflowDefinitionCommand(Guid WorkflowDefinitionId, UpdateWorkflowDefinitionRequest Request) : IRequest<Result>;

public sealed class UpdateWorkflowDefinitionCommandValidator : AbstractValidator<UpdateWorkflowDefinitionCommand>
{
    public UpdateWorkflowDefinitionCommandValidator()
    {
        RuleFor(x => x.WorkflowDefinitionId).NotEmpty();
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Request.Description).MaximumLength(2000).When(x => x.Request.Description is not null);
    }
}

public sealed class UpdateWorkflowDefinitionCommandHandler : IRequestHandler<UpdateWorkflowDefinitionCommand, Result>
{
    private readonly IWorkflowService _service;
    public UpdateWorkflowDefinitionCommandHandler(IWorkflowService service) => _service = service;
    public Task<Result> Handle(UpdateWorkflowDefinitionCommand request, CancellationToken ct) =>
        _service.UpdateDefinitionAsync(request.WorkflowDefinitionId, request.Request, ct);
}

public sealed record DeleteWorkflowDefinitionCommand(Guid WorkflowDefinitionId) : IRequest<Result>;

public sealed class DeleteWorkflowDefinitionCommandValidator : AbstractValidator<DeleteWorkflowDefinitionCommand>
{
    public DeleteWorkflowDefinitionCommandValidator() => RuleFor(x => x.WorkflowDefinitionId).NotEmpty();
}

public sealed class DeleteWorkflowDefinitionCommandHandler : IRequestHandler<DeleteWorkflowDefinitionCommand, Result>
{
    private readonly IWorkflowService _service;
    public DeleteWorkflowDefinitionCommandHandler(IWorkflowService service) => _service = service;
    public Task<Result> Handle(DeleteWorkflowDefinitionCommand request, CancellationToken ct) =>
        _service.DeleteDefinitionAsync(request.WorkflowDefinitionId, ct);
}

public sealed record ActivateWorkflowDefinitionCommand(Guid WorkflowDefinitionId) : IRequest<Result>;

public sealed class ActivateWorkflowDefinitionCommandValidator : AbstractValidator<ActivateWorkflowDefinitionCommand>
{
    public ActivateWorkflowDefinitionCommandValidator() => RuleFor(x => x.WorkflowDefinitionId).NotEmpty();
}

public sealed class ActivateWorkflowDefinitionCommandHandler : IRequestHandler<ActivateWorkflowDefinitionCommand, Result>
{
    private readonly IWorkflowService _service;
    public ActivateWorkflowDefinitionCommandHandler(IWorkflowService service) => _service = service;
    public Task<Result> Handle(ActivateWorkflowDefinitionCommand request, CancellationToken ct) =>
        _service.ActivateDefinitionAsync(request.WorkflowDefinitionId, ct);
}

public sealed record DeactivateWorkflowDefinitionCommand(Guid WorkflowDefinitionId) : IRequest<Result>;

public sealed class DeactivateWorkflowDefinitionCommandValidator : AbstractValidator<DeactivateWorkflowDefinitionCommand>
{
    public DeactivateWorkflowDefinitionCommandValidator() => RuleFor(x => x.WorkflowDefinitionId).NotEmpty();
}

public sealed class DeactivateWorkflowDefinitionCommandHandler : IRequestHandler<DeactivateWorkflowDefinitionCommand, Result>
{
    private readonly IWorkflowService _service;
    public DeactivateWorkflowDefinitionCommandHandler(IWorkflowService service) => _service = service;
    public Task<Result> Handle(DeactivateWorkflowDefinitionCommand request, CancellationToken ct) =>
        _service.DeactivateDefinitionAsync(request.WorkflowDefinitionId, ct);
}

// Versions

public sealed record CreateWorkflowDraftVersionCommand(Guid WorkflowDefinitionId, string? Changelog) : IRequest<Result<Guid>>;

public sealed class CreateWorkflowDraftVersionCommandValidator : AbstractValidator<CreateWorkflowDraftVersionCommand>
{
    public CreateWorkflowDraftVersionCommandValidator()
    {
        RuleFor(x => x.WorkflowDefinitionId).NotEmpty();
        RuleFor(x => x.Changelog).MaximumLength(2000).When(x => x.Changelog is not null);
    }
}

public sealed class CreateWorkflowDraftVersionCommandHandler : IRequestHandler<CreateWorkflowDraftVersionCommand, Result<Guid>>
{
    private readonly IWorkflowService _service;
    public CreateWorkflowDraftVersionCommandHandler(IWorkflowService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateWorkflowDraftVersionCommand request, CancellationToken ct) =>
        _service.CreateDraftVersionAsync(request.WorkflowDefinitionId, request.Changelog, ct);
}

public sealed record PublishWorkflowVersionCommand(Guid WorkflowDefinitionId, Guid WorkflowVersionId) : IRequest<Result>;

public sealed class PublishWorkflowVersionCommandValidator : AbstractValidator<PublishWorkflowVersionCommand>
{
    public PublishWorkflowVersionCommandValidator()
    {
        RuleFor(x => x.WorkflowDefinitionId).NotEmpty();
        RuleFor(x => x.WorkflowVersionId).NotEmpty();
    }
}

public sealed class PublishWorkflowVersionCommandHandler : IRequestHandler<PublishWorkflowVersionCommand, Result>
{
    private readonly IWorkflowService _service;
    public PublishWorkflowVersionCommandHandler(IWorkflowService service) => _service = service;
    public Task<Result> Handle(PublishWorkflowVersionCommand request, CancellationToken ct) =>
        _service.PublishVersionAsync(request.WorkflowDefinitionId, request.WorkflowVersionId, ct);
}

public sealed record UnpublishWorkflowDefinitionCommand(Guid WorkflowDefinitionId) : IRequest<Result>;

public sealed class UnpublishWorkflowDefinitionCommandValidator : AbstractValidator<UnpublishWorkflowDefinitionCommand>
{
    public UnpublishWorkflowDefinitionCommandValidator() => RuleFor(x => x.WorkflowDefinitionId).NotEmpty();
}

public sealed class UnpublishWorkflowDefinitionCommandHandler : IRequestHandler<UnpublishWorkflowDefinitionCommand, Result>
{
    private readonly IWorkflowService _service;
    public UnpublishWorkflowDefinitionCommandHandler(IWorkflowService service) => _service = service;
    public Task<Result> Handle(UnpublishWorkflowDefinitionCommand request, CancellationToken ct) =>
        _service.UnpublishDefinitionAsync(request.WorkflowDefinitionId, ct);
}

public sealed record ActivateWorkflowVersionCommand(Guid WorkflowVersionId) : IRequest<Result>;

public sealed class ActivateWorkflowVersionCommandValidator : AbstractValidator<ActivateWorkflowVersionCommand>
{
    public ActivateWorkflowVersionCommandValidator() => RuleFor(x => x.WorkflowVersionId).NotEmpty();
}

public sealed class ActivateWorkflowVersionCommandHandler : IRequestHandler<ActivateWorkflowVersionCommand, Result>
{
    private readonly IWorkflowService _service;
    public ActivateWorkflowVersionCommandHandler(IWorkflowService service) => _service = service;
    public Task<Result> Handle(ActivateWorkflowVersionCommand request, CancellationToken ct) =>
        _service.ActivateVersionAsync(request.WorkflowVersionId, ct);
}

public sealed record DeactivateWorkflowVersionCommand(Guid WorkflowVersionId) : IRequest<Result>;

public sealed class DeactivateWorkflowVersionCommandValidator : AbstractValidator<DeactivateWorkflowVersionCommand>
{
    public DeactivateWorkflowVersionCommandValidator() => RuleFor(x => x.WorkflowVersionId).NotEmpty();
}

public sealed class DeactivateWorkflowVersionCommandHandler : IRequestHandler<DeactivateWorkflowVersionCommand, Result>
{
    private readonly IWorkflowService _service;
    public DeactivateWorkflowVersionCommandHandler(IWorkflowService service) => _service = service;
    public Task<Result> Handle(DeactivateWorkflowVersionCommand request, CancellationToken ct) =>
        _service.DeactivateVersionAsync(request.WorkflowVersionId, ct);
}

// Graph editing

public sealed record AddWorkflowNodeCommand(Guid WorkflowVersionId, AddWorkflowNodeRequest Request) : IRequest<Result<Guid>>;

public sealed class AddWorkflowNodeCommandValidator : AbstractValidator<AddWorkflowNodeCommand>
{
    public AddWorkflowNodeCommandValidator()
    {
        RuleFor(x => x.WorkflowVersionId).NotEmpty();
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.ConfigJson).MaximumLength(20000).When(x => x.Request.ConfigJson is not null);
        RuleFor(x => x.Request.PositionX).GreaterThanOrEqualTo(-100000).When(x => x.Request.PositionX.HasValue);
        RuleFor(x => x.Request.PositionY).GreaterThanOrEqualTo(-100000).When(x => x.Request.PositionY.HasValue);
    }
}

public sealed class AddWorkflowNodeCommandHandler : IRequestHandler<AddWorkflowNodeCommand, Result<Guid>>
{
    private readonly IWorkflowService _service;
    public AddWorkflowNodeCommandHandler(IWorkflowService service) => _service = service;
    public Task<Result<Guid>> Handle(AddWorkflowNodeCommand request, CancellationToken ct) =>
        _service.AddNodeAsync(request.WorkflowVersionId, request.Request, ct);
}

public sealed record RemoveWorkflowNodeCommand(Guid WorkflowVersionId, Guid NodeId) : IRequest<Result>;

public sealed class RemoveWorkflowNodeCommandValidator : AbstractValidator<RemoveWorkflowNodeCommand>
{
    public RemoveWorkflowNodeCommandValidator()
    {
        RuleFor(x => x.WorkflowVersionId).NotEmpty();
        RuleFor(x => x.NodeId).NotEmpty();
    }
}

public sealed class RemoveWorkflowNodeCommandHandler : IRequestHandler<RemoveWorkflowNodeCommand, Result>
{
    private readonly IWorkflowService _service;
    public RemoveWorkflowNodeCommandHandler(IWorkflowService service) => _service = service;
    public Task<Result> Handle(RemoveWorkflowNodeCommand request, CancellationToken ct) =>
        _service.RemoveNodeAsync(request.WorkflowVersionId, request.NodeId, ct);
}

public sealed record AddWorkflowEdgeCommand(Guid WorkflowVersionId, AddWorkflowEdgeRequest Request) : IRequest<Result<Guid>>;

public sealed class AddWorkflowEdgeCommandValidator : AbstractValidator<AddWorkflowEdgeCommand>
{
    public AddWorkflowEdgeCommandValidator()
    {
        RuleFor(x => x.WorkflowVersionId).NotEmpty();
        RuleFor(x => x.Request.FromNodeId).NotEmpty();
        RuleFor(x => x.Request.ToNodeId).NotEmpty();
        RuleFor(x => x.Request.ToNodeId).NotEqual(x => x.Request.FromNodeId).WithMessage("Edge cannot point to itself.");
        RuleFor(x => x.Request.ConditionExpression).MaximumLength(2000).When(x => x.Request.ConditionExpression is not null);
    }
}

public sealed class AddWorkflowEdgeCommandHandler : IRequestHandler<AddWorkflowEdgeCommand, Result<Guid>>
{
    private readonly IWorkflowService _service;
    public AddWorkflowEdgeCommandHandler(IWorkflowService service) => _service = service;
    public Task<Result<Guid>> Handle(AddWorkflowEdgeCommand request, CancellationToken ct) =>
        _service.AddEdgeAsync(request.WorkflowVersionId, request.Request, ct);
}

public sealed record RemoveWorkflowEdgeCommand(Guid WorkflowVersionId, Guid EdgeId) : IRequest<Result>;

public sealed class RemoveWorkflowEdgeCommandValidator : AbstractValidator<RemoveWorkflowEdgeCommand>
{
    public RemoveWorkflowEdgeCommandValidator()
    {
        RuleFor(x => x.WorkflowVersionId).NotEmpty();
        RuleFor(x => x.EdgeId).NotEmpty();
    }
}

public sealed class RemoveWorkflowEdgeCommandHandler : IRequestHandler<RemoveWorkflowEdgeCommand, Result>
{
    private readonly IWorkflowService _service;
    public RemoveWorkflowEdgeCommandHandler(IWorkflowService service) => _service = service;
    public Task<Result> Handle(RemoveWorkflowEdgeCommand request, CancellationToken ct) =>
        _service.RemoveEdgeAsync(request.WorkflowVersionId, request.EdgeId, ct);
}

// Instances

public sealed record StartWorkflowInstanceCommand(StartWorkflowInstanceRequest Request) : IRequest<Result<Guid>>;

public sealed class StartWorkflowInstanceCommandValidator : AbstractValidator<StartWorkflowInstanceCommand>
{
    public StartWorkflowInstanceCommandValidator()
    {
        RuleFor(x => x.Request.WorkflowDefinitionId).NotEmpty();
        RuleFor(x => x.Request.WorkflowVersionId).NotEmpty().When(x => x.Request.WorkflowVersionId.HasValue);
        RuleFor(x => x.Request.PrimaryLink.ObjectType).NotEmpty().MaximumLength(64);
        RuleFor(x => x.Request.PrimaryLink.ObjectId).NotEmpty();
        RuleFor(x => x.Request.PrimaryLink.ExternalReference).MaximumLength(256).When(x => x.Request.PrimaryLink.ExternalReference is not null);
        RuleForEach(x => x.Request.AdditionalLinks).ChildRules(l =>
        {
            l.RuleFor(y => y.ObjectType).NotEmpty().MaximumLength(64);
            l.RuleFor(y => y.ObjectId).NotEmpty();
            l.RuleFor(y => y.ExternalReference).MaximumLength(256).When(y => y.ExternalReference is not null);
        }).When(x => x.Request.AdditionalLinks is not null);
        RuleFor(x => x.Request.VariablesJson).MaximumLength(50000).When(x => x.Request.VariablesJson is not null);
    }
}

public sealed class StartWorkflowInstanceCommandHandler : IRequestHandler<StartWorkflowInstanceCommand, Result<Guid>>
{
    private readonly IWorkflowService _service;
    public StartWorkflowInstanceCommandHandler(IWorkflowService service) => _service = service;
    public Task<Result<Guid>> Handle(StartWorkflowInstanceCommand request, CancellationToken ct) =>
        _service.StartInstanceAsync(request.Request, ct);
}

public sealed record PauseWorkflowInstanceCommand(Guid WorkflowInstanceId) : IRequest<Result>;

public sealed class PauseWorkflowInstanceCommandValidator : AbstractValidator<PauseWorkflowInstanceCommand>
{
    public PauseWorkflowInstanceCommandValidator() => RuleFor(x => x.WorkflowInstanceId).NotEmpty();
}

public sealed class PauseWorkflowInstanceCommandHandler : IRequestHandler<PauseWorkflowInstanceCommand, Result>
{
    private readonly IWorkflowService _service;
    public PauseWorkflowInstanceCommandHandler(IWorkflowService service) => _service = service;
    public Task<Result> Handle(PauseWorkflowInstanceCommand request, CancellationToken ct) =>
        _service.PauseInstanceAsync(request.WorkflowInstanceId, ct);
}

public sealed record ResumeWorkflowInstanceCommand(Guid WorkflowInstanceId) : IRequest<Result>;

public sealed class ResumeWorkflowInstanceCommandValidator : AbstractValidator<ResumeWorkflowInstanceCommand>
{
    public ResumeWorkflowInstanceCommandValidator() => RuleFor(x => x.WorkflowInstanceId).NotEmpty();
}

public sealed class ResumeWorkflowInstanceCommandHandler : IRequestHandler<ResumeWorkflowInstanceCommand, Result>
{
    private readonly IWorkflowService _service;
    public ResumeWorkflowInstanceCommandHandler(IWorkflowService service) => _service = service;
    public Task<Result> Handle(ResumeWorkflowInstanceCommand request, CancellationToken ct) =>
        _service.ResumeInstanceAsync(request.WorkflowInstanceId, ct);
}

public sealed record CancelWorkflowInstanceCommand(Guid WorkflowInstanceId, string Reason) : IRequest<Result>;

public sealed class CancelWorkflowInstanceCommandValidator : AbstractValidator<CancelWorkflowInstanceCommand>
{
    public CancelWorkflowInstanceCommandValidator()
    {
        RuleFor(x => x.WorkflowInstanceId).NotEmpty();
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(1000);
    }
}

public sealed class CancelWorkflowInstanceCommandHandler : IRequestHandler<CancelWorkflowInstanceCommand, Result>
{
    private readonly IWorkflowService _service;
    public CancelWorkflowInstanceCommandHandler(IWorkflowService service) => _service = service;
    public Task<Result> Handle(CancelWorkflowInstanceCommand request, CancellationToken ct) =>
        _service.CancelInstanceAsync(request.WorkflowInstanceId, request.Reason, ct);
}

public sealed record CompleteWorkflowInstanceCommand(Guid WorkflowInstanceId) : IRequest<Result>;

public sealed class CompleteWorkflowInstanceCommandValidator : AbstractValidator<CompleteWorkflowInstanceCommand>
{
    public CompleteWorkflowInstanceCommandValidator() => RuleFor(x => x.WorkflowInstanceId).NotEmpty();
}

public sealed class CompleteWorkflowInstanceCommandHandler : IRequestHandler<CompleteWorkflowInstanceCommand, Result>
{
    private readonly IWorkflowService _service;
    public CompleteWorkflowInstanceCommandHandler(IWorkflowService service) => _service = service;
    public Task<Result> Handle(CompleteWorkflowInstanceCommand request, CancellationToken ct) =>
        _service.CompleteInstanceAsync(request.WorkflowInstanceId, ct);
}

// Approvals

public sealed record ApproveWorkflowApprovalCommand(Guid WorkflowInstanceId, Guid ApprovalRequestId, ApproveWorkflowRequest Request) : IRequest<Result>;

public sealed class ApproveWorkflowApprovalCommandValidator : AbstractValidator<ApproveWorkflowApprovalCommand>
{
    public ApproveWorkflowApprovalCommandValidator()
    {
        RuleFor(x => x.WorkflowInstanceId).NotEmpty();
        RuleFor(x => x.ApprovalRequestId).NotEmpty();
        RuleFor(x => x.Request.ApproverUserId).NotEmpty();
        RuleFor(x => x.Request.Note).MaximumLength(2000).When(x => x.Request.Note is not null);
    }
}

public sealed class ApproveWorkflowApprovalCommandHandler : IRequestHandler<ApproveWorkflowApprovalCommand, Result>
{
    private readonly IWorkflowService _service;
    public ApproveWorkflowApprovalCommandHandler(IWorkflowService service) => _service = service;
    public Task<Result> Handle(ApproveWorkflowApprovalCommand request, CancellationToken ct) =>
        _service.ApproveAsync(request.WorkflowInstanceId, request.ApprovalRequestId, request.Request, ct);
}

public sealed record RejectWorkflowApprovalCommand(Guid WorkflowInstanceId, Guid ApprovalRequestId, RejectWorkflowRequest Request) : IRequest<Result>;

public sealed class RejectWorkflowApprovalCommandValidator : AbstractValidator<RejectWorkflowApprovalCommand>
{
    public RejectWorkflowApprovalCommandValidator()
    {
        RuleFor(x => x.WorkflowInstanceId).NotEmpty();
        RuleFor(x => x.ApprovalRequestId).NotEmpty();
        RuleFor(x => x.Request.ApproverUserId).NotEmpty();
        RuleFor(x => x.Request.Reason).NotEmpty().MaximumLength(2000);
    }
}

public sealed class RejectWorkflowApprovalCommandHandler : IRequestHandler<RejectWorkflowApprovalCommand, Result>
{
    private readonly IWorkflowService _service;
    public RejectWorkflowApprovalCommandHandler(IWorkflowService service) => _service = service;
    public Task<Result> Handle(RejectWorkflowApprovalCommand request, CancellationToken ct) =>
        _service.RejectAsync(request.WorkflowInstanceId, request.ApprovalRequestId, request.Request, ct);
}

// Conditions

public sealed record EvaluateWorkflowConditionCommand(WorkflowConditionEvaluationRequest Request) : IRequest<Result<WorkflowConditionEvaluationResultDto>>;

public sealed class EvaluateWorkflowConditionCommandValidator : AbstractValidator<EvaluateWorkflowConditionCommand>
{
    public EvaluateWorkflowConditionCommandValidator()
    {
        RuleFor(x => x.Request.Expression).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.Request.VariablesJson).MaximumLength(50000).When(x => x.Request.VariablesJson is not null);
        RuleFor(x => x.Request.ContextObject!.ObjectType).NotEmpty().MaximumLength(64).When(x => x.Request.ContextObject is not null);
        RuleFor(x => x.Request.ContextObject!.ObjectId).NotEmpty().When(x => x.Request.ContextObject is not null);
        RuleFor(x => x.Request.ContextObject!.ExternalReference).MaximumLength(256).When(x => x.Request.ContextObject?.ExternalReference is not null);
    }
}

public sealed class EvaluateWorkflowConditionCommandHandler : IRequestHandler<EvaluateWorkflowConditionCommand, Result<WorkflowConditionEvaluationResultDto>>
{
    private readonly IWorkflowService _service;
    public EvaluateWorkflowConditionCommandHandler(IWorkflowService service) => _service = service;
    public Task<Result<WorkflowConditionEvaluationResultDto>> Handle(EvaluateWorkflowConditionCommand request, CancellationToken ct) =>
        _service.EvaluateConditionAsync(request.Request, ct);
}

