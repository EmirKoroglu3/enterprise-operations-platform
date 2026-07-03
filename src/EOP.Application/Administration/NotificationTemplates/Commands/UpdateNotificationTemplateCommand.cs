using EOP.Application.Administration.NotificationTemplates.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.NotificationTemplates.Commands;

public sealed record UpdateNotificationTemplateCommand(Guid TemplateId, string Name, string Subject, string Body, bool IsActive) : IRequest<Result>;

public sealed class UpdateNotificationTemplateCommandValidator : AbstractValidator<UpdateNotificationTemplateCommand>
{
    public UpdateNotificationTemplateCommandValidator()
    {
        RuleFor(c => c.TemplateId).NotEmpty(); RuleFor(c => c.Name).NotEmpty();
    }
}

public sealed class UpdateNotificationTemplateCommandHandler : IRequestHandler<UpdateNotificationTemplateCommand, Result>
{
    private readonly INotificationTemplateService _service;
    public UpdateNotificationTemplateCommandHandler(INotificationTemplateService service) => _service = service;
    public Task<Result> Handle(UpdateNotificationTemplateCommand request, CancellationToken ct) =>
        _service.UpdateTemplateAsync(request.TemplateId, new UpdateNotificationTemplateRequest(request.Name, request.Subject, request.Body, request.IsActive), ct);
}
