using EOP.Application.BackgroundJobs.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.BackgroundJobs;

// Definitions

public sealed record CreateBackgroundJobDefinitionCommand(CreateBackgroundJobDefinitionRequest Request) : IRequest<Result<Guid>>;

public sealed class CreateBackgroundJobDefinitionCommandValidator : AbstractValidator<CreateBackgroundJobDefinitionCommand>
{
    public CreateBackgroundJobDefinitionCommandValidator()
    {
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Request.HandlerKey).NotEmpty().MaximumLength(128);
        RuleFor(x => x.Request.Description).MaximumLength(2000).When(x => x.Request.Description is not null);
    }
}

public sealed class CreateBackgroundJobDefinitionCommandHandler : IRequestHandler<CreateBackgroundJobDefinitionCommand, Result<Guid>>
{
    private readonly IBackgroundJobService _service;
    public CreateBackgroundJobDefinitionCommandHandler(IBackgroundJobService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateBackgroundJobDefinitionCommand request, CancellationToken ct) =>
        _service.CreateDefinitionAsync(request.Request, ct);
}

public sealed record UpdateBackgroundJobDefinitionCommand(Guid JobDefinitionId, UpdateBackgroundJobDefinitionRequest Request) : IRequest<Result>;

public sealed class UpdateBackgroundJobDefinitionCommandValidator : AbstractValidator<UpdateBackgroundJobDefinitionCommand>
{
    public UpdateBackgroundJobDefinitionCommandValidator()
    {
        RuleFor(x => x.JobDefinitionId).NotEmpty();
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Request.HandlerKey).NotEmpty().MaximumLength(128);
        RuleFor(x => x.Request.Description).MaximumLength(2000).When(x => x.Request.Description is not null);
    }
}

public sealed class UpdateBackgroundJobDefinitionCommandHandler : IRequestHandler<UpdateBackgroundJobDefinitionCommand, Result>
{
    private readonly IBackgroundJobService _service;
    public UpdateBackgroundJobDefinitionCommandHandler(IBackgroundJobService service) => _service = service;
    public Task<Result> Handle(UpdateBackgroundJobDefinitionCommand request, CancellationToken ct) =>
        _service.UpdateDefinitionAsync(request.JobDefinitionId, request.Request, ct);
}

public sealed record DeleteBackgroundJobDefinitionCommand(Guid JobDefinitionId) : IRequest<Result>;

public sealed class DeleteBackgroundJobDefinitionCommandValidator : AbstractValidator<DeleteBackgroundJobDefinitionCommand>
{
    public DeleteBackgroundJobDefinitionCommandValidator() => RuleFor(x => x.JobDefinitionId).NotEmpty();
}

public sealed class DeleteBackgroundJobDefinitionCommandHandler : IRequestHandler<DeleteBackgroundJobDefinitionCommand, Result>
{
    private readonly IBackgroundJobService _service;
    public DeleteBackgroundJobDefinitionCommandHandler(IBackgroundJobService service) => _service = service;
    public Task<Result> Handle(DeleteBackgroundJobDefinitionCommand request, CancellationToken ct) =>
        _service.DeleteDefinitionAsync(request.JobDefinitionId, ct);
}

public sealed record ActivateBackgroundJobDefinitionCommand(Guid JobDefinitionId) : IRequest<Result>;

public sealed class ActivateBackgroundJobDefinitionCommandValidator : AbstractValidator<ActivateBackgroundJobDefinitionCommand>
{
    public ActivateBackgroundJobDefinitionCommandValidator() => RuleFor(x => x.JobDefinitionId).NotEmpty();
}

public sealed class ActivateBackgroundJobDefinitionCommandHandler : IRequestHandler<ActivateBackgroundJobDefinitionCommand, Result>
{
    private readonly IBackgroundJobService _service;
    public ActivateBackgroundJobDefinitionCommandHandler(IBackgroundJobService service) => _service = service;
    public Task<Result> Handle(ActivateBackgroundJobDefinitionCommand request, CancellationToken ct) =>
        _service.ActivateDefinitionAsync(request.JobDefinitionId, ct);
}

public sealed record DeactivateBackgroundJobDefinitionCommand(Guid JobDefinitionId) : IRequest<Result>;

public sealed class DeactivateBackgroundJobDefinitionCommandValidator : AbstractValidator<DeactivateBackgroundJobDefinitionCommand>
{
    public DeactivateBackgroundJobDefinitionCommandValidator() => RuleFor(x => x.JobDefinitionId).NotEmpty();
}

