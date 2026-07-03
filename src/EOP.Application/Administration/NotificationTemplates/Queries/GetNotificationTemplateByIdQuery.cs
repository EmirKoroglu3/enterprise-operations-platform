using EOP.Application.Administration.NotificationTemplates.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.NotificationTemplates.Queries;

public sealed record GetNotificationTemplateByIdQuery(Guid TemplateId) : IRequest<Result<NotificationTemplateDetailDto>>;

public sealed class GetNotificationTemplateByIdQueryValidator : AbstractValidator<GetNotificationTemplateByIdQuery>
{
    public GetNotificationTemplateByIdQueryValidator()
    {
        RuleFor(q => q.TemplateId).NotEmpty();
    }
}

public sealed class GetNotificationTemplateByIdQueryHandler : IRequestHandler<GetNotificationTemplateByIdQuery, Result<NotificationTemplateDetailDto>>
{
    private readonly INotificationTemplateService _service;
    public GetNotificationTemplateByIdQueryHandler(INotificationTemplateService service) => _service = service;
    public Task<Result<NotificationTemplateDetailDto>> Handle(GetNotificationTemplateByIdQuery request, CancellationToken ct) =>
        _service.GetTemplateByIdAsync(request.TemplateId, ct);
}
