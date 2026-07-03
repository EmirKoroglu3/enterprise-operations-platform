using EOP.Application.Decisions.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Decisions;

public sealed record CreateDecisionCommand(CreateDecisionRequest Request) : IRequest<Result<Guid>>;

public sealed class CreateDecisionCommandValidator : AbstractValidator<CreateDecisionCommand>
{
    public CreateDecisionCommandValidator()
    {
        RuleFor(x => x.Request.Title).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Request.OwnerUserId).NotEmpty();
    }
}

public sealed class CreateDecisionCommandHandler : IRequestHandler<CreateDecisionCommand, Result<Guid>>
{
    private readonly IDecisionService _service;
    public CreateDecisionCommandHandler(IDecisionService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateDecisionCommand request, CancellationToken ct) => _service.CreateAsync(request.Request, ct);
}

public sealed record UpdateDecisionCommand(Guid DecisionId, UpdateDecisionRequest Request) : IRequest<Result>;

public sealed class UpdateDecisionCommandValidator : AbstractValidator<UpdateDecisionCommand>
{
    public UpdateDecisionCommandValidator()
    {
        RuleFor(x => x.DecisionId).NotEmpty();
        RuleFor(x => x.Request.Title).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Request.Summary).MaximumLength(4000).When(x => x.Request.Summary is not null);
    }
}

public sealed class UpdateDecisionCommandHandler : IRequestHandler<UpdateDecisionCommand, Result>
{
    private readonly IDecisionService _service;
    public UpdateDecisionCommandHandler(IDecisionService service) => _service = service;
    public Task<Result> Handle(UpdateDecisionCommand request, CancellationToken ct) => _service.UpdateAsync(request.DecisionId, request.Request, ct);
}

public sealed record DeleteDecisionCommand(Guid DecisionId) : IRequest<Result>;

public sealed class DeleteDecisionCommandValidator : AbstractValidator<DeleteDecisionCommand>
{
    public DeleteDecisionCommandValidator() => RuleFor(x => x.DecisionId).NotEmpty();
}

public sealed class DeleteDecisionCommandHandler : IRequestHandler<DeleteDecisionCommand, Result>
{
    private readonly IDecisionService _service;
    public DeleteDecisionCommandHandler(IDecisionService service) => _service = service;
    public Task<Result> Handle(DeleteDecisionCommand request, CancellationToken ct) => _service.DeleteAsync(request.DecisionId, ct);
}

public sealed record ConvertPendingDecisionCommand(Guid PendingDecisionId) : IRequest<Result<Guid>>;

public sealed class ConvertPendingDecisionCommandValidator : AbstractValidator<ConvertPendingDecisionCommand>
{
    public ConvertPendingDecisionCommandValidator() => RuleFor(x => x.PendingDecisionId).NotEmpty();
}

public sealed class ConvertPendingDecisionCommandHandler : IRequestHandler<ConvertPendingDecisionCommand, Result<Guid>>
{
    private readonly IDecisionService _service;
    public ConvertPendingDecisionCommandHandler(IDecisionService service) => _service = service;
    public Task<Result<Guid>> Handle(ConvertPendingDecisionCommand request, CancellationToken ct) =>
        _service.ConvertPendingDecisionAsync(request.PendingDecisionId, ct);
}

public sealed record ConfigureDecisionApprovalCommand(Guid DecisionId, ConfigureDecisionApprovalRequest Request) : IRequest<Result>;

public sealed class ConfigureDecisionApprovalCommandValidator : AbstractValidator<ConfigureDecisionApprovalCommand>
{
    public ConfigureDecisionApprovalCommandValidator()
    {
        RuleFor(x => x.DecisionId).NotEmpty();
        RuleFor(x => x.Request.Steps).NotNull();
        RuleForEach(x => x.Request.Steps).ChildRules(step =>
        {
            step.RuleFor(s => s.Level).GreaterThan(0);
            step.RuleFor(s => s.ParallelGroup).GreaterThanOrEqualTo(0);
            step.RuleFor(s => s.ApproverUserId).NotEmpty();
        });
    }
}

public sealed class ConfigureDecisionApprovalCommandHandler : IRequestHandler<ConfigureDecisionApprovalCommand, Result>
{
    private readonly IDecisionService _service;
    public ConfigureDecisionApprovalCommandHandler(IDecisionService service) => _service = service;
    public Task<Result> Handle(ConfigureDecisionApprovalCommand request, CancellationToken ct) =>
        _service.ConfigureApprovalAsync(request.DecisionId, request.Request, ct);
}

