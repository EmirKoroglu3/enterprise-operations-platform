using EOP.Application.Administration.NotificationTemplates.Models;
using EOP.Domain.Administration.Enums;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;
using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;

namespace EOP.Application.Administration.NotificationTemplates.Queries;

public sealed record GetNotificationTemplatesQuery(int PageNumber, int PageSize, NotificationTemplateType? Type, string? Search) : IRequest<Result<PaginatedList<NotificationTemplateListItemDto>>>;

public sealed class GetNotificationTemplatesQueryValidator : AbstractValidator<GetNotificationTemplatesQuery>
{
    public GetNotificationTemplatesQueryValidator()
    {
        RuleFor(q => q.PageNumber).GreaterThan(0); RuleFor(q => q.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetNotificationTemplatesQueryHandler : IRequestHandler<GetNotificationTemplatesQuery, Result<PaginatedList<NotificationTemplateListItemDto>>>
{
    private readonly INotificationTemplateService _service;
    public GetNotificationTemplatesQueryHandler(INotificationTemplateService service) => _service = service;
    public Task<Result<PaginatedList<NotificationTemplateListItemDto>>> Handle(GetNotificationTemplatesQuery request, CancellationToken ct) =>
        _service.GetTemplatesAsync(new PaginationRequest(request.PageNumber, request.PageSize), request.Type, request.Search, ct);
}
