using EOP.Application.Notifications.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Notifications;

// Types

public sealed record CreateNotificationTypeCommand(CreateNotificationTypeRequest Request) : IRequest<Result<Guid>>;

public sealed class CreateNotificationTypeCommandValidator : AbstractValidator<CreateNotificationTypeCommand>
{
    public CreateNotificationTypeCommandValidator()
    {
        RuleFor(x => x.Request.Code).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.Description).MaximumLength(2000).When(x => x.Request.Description is not null);
    }
}

public sealed class CreateNotificationTypeCommandHandler : IRequestHandler<CreateNotificationTypeCommand, Result<Guid>>
{
    private readonly INotificationService _service;
    public CreateNotificationTypeCommandHandler(INotificationService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateNotificationTypeCommand request, CancellationToken ct) =>
        _service.CreateTypeAsync(request.Request, ct);
}

public sealed record UpdateNotificationTypeCommand(Guid TypeId, UpdateNotificationTypeRequest Request) : IRequest<Result>;

public sealed class UpdateNotificationTypeCommandValidator : AbstractValidator<UpdateNotificationTypeCommand>
{
    public UpdateNotificationTypeCommandValidator()
    {
        RuleFor(x => x.TypeId).NotEmpty();
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.Description).MaximumLength(2000).When(x => x.Request.Description is not null);
    }
}

public sealed class UpdateNotificationTypeCommandHandler : IRequestHandler<UpdateNotificationTypeCommand, Result>
{
    private readonly INotificationService _service;
    public UpdateNotificationTypeCommandHandler(INotificationService service) => _service = service;
    public Task<Result> Handle(UpdateNotificationTypeCommand request, CancellationToken ct) =>
        _service.UpdateTypeAsync(request.TypeId, request.Request, ct);
}

public sealed record DeleteNotificationTypeCommand(Guid TypeId) : IRequest<Result>;

public sealed class DeleteNotificationTypeCommandValidator : AbstractValidator<DeleteNotificationTypeCommand>
{
    public DeleteNotificationTypeCommandValidator() => RuleFor(x => x.TypeId).NotEmpty();
}

public sealed class DeleteNotificationTypeCommandHandler : IRequestHandler<DeleteNotificationTypeCommand, Result>
{
    private readonly INotificationService _service;
    public DeleteNotificationTypeCommandHandler(INotificationService service) => _service = service;
    public Task<Result> Handle(DeleteNotificationTypeCommand request, CancellationToken ct) =>
        _service.DeleteTypeAsync(request.TypeId, ct);
}

// Categories

public sealed record CreateNotificationCategoryCommand(CreateNotificationCategoryRequest Request) : IRequest<Result<Guid>>;

public sealed class CreateNotificationCategoryCommandValidator : AbstractValidator<CreateNotificationCategoryCommand>
{
    public CreateNotificationCategoryCommandValidator()
    {
        RuleFor(x => x.Request.Code).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.Description).MaximumLength(2000).When(x => x.Request.Description is not null);
    }
}

public sealed class CreateNotificationCategoryCommandHandler : IRequestHandler<CreateNotificationCategoryCommand, Result<Guid>>
{
    private readonly INotificationService _service;
    public CreateNotificationCategoryCommandHandler(INotificationService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateNotificationCategoryCommand request, CancellationToken ct) =>
        _service.CreateCategoryAsync(request.Request, ct);
}

public sealed record UpdateNotificationCategoryCommand(Guid CategoryId, UpdateNotificationCategoryRequest Request) : IRequest<Result>;

public sealed class UpdateNotificationCategoryCommandValidator : AbstractValidator<UpdateNotificationCategoryCommand>
{
    public UpdateNotificationCategoryCommandValidator()
    {
        RuleFor(x => x.CategoryId).NotEmpty();
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.Description).MaximumLength(2000).When(x => x.Request.Description is not null);
    }
}

public sealed class UpdateNotificationCategoryCommandHandler : IRequestHandler<UpdateNotificationCategoryCommand, Result>
{
    private readonly INotificationService _service;
    public UpdateNotificationCategoryCommandHandler(INotificationService service) => _service = service;
    public Task<Result> Handle(UpdateNotificationCategoryCommand request, CancellationToken ct) =>
        _service.UpdateCategoryAsync(request.CategoryId, request.Request, ct);
}

public sealed record DeleteNotificationCategoryCommand(Guid CategoryId) : IRequest<Result>;