public sealed record ProposeDecisionCommand(Guid DecisionId) : IRequest<Result>;
public sealed class ProposeDecisionCommandValidator : AbstractValidator<ProposeDecisionCommand>
{
    public ProposeDecisionCommandValidator() => RuleFor(x => x.DecisionId).NotEmpty();
}
public sealed class ProposeDecisionCommandHandler : IRequestHandler<ProposeDecisionCommand, Result>
{
    private readonly IDecisionService _service;
    public ProposeDecisionCommandHandler(IDecisionService service) => _service = service;
    public Task<Result> Handle(ProposeDecisionCommand request, CancellationToken ct) => _service.ProposeAsync(request.DecisionId, ct);
}

public sealed record ApproveDecisionCommand(Guid DecisionId, string? Note) : IRequest<Result>;
public sealed class ApproveDecisionCommandValidator : AbstractValidator<ApproveDecisionCommand>
{
    public ApproveDecisionCommandValidator() => RuleFor(x => x.DecisionId).NotEmpty();
}
public sealed class ApproveDecisionCommandHandler : IRequestHandler<ApproveDecisionCommand, Result>
{
    private readonly IDecisionService _service;
    public ApproveDecisionCommandHandler(IDecisionService service) => _service = service;
    public Task<Result> Handle(ApproveDecisionCommand request, CancellationToken ct) => _service.ApproveAsync(request.DecisionId, request.Note, ct);
}

public sealed record RejectDecisionCommand(Guid DecisionId, string Reason) : IRequest<Result>;
public sealed class RejectDecisionCommandValidator : AbstractValidator<RejectDecisionCommand>
{
    public RejectDecisionCommandValidator()
    {
        RuleFor(x => x.DecisionId).NotEmpty();
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(1000);
    }
}
public sealed class RejectDecisionCommandHandler : IRequestHandler<RejectDecisionCommand, Result>
{
    private readonly IDecisionService _service;
    public RejectDecisionCommandHandler(IDecisionService service) => _service = service;
    public Task<Result> Handle(RejectDecisionCommand request, CancellationToken ct) => _service.RejectAsync(request.DecisionId, request.Reason, ct);
}

public sealed record CancelDecisionCommand(Guid DecisionId, string Reason) : IRequest<Result>;
public sealed class CancelDecisionCommandValidator : AbstractValidator<CancelDecisionCommand>
{
    public CancelDecisionCommandValidator()
    {
        RuleFor(x => x.DecisionId).NotEmpty();
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(1000);
    }
}
public sealed class CancelDecisionCommandHandler : IRequestHandler<CancelDecisionCommand, Result>
{
    private readonly IDecisionService _service;
    public CancelDecisionCommandHandler(IDecisionService service) => _service = service;
    public Task<Result> Handle(CancelDecisionCommand request, CancellationToken ct) => _service.CancelAsync(request.DecisionId, request.Reason, ct);
}

public sealed record ArchiveDecisionCommand(Guid DecisionId) : IRequest<Result>;
public sealed class ArchiveDecisionCommandValidator : AbstractValidator<ArchiveDecisionCommand>
{
    public ArchiveDecisionCommandValidator() => RuleFor(x => x.DecisionId).NotEmpty();
}
public sealed class ArchiveDecisionCommandHandler : IRequestHandler<ArchiveDecisionCommand, Result>
{
    private readonly IDecisionService _service;
    public ArchiveDecisionCommandHandler(IDecisionService service) => _service = service;
    public Task<Result> Handle(ArchiveDecisionCommand request, CancellationToken ct) => _service.ArchiveAsync(request.DecisionId, ct);
}

public sealed record AddDecisionStakeholderCommand(Guid DecisionId, Guid StakeholderUserId) : IRequest<Result>;
public sealed class AddDecisionStakeholderCommandValidator : AbstractValidator<AddDecisionStakeholderCommand>
{
    public AddDecisionStakeholderCommandValidator()
    {
        RuleFor(x => x.DecisionId).NotEmpty();
        RuleFor(x => x.StakeholderUserId).NotEmpty();
    }
}
public sealed class AddDecisionStakeholderCommandHandler : IRequestHandler<AddDecisionStakeholderCommand, Result>
{
    private readonly IDecisionService _service;
    public AddDecisionStakeholderCommandHandler(IDecisionService service) => _service = service;
    public Task<Result> Handle(AddDecisionStakeholderCommand request, CancellationToken ct) =>
        _service.AddStakeholderAsync(request.DecisionId, request.StakeholderUserId, ct);
}

