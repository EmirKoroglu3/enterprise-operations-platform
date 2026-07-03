using EOP.Application.Tasks.Models;
using EOP.Domain.Tasks.Enums;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Tasks;

public sealed record CreateTaskCommand(CreateTaskRequest Request) : IRequest<Result<Guid>>;

public sealed class CreateTaskCommandValidator : AbstractValidator<CreateTaskCommand>
{
    public CreateTaskCommandValidator()
    {
        RuleFor(x => x.Request.Title).NotEmpty().MaximumLength(500);
    }
}

public sealed class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, Result<Guid>>
{
    private readonly ITaskService _service;
    public CreateTaskCommandHandler(ITaskService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateTaskCommand request, CancellationToken ct) => _service.CreateAsync(request.Request, ct);
}

public sealed record UpdateTaskCommand(Guid TaskId, UpdateTaskRequest Request) : IRequest<Result>;

public sealed class UpdateTaskCommandValidator : AbstractValidator<UpdateTaskCommand>
{
    public UpdateTaskCommandValidator()
    {
        RuleFor(x => x.TaskId).NotEmpty();
        RuleFor(x => x.Request.Title).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Request.Description).MaximumLength(8000).When(x => x.Request.Description is not null);
        RuleFor(x => x.Request.ProgressPercent).InclusiveBetween(0, 100);
    }
}

public sealed class UpdateTaskCommandHandler : IRequestHandler<UpdateTaskCommand, Result>
{
    private readonly ITaskService _service;
    public UpdateTaskCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(UpdateTaskCommand request, CancellationToken ct) => _service.UpdateAsync(request.TaskId, request.Request, ct);
}

public sealed record DeleteTaskCommand(Guid TaskId) : IRequest<Result>;

public sealed class DeleteTaskCommandValidator : AbstractValidator<DeleteTaskCommand>
{
    public DeleteTaskCommandValidator() => RuleFor(x => x.TaskId).NotEmpty();
}

public sealed class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand, Result>
{
    private readonly ITaskService _service;
    public DeleteTaskCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(DeleteTaskCommand request, CancellationToken ct) => _service.DeleteAsync(request.TaskId, ct);
}

public sealed record ConvertPendingActionItemCommand(Guid PendingActionItemId) : IRequest<Result<Guid>>;

public sealed class ConvertPendingActionItemCommandValidator : AbstractValidator<ConvertPendingActionItemCommand>
{
    public ConvertPendingActionItemCommandValidator() => RuleFor(x => x.PendingActionItemId).NotEmpty();
}

public sealed class ConvertPendingActionItemCommandHandler : IRequestHandler<ConvertPendingActionItemCommand, Result<Guid>>
{
    private readonly ITaskService _service;
    public ConvertPendingActionItemCommandHandler(ITaskService service) => _service = service;
    public Task<Result<Guid>> Handle(ConvertPendingActionItemCommand request, CancellationToken ct) =>
        _service.ConvertPendingActionItemAsync(request.PendingActionItemId, ct);
}

public sealed record CreateTaskFromTemplateCommand(Guid TemplateId, CreateTaskFromTemplateRequest Request) : IRequest<Result<Guid>>;

public sealed class CreateTaskFromTemplateCommandValidator : AbstractValidator<CreateTaskFromTemplateCommand>
{
    public CreateTaskFromTemplateCommandValidator()
    {
        RuleFor(x => x.TemplateId).NotEmpty();
        RuleFor(x => x.Request.TitleOverride).MaximumLength(500).When(x => x.Request.TitleOverride is not null);
    }
}

public sealed class CreateTaskFromTemplateCommandHandler : IRequestHandler<CreateTaskFromTemplateCommand, Result<Guid>>
{
    private readonly ITaskService _service;
    public CreateTaskFromTemplateCommandHandler(ITaskService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateTaskFromTemplateCommand request, CancellationToken ct) =>
        _service.CreateFromTemplateAsync(request.TemplateId, request.Request, ct);
}

public sealed record SetTaskStatusCommand(Guid TaskId, WorkTaskStatus Status) : IRequest<Result>;

public sealed class SetTaskStatusCommandValidator : AbstractValidator<SetTaskStatusCommand>
{
    public SetTaskStatusCommandValidator() => RuleFor(x => x.TaskId).NotEmpty();
}