public sealed class DeactivateBackgroundJobDefinitionCommandHandler : IRequestHandler<DeactivateBackgroundJobDefinitionCommand, Result>
{
    private readonly IBackgroundJobService _service;
    public DeactivateBackgroundJobDefinitionCommandHandler(IBackgroundJobService service) => _service = service;
    public Task<Result> Handle(DeactivateBackgroundJobDefinitionCommand request, CancellationToken ct) =>
        _service.DeactivateDefinitionAsync(request.JobDefinitionId, ct);
}

// Scheduling

public sealed record ScheduleOneTimeBackgroundJobCommand(ScheduleOneTimeBackgroundJobRequest Request) : IRequest<Result<Guid>>;

public sealed class ScheduleOneTimeBackgroundJobCommandValidator : AbstractValidator<ScheduleOneTimeBackgroundJobCommand>
{
    public ScheduleOneTimeBackgroundJobCommandValidator()
    {
        RuleFor(x => x.Request.HandlerKey).NotEmpty().MaximumLength(128);
        RuleFor(x => x.Request.CorrelationId).MaximumLength(128).When(x => x.Request.CorrelationId is not null);
    }
}

public sealed class ScheduleOneTimeBackgroundJobCommandHandler : IRequestHandler<ScheduleOneTimeBackgroundJobCommand, Result<Guid>>
{
    private readonly IBackgroundJobService _service;
    public ScheduleOneTimeBackgroundJobCommandHandler(IBackgroundJobService service) => _service = service;
    public Task<Result<Guid>> Handle(ScheduleOneTimeBackgroundJobCommand request, CancellationToken ct) =>
        _service.ScheduleOneTimeAsync(request.Request, ct);
}

public sealed record ScheduleDelayedBackgroundJobCommand(ScheduleDelayedBackgroundJobRequest Request) : IRequest<Result<Guid>>;

public sealed class ScheduleDelayedBackgroundJobCommandValidator : AbstractValidator<ScheduleDelayedBackgroundJobCommand>
{
    public ScheduleDelayedBackgroundJobCommandValidator()
    {
        RuleFor(x => x.Request.HandlerKey).NotEmpty().MaximumLength(128);
        RuleFor(x => x.Request.Delay).GreaterThan(TimeSpan.Zero);
        RuleFor(x => x.Request.CorrelationId).MaximumLength(128).When(x => x.Request.CorrelationId is not null);
    }
}

public sealed class ScheduleDelayedBackgroundJobCommandHandler : IRequestHandler<ScheduleDelayedBackgroundJobCommand, Result<Guid>>
{
    private readonly IBackgroundJobService _service;
    public ScheduleDelayedBackgroundJobCommandHandler(IBackgroundJobService service) => _service = service;
    public Task<Result<Guid>> Handle(ScheduleDelayedBackgroundJobCommand request, CancellationToken ct) =>
        _service.ScheduleDelayedAsync(request.Request, ct);
}

public sealed record ScheduleRecurringBackgroundJobCommand(ScheduleRecurringBackgroundJobRequest Request) : IRequest<Result<Guid>>;

public sealed class ScheduleRecurringBackgroundJobCommandValidator : AbstractValidator<ScheduleRecurringBackgroundJobCommand>
{
    public ScheduleRecurringBackgroundJobCommandValidator()
    {
        RuleFor(x => x.Request.HandlerKey).NotEmpty().MaximumLength(128);
        RuleFor(x => x.Request.Interval).GreaterThan(TimeSpan.Zero);
        RuleFor(x => x.Request.EndAt).GreaterThan(x => x.Request.StartAt).When(x => x.Request.StartAt.HasValue && x.Request.EndAt.HasValue);
        RuleFor(x => x.Request.CorrelationId).MaximumLength(128).When(x => x.Request.CorrelationId is not null);
    }
}

public sealed class ScheduleRecurringBackgroundJobCommandHandler : IRequestHandler<ScheduleRecurringBackgroundJobCommand, Result<Guid>>
{
    private readonly IBackgroundJobService _service;
    public ScheduleRecurringBackgroundJobCommandHandler(IBackgroundJobService service) => _service = service;
    public Task<Result<Guid>> Handle(ScheduleRecurringBackgroundJobCommand request, CancellationToken ct) =>
        _service.ScheduleRecurringAsync(request.Request, ct);
}

public sealed record ScheduleCronBackgroundJobCommand(ScheduleCronBackgroundJobRequest Request) : IRequest<Result<Guid>>;

public sealed class ScheduleCronBackgroundJobCommandValidator : AbstractValidator<ScheduleCronBackgroundJobCommand>
{
    public ScheduleCronBackgroundJobCommandValidator()
    {
        RuleFor(x => x.Request.HandlerKey).NotEmpty().MaximumLength(128);
        RuleFor(x => x.Request.CronExpression).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Request.TimeZoneId).MaximumLength(64).When(x => x.Request.TimeZoneId is not null);
        RuleFor(x => x.Request.EndAt).GreaterThan(x => x.Request.StartAt).When(x => x.Request.StartAt.HasValue && x.Request.EndAt.HasValue);
        RuleFor(x => x.Request.CorrelationId).MaximumLength(128).When(x => x.Request.CorrelationId is not null);
    }
}