public sealed record RemoveDecisionStakeholderCommand(Guid DecisionId, Guid StakeholderUserId) : IRequest<Result>;
public sealed class RemoveDecisionStakeholderCommandValidator : AbstractValidator<RemoveDecisionStakeholderCommand>
{
    public RemoveDecisionStakeholderCommandValidator()
    {
        RuleFor(x => x.DecisionId).NotEmpty();
        RuleFor(x => x.StakeholderUserId).NotEmpty();
    }
}
public sealed class RemoveDecisionStakeholderCommandHandler : IRequestHandler<RemoveDecisionStakeholderCommand, Result>
{
    private readonly IDecisionService _service;
    public RemoveDecisionStakeholderCommandHandler(IDecisionService service) => _service = service;
    public Task<Result> Handle(RemoveDecisionStakeholderCommand request, CancellationToken ct) =>
        _service.RemoveStakeholderAsync(request.DecisionId, request.StakeholderUserId, ct);
}

public sealed record LinkDecisionMeetingDocumentCommand(Guid DecisionId, Guid MeetingDocumentId) : IRequest<Result>;
public sealed class LinkDecisionMeetingDocumentCommandValidator : AbstractValidator<LinkDecisionMeetingDocumentCommand>
{
    public LinkDecisionMeetingDocumentCommandValidator()
    {
        RuleFor(x => x.DecisionId).NotEmpty();
        RuleFor(x => x.MeetingDocumentId).NotEmpty();
    }
}
public sealed class LinkDecisionMeetingDocumentCommandHandler : IRequestHandler<LinkDecisionMeetingDocumentCommand, Result>
{
    private readonly IDecisionService _service;
    public LinkDecisionMeetingDocumentCommandHandler(IDecisionService service) => _service = service;
    public Task<Result> Handle(LinkDecisionMeetingDocumentCommand request, CancellationToken ct) =>
        _service.LinkMeetingDocumentAsync(request.DecisionId, request.MeetingDocumentId, ct);
}

public sealed record LinkDecisionObjectCommand(Guid DecisionId, string ObjectType, Guid ObjectId) : IRequest<Result>;
public sealed class LinkDecisionObjectCommandValidator : AbstractValidator<LinkDecisionObjectCommand>
{
    public LinkDecisionObjectCommandValidator()
    {
        RuleFor(x => x.DecisionId).NotEmpty();
        RuleFor(x => x.ObjectType).NotEmpty().MaximumLength(64);
        RuleFor(x => x.ObjectId).NotEmpty();
    }
}
public sealed class LinkDecisionObjectCommandHandler : IRequestHandler<LinkDecisionObjectCommand, Result>
{
    private readonly IDecisionService _service;
    public LinkDecisionObjectCommandHandler(IDecisionService service) => _service = service;
    public Task<Result> Handle(LinkDecisionObjectCommand request, CancellationToken ct) =>
        _service.LinkObjectAsync(request.DecisionId, request.ObjectType, request.ObjectId, ct);
}

public sealed record UnlinkDecisionObjectCommand(Guid DecisionId, string ObjectType, Guid ObjectId) : IRequest<Result>;
public sealed class UnlinkDecisionObjectCommandValidator : AbstractValidator<UnlinkDecisionObjectCommand>
{
    public UnlinkDecisionObjectCommandValidator()
    {
        RuleFor(x => x.DecisionId).NotEmpty();
        RuleFor(x => x.ObjectType).NotEmpty().MaximumLength(64);
        RuleFor(x => x.ObjectId).NotEmpty();
    }
}
public sealed class UnlinkDecisionObjectCommandHandler : IRequestHandler<UnlinkDecisionObjectCommand, Result>
{
    private readonly IDecisionService _service;
    public UnlinkDecisionObjectCommandHandler(IDecisionService service) => _service = service;
    public Task<Result> Handle(UnlinkDecisionObjectCommand request, CancellationToken ct) =>
        _service.UnlinkObjectAsync(request.DecisionId, request.ObjectType, request.ObjectId, ct);
}

public sealed record CreateDecisionPendingActionItemCommand(
    Guid DecisionId,
    string Title,
    string? Description,
    Guid? ResponsibleUserId,
    DateTimeOffset? DueDate,
    Domain.Meetings.Enums.MeetingPriority Priority) : IRequest<Result<Guid>>;

public sealed class CreateDecisionPendingActionItemCommandValidator : AbstractValidator<CreateDecisionPendingActionItemCommand>
{
    public CreateDecisionPendingActionItemCommandValidator()
    {
        RuleFor(x => x.DecisionId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(300);
    }
}

public sealed class CreateDecisionPendingActionItemCommandHandler : IRequestHandler<CreateDecisionPendingActionItemCommand, Result<Guid>>
{
    private readonly IDecisionService _service;
    public CreateDecisionPendingActionItemCommandHandler(IDecisionService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateDecisionPendingActionItemCommand request, CancellationToken ct) =>
        _service.CreatePendingActionItemAsync(
            request.DecisionId,
            request.Title,
            request.Description,
            request.ResponsibleUserId,
            request.DueDate,
            request.Priority,
            ct);
}