public sealed class SetTaskStatusCommandHandler : IRequestHandler<SetTaskStatusCommand, Result>
{
    private readonly ITaskService _service;
    public SetTaskStatusCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(SetTaskStatusCommand request, CancellationToken ct) =>
        _service.SetStatusAsync(request.TaskId, request.Status, ct);
}

public sealed record CancelTaskCommand(Guid TaskId, string Reason) : IRequest<Result>;

public sealed class CancelTaskCommandValidator : AbstractValidator<CancelTaskCommand>
{
    public CancelTaskCommandValidator()
    {
        RuleFor(x => x.TaskId).NotEmpty();
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(1000);
    }
}

public sealed class CancelTaskCommandHandler : IRequestHandler<CancelTaskCommand, Result>
{
    private readonly ITaskService _service;
    public CancelTaskCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(CancelTaskCommand request, CancellationToken ct) =>
        _service.CancelAsync(request.TaskId, request.Reason, ct);
}

public sealed record AssignTaskUserCommand(Guid TaskId, AssignTaskUserRequest Request) : IRequest<Result>;

public sealed class AssignTaskUserCommandValidator : AbstractValidator<AssignTaskUserCommand>
{
    public AssignTaskUserCommandValidator()
    {
        RuleFor(x => x.TaskId).NotEmpty();
        RuleFor(x => x.Request.UserId).NotEmpty();
    }
}

public sealed class AssignTaskUserCommandHandler : IRequestHandler<AssignTaskUserCommand, Result>
{
    private readonly ITaskService _service;
    public AssignTaskUserCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(AssignTaskUserCommand request, CancellationToken ct) =>
        _service.AssignUserAsync(request.TaskId, request.Request, ct);
}

public sealed record UnassignTaskUserCommand(Guid TaskId, Guid UserId, WorkTaskAssigneeRole Role) : IRequest<Result>;

public sealed class UnassignTaskUserCommandValidator : AbstractValidator<UnassignTaskUserCommand>
{
    public UnassignTaskUserCommandValidator()
    {
        RuleFor(x => x.TaskId).NotEmpty();
        RuleFor(x => x.UserId).NotEmpty();
    }
}

public sealed class UnassignTaskUserCommandHandler : IRequestHandler<UnassignTaskUserCommand, Result>
{
    private readonly ITaskService _service;
    public UnassignTaskUserCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(UnassignTaskUserCommand request, CancellationToken ct) =>
        _service.UnassignUserAsync(request.TaskId, request.UserId, request.Role, ct);
}

public sealed record SetTaskResponsibleCommand(Guid TaskId, SetTaskResponsibleRequest Request) : IRequest<Result>;

public sealed class SetTaskResponsibleCommandValidator : AbstractValidator<SetTaskResponsibleCommand>
{
    public SetTaskResponsibleCommandValidator() => RuleFor(x => x.TaskId).NotEmpty();
}

public sealed class SetTaskResponsibleCommandHandler : IRequestHandler<SetTaskResponsibleCommand, Result>
{
    private readonly ITaskService _service;
    public SetTaskResponsibleCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(SetTaskResponsibleCommand request, CancellationToken ct) =>
        _service.SetResponsibleAsync(request.TaskId, request.Request, ct);
}

public sealed record SyncTaskTagsCommand(Guid TaskId, SyncTaskTagsRequest Request) : IRequest<Result>;

public sealed class SyncTaskTagsCommandValidator : AbstractValidator<SyncTaskTagsCommand>
{
    public SyncTaskTagsCommandValidator()
    {
        RuleFor(x => x.TaskId).NotEmpty();
        RuleFor(x => x.Request.TagIds).NotNull();
    }
}

public sealed class SyncTaskTagsCommandHandler : IRequestHandler<SyncTaskTagsCommand, Result>
{
    private readonly ITaskService _service;
    public SyncTaskTagsCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(SyncTaskTagsCommand request, CancellationToken ct) =>
        _service.SyncTagsAsync(request.TaskId, request.Request, ct);
}

public sealed record AddTaskChecklistItemCommand(Guid TaskId, AddTaskChecklistItemRequest Request) : IRequest<Result<Guid>>;

public sealed class AddTaskChecklistItemCommandValidator : AbstractValidator<AddTaskChecklistItemCommand>
{
    public AddTaskChecklistItemCommandValidator()
    {
        RuleFor(x => x.TaskId).NotEmpty();
        RuleFor(x => x.Request.Title).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Request.OrderIndex).GreaterThanOrEqualTo(0);
    }
}