public sealed class ScheduleCronBackgroundJobCommandHandler : IRequestHandler<ScheduleCronBackgroundJobCommand, Result<Guid>>
{
    private readonly IBackgroundJobService _service;
    public ScheduleCronBackgroundJobCommandHandler(IBackgroundJobService service) => _service = service;
    public Task<Result<Guid>> Handle(ScheduleCronBackgroundJobCommand request, CancellationToken ct) =>
        _service.ScheduleCronAsync(request.Request, ct);
}

public sealed record CancelBackgroundJobExecutionCommand(Guid ExecutionId, string? Reason = null) : IRequest<Result>;

public sealed class CancelBackgroundJobExecutionCommandValidator : AbstractValidator<CancelBackgroundJobExecutionCommand>
{
    public CancelBackgroundJobExecutionCommandValidator()
    {
        RuleFor(x => x.ExecutionId).NotEmpty();
        RuleFor(x => x.Reason).MaximumLength(1000).When(x => x.Reason is not null);
    }
}

public sealed class CancelBackgroundJobExecutionCommandHandler : IRequestHandler<CancelBackgroundJobExecutionCommand, Result>
{
    private readonly IBackgroundJobService _service;
    public CancelBackgroundJobExecutionCommandHandler(IBackgroundJobService service) => _service = service;
    public Task<Result> Handle(CancelBackgroundJobExecutionCommand request, CancellationToken ct) =>
        _service.CancelExecutionAsync(request.ExecutionId, request.Reason, ct);
}

public sealed record RetryBackgroundJobExecutionCommand(Guid ExecutionId) : IRequest<Result>;

public sealed class RetryBackgroundJobExecutionCommandValidator : AbstractValidator<RetryBackgroundJobExecutionCommand>
{
    public RetryBackgroundJobExecutionCommandValidator() => RuleFor(x => x.ExecutionId).NotEmpty();
}

public sealed class RetryBackgroundJobExecutionCommandHandler : IRequestHandler<RetryBackgroundJobExecutionCommand, Result>
{
    private readonly IBackgroundJobService _service;
    public RetryBackgroundJobExecutionCommandHandler(IBackgroundJobService service) => _service = service;
    public Task<Result> Handle(RetryBackgroundJobExecutionCommand request, CancellationToken ct) =>
        _service.RetryExecutionAsync(request.ExecutionId, ct);
}

// Dead letter queue

public sealed record DeleteBackgroundJobDeadLetterItemCommand(Guid DeadLetterItemId) : IRequest<Result>;

public sealed class DeleteBackgroundJobDeadLetterItemCommandValidator : AbstractValidator<DeleteBackgroundJobDeadLetterItemCommand>
{
    public DeleteBackgroundJobDeadLetterItemCommandValidator() => RuleFor(x => x.DeadLetterItemId).NotEmpty();
}

public sealed class DeleteBackgroundJobDeadLetterItemCommandHandler : IRequestHandler<DeleteBackgroundJobDeadLetterItemCommand, Result>
{
    private readonly IBackgroundJobService _service;
    public DeleteBackgroundJobDeadLetterItemCommandHandler(IBackgroundJobService service) => _service = service;
    public Task<Result> Handle(DeleteBackgroundJobDeadLetterItemCommand request, CancellationToken ct) =>
        _service.DeleteDeadLetterItemAsync(request.DeadLetterItemId, ct);
}

public sealed record RetryBackgroundJobDeadLetterItemCommand(Guid DeadLetterItemId) : IRequest<Result>;

public sealed class RetryBackgroundJobDeadLetterItemCommandValidator : AbstractValidator<RetryBackgroundJobDeadLetterItemCommand>
{
    public RetryBackgroundJobDeadLetterItemCommandValidator() => RuleFor(x => x.DeadLetterItemId).NotEmpty();
}

public sealed class RetryBackgroundJobDeadLetterItemCommandHandler : IRequestHandler<RetryBackgroundJobDeadLetterItemCommand, Result>
{
    private readonly IBackgroundJobService _service;
    public RetryBackgroundJobDeadLetterItemCommandHandler(IBackgroundJobService service) => _service = service;
    public Task<Result> Handle(RetryBackgroundJobDeadLetterItemCommand request, CancellationToken ct) =>
        _service.RetryDeadLetterItemAsync(request.DeadLetterItemId, ct);
}

// Workflow job scheduling helpers

public sealed record ScheduleWorkflowDelayJobCommand(ScheduleWorkflowDelayJobRequest Request) : IRequest<Result<Guid>>;

