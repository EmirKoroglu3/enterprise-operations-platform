using EOP.Application.Administration.NotificationTemplates.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.NotificationTemplates.Commands;

public sealed record DeleteNotificationTemplateCommand(Guid TemplateId) : IRequest<Result>;

public sealed class DeleteNotificationTemplateCommandValidator : AbstractValidator<DeleteNotificationTemplateCommand>
{
    public DeleteNotificationTemplateCommandValidator()
    {
        RuleFor(c => c.TemplateId).NotEmpty();
    }
}

public sealed class DeleteNotificationTemplateCommandHandler : IRequestHandler<DeleteNotificationTemplateCommand, Result>
{
    private readonly INotificationTemplateService _service;
    public DeleteNotificationTemplateCommandHandler(INotificationTemplateService service) => _service = service;
    public Task<Result> Handle(DeleteNotificationTemplateCommand request, CancellationToken ct) =>
        _service.DeleteTemplateAsync(request.TemplateId, ct);
}