public sealed class AddTaskChecklistItemCommandHandler : IRequestHandler<AddTaskChecklistItemCommand, Result<Guid>>
{
    private readonly ITaskService _service;
    public AddTaskChecklistItemCommandHandler(ITaskService service) => _service = service;
    public Task<Result<Guid>> Handle(AddTaskChecklistItemCommand request, CancellationToken ct) =>
        _service.AddChecklistItemAsync(request.TaskId, request.Request, ct);
}

public sealed record UpdateTaskChecklistItemCommand(Guid TaskId, Guid ChecklistItemId, UpdateTaskChecklistItemRequest Request) : IRequest<Result>;

public sealed class UpdateTaskChecklistItemCommandValidator : AbstractValidator<UpdateTaskChecklistItemCommand>
{
    public UpdateTaskChecklistItemCommandValidator()
    {
        RuleFor(x => x.TaskId).NotEmpty();
        RuleFor(x => x.ChecklistItemId).NotEmpty();
        RuleFor(x => x.Request.Title).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Request.OrderIndex).GreaterThanOrEqualTo(0);
    }
}

public sealed class UpdateTaskChecklistItemCommandHandler : IRequestHandler<UpdateTaskChecklistItemCommand, Result>
{
    private readonly ITaskService _service;
    public UpdateTaskChecklistItemCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(UpdateTaskChecklistItemCommand request, CancellationToken ct) =>
        _service.UpdateChecklistItemAsync(request.TaskId, request.ChecklistItemId, request.Request, ct);
}

public sealed record ToggleTaskChecklistItemCommand(Guid TaskId, Guid ChecklistItemId, bool IsCompleted) : IRequest<Result>;

public sealed class ToggleTaskChecklistItemCommandValidator : AbstractValidator<ToggleTaskChecklistItemCommand>
{
    public ToggleTaskChecklistItemCommandValidator()
    {
        RuleFor(x => x.TaskId).NotEmpty();
        RuleFor(x => x.ChecklistItemId).NotEmpty();
    }
}

public sealed class ToggleTaskChecklistItemCommandHandler : IRequestHandler<ToggleTaskChecklistItemCommand, Result>
{
    private readonly ITaskService _service;
    public ToggleTaskChecklistItemCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(ToggleTaskChecklistItemCommand request, CancellationToken ct) =>
        _service.ToggleChecklistItemAsync(request.TaskId, request.ChecklistItemId, request.IsCompleted, ct);
}

public sealed record RemoveTaskChecklistItemCommand(Guid TaskId, Guid ChecklistItemId) : IRequest<Result>;

public sealed class RemoveTaskChecklistItemCommandValidator : AbstractValidator<RemoveTaskChecklistItemCommand>
{
    public RemoveTaskChecklistItemCommandValidator()
    {
        RuleFor(x => x.TaskId).NotEmpty();
        RuleFor(x => x.ChecklistItemId).NotEmpty();
    }
}

public sealed class RemoveTaskChecklistItemCommandHandler : IRequestHandler<RemoveTaskChecklistItemCommand, Result>
{
    private readonly ITaskService _service;
    public RemoveTaskChecklistItemCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(RemoveTaskChecklistItemCommand request, CancellationToken ct) =>
        _service.RemoveChecklistItemAsync(request.TaskId, request.ChecklistItemId, ct);
}

public sealed record AddTaskDependencyCommand(Guid TaskId, AddTaskDependencyRequest Request) : IRequest<Result>;

public sealed class AddTaskDependencyCommandValidator : AbstractValidator<AddTaskDependencyCommand>
{
    public AddTaskDependencyCommandValidator()
    {
        RuleFor(x => x.TaskId).NotEmpty();
        RuleFor(x => x.Request.RelatedTaskId).NotEmpty();
        RuleFor(x => x.Request.RelatedTaskId).NotEqual(x => x.TaskId).WithMessage("Task cannot depend on itself.");
    }
}

public sealed class AddTaskDependencyCommandHandler : IRequestHandler<AddTaskDependencyCommand, Result>
{
    private readonly ITaskService _service;
    public AddTaskDependencyCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(AddTaskDependencyCommand request, CancellationToken ct) =>
        _service.AddDependencyAsync(request.TaskId, request.Request, ct);
}

public sealed record RemoveTaskDependencyCommand(Guid TaskId, Guid DependencyId) : IRequest<Result>;