public sealed class DeleteNotificationCategoryCommandValidator : AbstractValidator<DeleteNotificationCategoryCommand>
{
    public DeleteNotificationCategoryCommandValidator() => RuleFor(x => x.CategoryId).NotEmpty();
}

public sealed class DeleteNotificationCategoryCommandHandler : IRequestHandler<DeleteNotificationCategoryCommand, Result>
{
    private readonly INotificationService _service;
    public DeleteNotificationCategoryCommandHandler(INotificationService service) => _service = service;
    public Task<Result> Handle(DeleteNotificationCategoryCommand request, CancellationToken ct) =>
        _service.DeleteCategoryAsync(request.CategoryId, ct);
}

// Notifications

public sealed record CreateNotificationCommand(CreateNotificationRequest Request) : IRequest<Result<Guid>>;

public sealed class CreateNotificationCommandValidator : AbstractValidator<CreateNotificationCommand>
{
    public CreateNotificationCommandValidator()
    {
        RuleFor(x => x.Request.Title).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Request.Body).NotEmpty();
        RuleFor(x => x.Request.Summary).MaximumLength(1000).When(x => x.Request.Summary is not null);
    }
}

public sealed class CreateNotificationCommandHandler : IRequestHandler<CreateNotificationCommand, Result<Guid>>
{
    private readonly INotificationService _service;
    public CreateNotificationCommandHandler(INotificationService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateNotificationCommand request, CancellationToken ct) =>
        _service.CreateNotificationAsync(request.Request, ct);
}

public sealed record UpdateNotificationCommand(Guid NotificationId, UpdateNotificationRequest Request) : IRequest<Result>;

public sealed class UpdateNotificationCommandValidator : AbstractValidator<UpdateNotificationCommand>
{
    public UpdateNotificationCommandValidator()
    {
        RuleFor(x => x.NotificationId).NotEmpty();
        RuleFor(x => x.Request.Title).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Request.Body).NotEmpty();
        RuleFor(x => x.Request.Summary).MaximumLength(1000).When(x => x.Request.Summary is not null);
    }
}

public sealed class UpdateNotificationCommandHandler : IRequestHandler<UpdateNotificationCommand, Result>
{
    private readonly INotificationService _service;
    public UpdateNotificationCommandHandler(INotificationService service) => _service = service;
    public Task<Result> Handle(UpdateNotificationCommand request, CancellationToken ct) =>
        _service.UpdateNotificationAsync(request.NotificationId, request.Request, ct);
}

public sealed record DeleteNotificationCommand(Guid NotificationId) : IRequest<Result>;

public sealed class DeleteNotificationCommandValidator : AbstractValidator<DeleteNotificationCommand>
{
    public DeleteNotificationCommandValidator() => RuleFor(x => x.NotificationId).NotEmpty();
}

public sealed class DeleteNotificationCommandHandler : IRequestHandler<DeleteNotificationCommand, Result>
{
    private readonly INotificationService _service;
    public DeleteNotificationCommandHandler(INotificationService service) => _service = service;
    public Task<Result> Handle(DeleteNotificationCommand request, CancellationToken ct) =>
        _service.DeleteNotificationAsync(request.NotificationId, ct);
}

public sealed record DispatchNotificationCommand(DispatchNotificationRequest Request) : IRequest<Result<Guid>>;

public sealed class DispatchNotificationCommandValidator : AbstractValidator<DispatchNotificationCommand>
{
    public DispatchNotificationCommandValidator()
    {
        RuleFor(x => x.Request.Title).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Request.Body).NotEmpty();
        RuleFor(x => x.Request.RecipientUserIds).NotEmpty();
    }
}

public sealed class DispatchNotificationCommandHandler : IRequestHandler<DispatchNotificationCommand, Result<Guid>>
{
    private readonly INotificationService _service;
    public DispatchNotificationCommandHandler(INotificationService service) => _service = service;
    public Task<Result<Guid>> Handle(DispatchNotificationCommand request, CancellationToken ct) =>
        _service.DispatchNotificationAsync(request.Request, ct);
}

// Inbox

public sealed record MarkInboxReadCommand(Guid InboxItemId) : IRequest<Result>;

public sealed class MarkInboxReadCommandValidator : AbstractValidator<MarkInboxReadCommand>
{
    public MarkInboxReadCommandValidator() => RuleFor(x => x.InboxItemId).NotEmpty();
}

public sealed class MarkInboxReadCommandHandler : IRequestHandler<MarkInboxReadCommand, Result>
{
    private readonly INotificationService _service;
    public MarkInboxReadCommandHandler(INotificationService service) => _service = service;
    public Task<Result> Handle(MarkInboxReadCommand request, CancellationToken ct) =>
        _service.MarkInboxReadAsync(request.InboxItemId, ct);
}

