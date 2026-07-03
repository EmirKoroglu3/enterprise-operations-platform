using EOP.Application.Administration.NotificationTemplates.Models;
using EOP.Domain.Administration.Enums;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.NotificationTemplates.Commands;

public sealed record CreateNotificationTemplateCommand(NotificationTemplateType TemplateType, string Code, string Name, string Subject, string Body) : IRequest<Result<Guid>>;

public sealed class CreateNotificationTemplateCommandValidator : AbstractValidator<CreateNotificationTemplateCommand>
{
    public CreateNotificationTemplateCommandValidator()
    {
        RuleFor(c => c.Code).NotEmpty(); RuleFor(c => c.Name).NotEmpty();
    }
}

public sealed class CreateNotificationTemplateCommandHandler : IRequestHandler<CreateNotificationTemplateCommand, Result<Guid>>
{
    private readonly INotificationTemplateService _service;
    public CreateNotificationTemplateCommandHandler(INotificationTemplateService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateNotificationTemplateCommand request, CancellationToken ct) =>
        _service.CreateTemplateAsync(new CreateNotificationTemplateRequest(request.TemplateType, request.Code, request.Name, request.Subject, request.Body), ct);
}