public sealed class RemoveTaskDependencyCommandValidator : AbstractValidator<RemoveTaskDependencyCommand>
{
    public RemoveTaskDependencyCommandValidator()
    {
        RuleFor(x => x.TaskId).NotEmpty();
        RuleFor(x => x.DependencyId).NotEmpty();
    }
}

public sealed class RemoveTaskDependencyCommandHandler : IRequestHandler<RemoveTaskDependencyCommand, Result>
{
    private readonly ITaskService _service;
    public RemoveTaskDependencyCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(RemoveTaskDependencyCommand request, CancellationToken ct) =>
        _service.RemoveDependencyAsync(request.TaskId, request.DependencyId, ct);
}

public sealed record AddTaskCommentCommand(Guid TaskId, AddTaskCommentRequest Request) : IRequest<Result>;

public sealed class AddTaskCommentCommandValidator : AbstractValidator<AddTaskCommentCommand>
{
    public AddTaskCommentCommandValidator()
    {
        RuleFor(x => x.TaskId).NotEmpty();
        RuleFor(x => x.Request.Content).NotEmpty().MaximumLength(4000);
    }
}

public sealed class AddTaskCommentCommandHandler : IRequestHandler<AddTaskCommentCommand, Result>
{
    private readonly ITaskService _service;
    public AddTaskCommentCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(AddTaskCommentCommand request, CancellationToken ct) =>
        _service.AddCommentAsync(request.TaskId, request.Request, ct);
}

public sealed record AddTaskAttachmentCommand(Guid TaskId, AddTaskAttachmentRequest Request) : IRequest<Result<Guid>>;

public sealed class AddTaskAttachmentCommandValidator : AbstractValidator<AddTaskAttachmentCommand>
{
    public AddTaskAttachmentCommandValidator()
    {
        RuleFor(x => x.TaskId).NotEmpty();
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(260);
        RuleFor(x => x.Request.Url).MaximumLength(2000).When(x => x.Request.Url is not null);
        RuleFor(x => x.Request.StorageKey).MaximumLength(500).When(x => x.Request.StorageKey is not null);
    }
}

public sealed class AddTaskAttachmentCommandHandler : IRequestHandler<AddTaskAttachmentCommand, Result<Guid>>
{
    private readonly ITaskService _service;
    public AddTaskAttachmentCommandHandler(ITaskService service) => _service = service;
    public Task<Result<Guid>> Handle(AddTaskAttachmentCommand request, CancellationToken ct) =>
        _service.AddAttachmentAsync(request.TaskId, request.Request, ct);
}

public sealed record RemoveTaskAttachmentCommand(Guid TaskId, Guid AttachmentId) : IRequest<Result>;

public sealed class RemoveTaskAttachmentCommandValidator : AbstractValidator<RemoveTaskAttachmentCommand>
{
    public RemoveTaskAttachmentCommandValidator()
    {
        RuleFor(x => x.TaskId).NotEmpty();
        RuleFor(x => x.AttachmentId).NotEmpty();
    }
}

public sealed class RemoveTaskAttachmentCommandHandler : IRequestHandler<RemoveTaskAttachmentCommand, Result>
{
    private readonly ITaskService _service;
    public RemoveTaskAttachmentCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(RemoveTaskAttachmentCommand request, CancellationToken ct) =>
        _service.RemoveAttachmentAsync(request.TaskId, request.AttachmentId, ct);
}

public sealed record LinkTaskObjectCommand(Guid TaskId, string ObjectType, Guid ObjectId) : IRequest<Result>;

public sealed class LinkTaskObjectCommandValidator : AbstractValidator<LinkTaskObjectCommand>
{
    public LinkTaskObjectCommandValidator()
    {
        RuleFor(x => x.TaskId).NotEmpty();
        RuleFor(x => x.ObjectType).NotEmpty().MaximumLength(64);
        RuleFor(x => x.ObjectId).NotEmpty();
    }
}

public sealed class LinkTaskObjectCommandHandler : IRequestHandler<LinkTaskObjectCommand, Result>
{
    private readonly ITaskService _service;
    public LinkTaskObjectCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(LinkTaskObjectCommand request, CancellationToken ct) =>
        _service.LinkObjectAsync(request.TaskId, request.ObjectType, request.ObjectId, ct);
}

public sealed record UnlinkTaskObjectCommand(Guid TaskId, string ObjectType, Guid ObjectId) : IRequest<Result>;