public sealed record MarkInboxUnreadCommand(Guid InboxItemId) : IRequest<Result>;

public sealed class MarkInboxUnreadCommandValidator : AbstractValidator<MarkInboxUnreadCommand>
{
    public MarkInboxUnreadCommandValidator() => RuleFor(x => x.InboxItemId).NotEmpty();
}

public sealed class MarkInboxUnreadCommandHandler : IRequestHandler<MarkInboxUnreadCommand, Result>
{
    private readonly INotificationService _service;
    public MarkInboxUnreadCommandHandler(INotificationService service) => _service = service;
    public Task<Result> Handle(MarkInboxUnreadCommand request, CancellationToken ct) =>
        _service.MarkInboxUnreadAsync(request.InboxItemId, ct);
}

public sealed record ArchiveInboxItemCommand(Guid InboxItemId) : IRequest<Result>;

public sealed class ArchiveInboxItemCommandValidator : AbstractValidator<ArchiveInboxItemCommand>
{
    public ArchiveInboxItemCommandValidator() => RuleFor(x => x.InboxItemId).NotEmpty();
}

public sealed class ArchiveInboxItemCommandHandler : IRequestHandler<ArchiveInboxItemCommand, Result>
{
    private readonly INotificationService _service;
    public ArchiveInboxItemCommandHandler(INotificationService service) => _service = service;
    public Task<Result> Handle(ArchiveInboxItemCommand request, CancellationToken ct) =>
        _service.ArchiveInboxItemAsync(request.InboxItemId, ct);
}

public sealed record SnoozeInboxItemCommand(Guid InboxItemId, DateTimeOffset SnoozedUntil) : IRequest<Result>;

public sealed class SnoozeInboxItemCommandValidator : AbstractValidator<SnoozeInboxItemCommand>
{
    public SnoozeInboxItemCommandValidator()
    {
        RuleFor(x => x.InboxItemId).NotEmpty();
        RuleFor(x => x.SnoozedUntil).NotEmpty();
    }
}

public sealed class SnoozeInboxItemCommandHandler : IRequestHandler<SnoozeInboxItemCommand, Result>
{
    private readonly INotificationService _service;
    public SnoozeInboxItemCommandHandler(INotificationService service) => _service = service;
    public Task<Result> Handle(SnoozeInboxItemCommand request, CancellationToken ct) =>
        _service.SnoozeInboxItemAsync(request.InboxItemId, request.SnoozedUntil, ct);
}

public sealed record PinInboxItemCommand(Guid InboxItemId) : IRequest<Result>;

public sealed class PinInboxItemCommandValidator : AbstractValidator<PinInboxItemCommand>
{
    public PinInboxItemCommandValidator() => RuleFor(x => x.InboxItemId).NotEmpty();
}

public sealed class PinInboxItemCommandHandler : IRequestHandler<PinInboxItemCommand, Result>
{
    private readonly INotificationService _service;
    public PinInboxItemCommandHandler(INotificationService service) => _service = service;
    public Task<Result> Handle(PinInboxItemCommand request, CancellationToken ct) =>
        _service.PinInboxItemAsync(request.InboxItemId, ct);
}

public sealed record UnpinInboxItemCommand(Guid InboxItemId) : IRequest<Result>;

public sealed class UnpinInboxItemCommandValidator : AbstractValidator<UnpinInboxItemCommand>
{
    public UnpinInboxItemCommandValidator() => RuleFor(x => x.InboxItemId).NotEmpty();
}

public sealed class UnpinInboxItemCommandHandler : IRequestHandler<UnpinInboxItemCommand, Result>
{
    private readonly INotificationService _service;
    public UnpinInboxItemCommandHandler(INotificationService service) => _service = service;
    public Task<Result> Handle(UnpinInboxItemCommand request, CancellationToken ct) =>
        _service.UnpinInboxItemAsync(request.InboxItemId, ct);
}

public sealed record DeleteInboxItemCommand(Guid InboxItemId) : IRequest<Result>;

public sealed class DeleteInboxItemCommandValidator : AbstractValidator<DeleteInboxItemCommand>
{
    public DeleteInboxItemCommandValidator() => RuleFor(x => x.InboxItemId).NotEmpty();
}