public sealed class ScheduleWorkflowDelayJobCommandValidator : AbstractValidator<ScheduleWorkflowDelayJobCommand>
{
    public ScheduleWorkflowDelayJobCommandValidator()
    {
        RuleFor(x => x.Request.WorkflowInstanceId).NotEmpty();
        RuleFor(x => x.Request.WorkflowNodeId).NotEmpty();
        RuleFor(x => x.Request.Delay).GreaterThan(TimeSpan.Zero);
        RuleFor(x => x.Request.CorrelationId).MaximumLength(128).When(x => x.Request.CorrelationId is not null);
    }
}

public sealed class ScheduleWorkflowDelayJobCommandHandler : IRequestHandler<ScheduleWorkflowDelayJobCommand, Result<Guid>>
{
    private readonly IBackgroundJobService _service;
    public ScheduleWorkflowDelayJobCommandHandler(IBackgroundJobService service) => _service = service;
    public Task<Result<Guid>> Handle(ScheduleWorkflowDelayJobCommand request, CancellationToken ct) =>
        _service.ScheduleWorkflowDelayAsync(request.Request, ct);
}

public sealed record ScheduleWorkflowReminderJobCommand(ScheduleWorkflowReminderJobRequest Request) : IRequest<Result<Guid>>;

public sealed class ScheduleWorkflowReminderJobCommandValidator : AbstractValidator<ScheduleWorkflowReminderJobCommand>
{
    public ScheduleWorkflowReminderJobCommandValidator()
    {
        RuleFor(x => x.Request.WorkflowInstanceId).NotEmpty();
        RuleFor(x => x.Request.RemindAt).NotEmpty();
        RuleFor(x => x.Request.CorrelationId).MaximumLength(128).When(x => x.Request.CorrelationId is not null);
    }
}

public sealed class ScheduleWorkflowReminderJobCommandHandler : IRequestHandler<ScheduleWorkflowReminderJobCommand, Result<Guid>>
{
    private readonly IBackgroundJobService _service;
    public ScheduleWorkflowReminderJobCommandHandler(IBackgroundJobService service) => _service = service;
    public Task<Result<Guid>> Handle(ScheduleWorkflowReminderJobCommand request, CancellationToken ct) =>
        _service.ScheduleWorkflowReminderAsync(request.Request, ct);
}

public sealed record ScheduleWorkflowTimeoutJobCommand(ScheduleWorkflowTimeoutJobRequest Request) : IRequest<Result<Guid>>;

public sealed class ScheduleWorkflowTimeoutJobCommandValidator : AbstractValidator<ScheduleWorkflowTimeoutJobCommand>
{
    public ScheduleWorkflowTimeoutJobCommandValidator()
    {
        RuleFor(x => x.Request.WorkflowInstanceId).NotEmpty();
        RuleFor(x => x.Request.TimeoutAt).NotEmpty();
        RuleFor(x => x.Request.CorrelationId).MaximumLength(128).When(x => x.Request.CorrelationId is not null);
    }
}

public sealed class ScheduleWorkflowTimeoutJobCommandHandler : IRequestHandler<ScheduleWorkflowTimeoutJobCommand, Result<Guid>>
{
    private readonly IBackgroundJobService _service;
    public ScheduleWorkflowTimeoutJobCommandHandler(IBackgroundJobService service) => _service = service;
    public Task<Result<Guid>> Handle(ScheduleWorkflowTimeoutJobCommand request, CancellationToken ct) =>
        _service.ScheduleWorkflowTimeoutAsync(request.Request, ct);
}

public sealed record ScheduleWorkflowEscalationJobCommand(ScheduleWorkflowEscalationJobRequest Request) : IRequest<Result<Guid>>;

public sealed class ScheduleWorkflowEscalationJobCommandValidator : AbstractValidator<ScheduleWorkflowEscalationJobCommand>
{
    public ScheduleWorkflowEscalationJobCommandValidator()
    {
        RuleFor(x => x.Request.WorkflowInstanceId).NotEmpty();
        RuleFor(x => x.Request.EscalateAt).NotEmpty();
        RuleFor(x => x.Request.CorrelationId).MaximumLength(128).When(x => x.Request.CorrelationId is not null);
    }
}

public sealed class ScheduleWorkflowEscalationJobCommandHandler : IRequestHandler<ScheduleWorkflowEscalationJobCommand, Result<Guid>>
{
    private readonly IBackgroundJobService _service;
    public ScheduleWorkflowEscalationJobCommandHandler(IBackgroundJobService service) => _service = service;
    public Task<Result<Guid>> Handle(ScheduleWorkflowEscalationJobCommand request, CancellationToken ct) =>
        _service.ScheduleWorkflowEscalationAsync(request.Request, ct);
}