public sealed class UnlinkTaskObjectCommandValidator : AbstractValidator<UnlinkTaskObjectCommand>
{
    public UnlinkTaskObjectCommandValidator()
    {
        RuleFor(x => x.TaskId).NotEmpty();
        RuleFor(x => x.ObjectType).NotEmpty().MaximumLength(64);
        RuleFor(x => x.ObjectId).NotEmpty();
    }
}

public sealed class UnlinkTaskObjectCommandHandler : IRequestHandler<UnlinkTaskObjectCommand, Result>
{
    private readonly ITaskService _service;
    public UnlinkTaskObjectCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(UnlinkTaskObjectCommand request, CancellationToken ct) =>
        _service.UnlinkObjectAsync(request.TaskId, request.ObjectType, request.ObjectId, ct);
}

public sealed record LinkTaskDocumentCommand(Guid TaskId, Guid MeetingDocumentId) : IRequest<Result>;

public sealed class LinkTaskDocumentCommandValidator : AbstractValidator<LinkTaskDocumentCommand>
{
    public LinkTaskDocumentCommandValidator()
    {
        RuleFor(x => x.TaskId).NotEmpty();
        RuleFor(x => x.MeetingDocumentId).NotEmpty();
    }
}

public sealed class LinkTaskDocumentCommandHandler : IRequestHandler<LinkTaskDocumentCommand, Result>
{
    private readonly ITaskService _service;
    public LinkTaskDocumentCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(LinkTaskDocumentCommand request, CancellationToken ct) =>
        _service.LinkDocumentAsync(request.TaskId, request.MeetingDocumentId, ct);
}

public sealed record UnlinkTaskDocumentCommand(Guid TaskId, Guid MeetingDocumentId) : IRequest<Result>;

public sealed class UnlinkTaskDocumentCommandValidator : AbstractValidator<UnlinkTaskDocumentCommand>
{
    public UnlinkTaskDocumentCommandValidator()
    {
        RuleFor(x => x.TaskId).NotEmpty();
        RuleFor(x => x.MeetingDocumentId).NotEmpty();
    }
}

public sealed class UnlinkTaskDocumentCommandHandler : IRequestHandler<UnlinkTaskDocumentCommand, Result>
{
    private readonly ITaskService _service;
    public UnlinkTaskDocumentCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(UnlinkTaskDocumentCommand request, CancellationToken ct) =>
        _service.UnlinkDocumentAsync(request.TaskId, request.MeetingDocumentId, ct);
}

public sealed record MoveTaskKanbanCommand(Guid TaskId, MoveTaskKanbanRequest Request) : IRequest<Result>;

public sealed class MoveTaskKanbanCommandValidator : AbstractValidator<MoveTaskKanbanCommand>
{
    public MoveTaskKanbanCommandValidator()
    {
        RuleFor(x => x.TaskId).NotEmpty();
        RuleFor(x => x.Request.OrderIndex).GreaterThanOrEqualTo(0);
    }
}

public sealed class MoveTaskKanbanCommandHandler : IRequestHandler<MoveTaskKanbanCommand, Result>
{
    private readonly ITaskService _service;
    public MoveTaskKanbanCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(MoveTaskKanbanCommand request, CancellationToken ct) =>
        _service.MoveKanbanAsync(request.TaskId, request.Request, ct);
}

public sealed record ApplyTaskSlaCommand(Guid TaskId, ApplyTaskSlaRequest Request) : IRequest<Result>;

public sealed class ApplyTaskSlaCommandValidator : AbstractValidator<ApplyTaskSlaCommand>
{
    public ApplyTaskSlaCommandValidator() => RuleFor(x => x.TaskId).NotEmpty();
}

public sealed class ApplyTaskSlaCommandHandler : IRequestHandler<ApplyTaskSlaCommand, Result>
{
    private readonly ITaskService _service;
    public ApplyTaskSlaCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(ApplyTaskSlaCommand request, CancellationToken ct) =>
        _service.ApplySlaAsync(request.TaskId, request.Request, ct);
}

public sealed record RequestTaskAssignmentCommand(Guid TaskId, CreateTaskAssignmentRequest Request) : IRequest<Result<Guid>>;

public sealed class RequestTaskAssignmentCommandValidator : AbstractValidator<RequestTaskAssignmentCommand>
{
    public RequestTaskAssignmentCommandValidator()
    {
        RuleFor(x => x.TaskId).NotEmpty();
        RuleFor(x => x.Request.TargetUserId).NotEmpty();
        RuleFor(x => x.Request.Note).MaximumLength(1000).When(x => x.Request.Note is not null);
    }
}