public sealed class DeleteInboxItemCommandHandler : IRequestHandler<DeleteInboxItemCommand, Result>
{
    private readonly INotificationService _service;
    public DeleteInboxItemCommandHandler(INotificationService service) => _service = service;
    public Task<Result> Handle(DeleteInboxItemCommand request, CancellationToken ct) =>
        _service.DeleteInboxItemAsync(request.InboxItemId, ct);
}

// Preferences

public sealed record UpdateNotificationUserPreferenceCommand(UpdateNotificationUserPreferenceRequest Request) : IRequest<Result>;

public sealed class UpdateNotificationUserPreferenceCommandValidator : AbstractValidator<UpdateNotificationUserPreferenceCommand>
{
    public UpdateNotificationUserPreferenceCommandValidator()
    {
        RuleFor(x => x.Request.EnabledChannels).NotEmpty();
    }
}

public sealed class UpdateNotificationUserPreferenceCommandHandler : IRequestHandler<UpdateNotificationUserPreferenceCommand, Result>
{
    private readonly INotificationService _service;
    public UpdateNotificationUserPreferenceCommandHandler(INotificationService service) => _service = service;
    public Task<Result> Handle(UpdateNotificationUserPreferenceCommand request, CancellationToken ct) =>
        _service.UpdateMyPreferencesAsync(request.Request, ct);
}

// Deliveries

public sealed record RetryNotificationDeliveryCommand(Guid DeliveryId) : IRequest<Result>;

public sealed class RetryNotificationDeliveryCommandValidator : AbstractValidator<RetryNotificationDeliveryCommand>
{
    public RetryNotificationDeliveryCommandValidator() => RuleFor(x => x.DeliveryId).NotEmpty();
}

public sealed class RetryNotificationDeliveryCommandHandler : IRequestHandler<RetryNotificationDeliveryCommand, Result>
{
    private readonly INotificationService _service;
    public RetryNotificationDeliveryCommandHandler(INotificationService service) => _service = service;
    public Task<Result> Handle(RetryNotificationDeliveryCommand request, CancellationToken ct) =>
        _service.RetryDeliveryAsync(request.DeliveryId, ct);
}

// Templates

public sealed record CreateNotificationTemplateCommand(CreateNotificationTemplateRequest Request) : IRequest<Result<Guid>>;

public sealed class CreateNotificationTemplateCommandValidator : AbstractValidator<CreateNotificationTemplateCommand>
{
    public CreateNotificationTemplateCommandValidator()
    {
        RuleFor(x => x.Request.Code).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.Subject).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Request.Body).NotEmpty();
    }
}

public sealed class CreateNotificationTemplateCommandHandler : IRequestHandler<CreateNotificationTemplateCommand, Result<Guid>>
{
    private readonly INotificationService _service;
    public CreateNotificationTemplateCommandHandler(INotificationService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateNotificationTemplateCommand request, CancellationToken ct) =>
        _service.CreateTemplateAsync(request.Request, ct);
}

public sealed record UpdateNotificationTemplateCommand(Guid TemplateId, UpdateNotificationTemplateRequest Request) : IRequest<Result>;

public sealed class UpdateNotificationTemplateCommandValidator : AbstractValidator<UpdateNotificationTemplateCommand>
{
    public UpdateNotificationTemplateCommandValidator()
    {
        RuleFor(x => x.TemplateId).NotEmpty();
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.Subject).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Request.Body).NotEmpty();
    }
}

public sealed class UpdateNotificationTemplateCommandHandler : IRequestHandler<UpdateNotificationTemplateCommand, Result>
{
    private readonly INotificationService _service;
    public UpdateNotificationTemplateCommandHandler(INotificationService service) => _service = service;
    public Task<Result> Handle(UpdateNotificationTemplateCommand request, CancellationToken ct) =>
        _service.UpdateTemplateAsync(request.TemplateId, request.Request, ct);
}

public sealed record DeleteNotificationTemplateCommand(Guid TemplateId) : IRequest<Result>;

public sealed class DeleteNotificationTemplateCommandValidator : AbstractValidator<DeleteNotificationTemplateCommand>
{
    public DeleteNotificationTemplateCommandValidator() => RuleFor(x => x.TemplateId).NotEmpty();
}

public sealed class DeleteNotificationTemplateCommandHandler : IRequestHandler<DeleteNotificationTemplateCommand, Result>
{
    private readonly INotificationService _service;
    public DeleteNotificationTemplateCommandHandler(INotificationService service) => _service = service;
    public Task<Result> Handle(DeleteNotificationTemplateCommand request, CancellationToken ct) =>
        _service.DeleteTemplateAsync(request.TemplateId, ct);
}