public sealed class RequestTaskAssignmentCommandHandler : IRequestHandler<RequestTaskAssignmentCommand, Result<Guid>>
{
    private readonly ITaskService _service;
    public RequestTaskAssignmentCommandHandler(ITaskService service) => _service = service;
    public Task<Result<Guid>> Handle(RequestTaskAssignmentCommand request, CancellationToken ct) =>
        _service.RequestAssignmentAsync(request.TaskId, request.Request, ct);
}

public sealed record ApproveTaskAssignmentRequestCommand(Guid TaskId, Guid RequestId, RespondTaskAssignmentRequest Request) : IRequest<Result>;

public sealed class ApproveTaskAssignmentRequestCommandValidator : AbstractValidator<ApproveTaskAssignmentRequestCommand>
{
    public ApproveTaskAssignmentRequestCommandValidator()
    {
        RuleFor(x => x.TaskId).NotEmpty();
        RuleFor(x => x.RequestId).NotEmpty();
        RuleFor(x => x.Request.Note).MaximumLength(1000).When(x => x.Request.Note is not null);
    }
}

public sealed class ApproveTaskAssignmentRequestCommandHandler : IRequestHandler<ApproveTaskAssignmentRequestCommand, Result>
{
    private readonly ITaskService _service;
    public ApproveTaskAssignmentRequestCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(ApproveTaskAssignmentRequestCommand request, CancellationToken ct) =>
        _service.ApproveAssignmentRequestAsync(request.TaskId, request.RequestId, request.Request, ct);
}

public sealed record RejectTaskAssignmentRequestCommand(Guid TaskId, Guid RequestId, RespondTaskAssignmentRequest Request) : IRequest<Result>;

public sealed class RejectTaskAssignmentRequestCommandValidator : AbstractValidator<RejectTaskAssignmentRequestCommand>
{
    public RejectTaskAssignmentRequestCommandValidator()
    {
        RuleFor(x => x.TaskId).NotEmpty();
        RuleFor(x => x.RequestId).NotEmpty();
        RuleFor(x => x.Request.Note).MaximumLength(1000).When(x => x.Request.Note is not null);
    }
}

public sealed class RejectTaskAssignmentRequestCommandHandler : IRequestHandler<RejectTaskAssignmentRequestCommand, Result>
{
    private readonly ITaskService _service;
    public RejectTaskAssignmentRequestCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(RejectTaskAssignmentRequestCommand request, CancellationToken ct) =>
        _service.RejectAssignmentRequestAsync(request.TaskId, request.RequestId, request.Request, ct);
}

public sealed record CancelTaskAssignmentRequestCommand(Guid TaskId, Guid RequestId) : IRequest<Result>;

public sealed class CancelTaskAssignmentRequestCommandValidator : AbstractValidator<CancelTaskAssignmentRequestCommand>
{
    public CancelTaskAssignmentRequestCommandValidator()
    {
        RuleFor(x => x.TaskId).NotEmpty();
        RuleFor(x => x.RequestId).NotEmpty();
    }
}

public sealed class CancelTaskAssignmentRequestCommandHandler : IRequestHandler<CancelTaskAssignmentRequestCommand, Result>
{
    private readonly ITaskService _service;
    public CancelTaskAssignmentRequestCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(CancelTaskAssignmentRequestCommand request, CancellationToken ct) =>
        _service.CancelAssignmentRequestAsync(request.TaskId, request.RequestId, ct);
}

public sealed record ConfigureTaskWorkflowIntegrationCommand(Guid TaskId, ConfigureTaskWorkflowIntegrationRequest Request) : IRequest<Result>;

public sealed class ConfigureTaskWorkflowIntegrationCommandValidator : AbstractValidator<ConfigureTaskWorkflowIntegrationCommand>
{
    public ConfigureTaskWorkflowIntegrationCommandValidator()
    {
        RuleFor(x => x.TaskId).NotEmpty();
        RuleFor(x => x.Request.IntegrationKey).NotEmpty().MaximumLength(128);
    }
}

public sealed class ConfigureTaskWorkflowIntegrationCommandHandler : IRequestHandler<ConfigureTaskWorkflowIntegrationCommand, Result>
{
    private readonly ITaskService _service;
    public ConfigureTaskWorkflowIntegrationCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(ConfigureTaskWorkflowIntegrationCommand request, CancellationToken ct) =>
        _service.ConfigureWorkflowIntegrationPointAsync(request.TaskId, request.Request, ct);
}
