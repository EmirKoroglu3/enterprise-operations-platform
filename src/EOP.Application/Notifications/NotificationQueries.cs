using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Application.Notifications.Models;
using EOP.Domain.Notifications.Enums;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Notifications;

// Types

public sealed record SearchNotificationTypesQuery(PaginationRequest Pagination, string? Keywords = null)
    : IRequest<Result<PaginatedList<NotificationTypeListItemDto>>>;

public sealed class SearchNotificationTypesQueryValidator : AbstractValidator<SearchNotificationTypesQuery>
{
    public SearchNotificationTypesQueryValidator() => RuleFor(x => x.Pagination).NotNull();
}

public sealed class SearchNotificationTypesQueryHandler
    : IRequestHandler<SearchNotificationTypesQuery, Result<PaginatedList<NotificationTypeListItemDto>>>
{
    private readonly INotificationService _service;
    public SearchNotificationTypesQueryHandler(INotificationService service) => _service = service;
    public Task<Result<PaginatedList<NotificationTypeListItemDto>>> Handle(SearchNotificationTypesQuery request, CancellationToken ct) =>
        _service.SearchTypesAsync(request.Pagination, request.Keywords, ct);
}

public sealed record GetNotificationTypeByIdQuery(Guid TypeId) : IRequest<Result<NotificationTypeDetailDto>>;

public sealed class GetNotificationTypeByIdQueryValidator : AbstractValidator<GetNotificationTypeByIdQuery>
{
    public GetNotificationTypeByIdQueryValidator() => RuleFor(x => x.TypeId).NotEmpty();
}

public sealed class GetNotificationTypeByIdQueryHandler : IRequestHandler<GetNotificationTypeByIdQuery, Result<NotificationTypeDetailDto>>
{
    private readonly INotificationService _service;
    public GetNotificationTypeByIdQueryHandler(INotificationService service) => _service = service;
    public Task<Result<NotificationTypeDetailDto>> Handle(GetNotificationTypeByIdQuery request, CancellationToken ct) =>
        _service.GetTypeByIdAsync(request.TypeId, ct);
}

// Categories

public sealed record SearchNotificationCategoriesQuery(PaginationRequest Pagination, string? Keywords = null)
    : IRequest<Result<PaginatedList<NotificationCategoryListItemDto>>>;

public sealed class SearchNotificationCategoriesQueryValidator : AbstractValidator<SearchNotificationCategoriesQuery>
{
    public SearchNotificationCategoriesQueryValidator() => RuleFor(x => x.Pagination).NotNull();
}

public sealed class SearchNotificationCategoriesQueryHandler
    : IRequestHandler<SearchNotificationCategoriesQuery, Result<PaginatedList<NotificationCategoryListItemDto>>>
{
    private readonly INotificationService _service;
    public SearchNotificationCategoriesQueryHandler(INotificationService service) => _service = service;
    public Task<Result<PaginatedList<NotificationCategoryListItemDto>>> Handle(SearchNotificationCategoriesQuery request, CancellationToken ct) =>
        _service.SearchCategoriesAsync(request.Pagination, request.Keywords, ct);
}

public sealed record GetNotificationCategoryByIdQuery(Guid CategoryId) : IRequest<Result<NotificationCategoryDetailDto>>;

public sealed class GetNotificationCategoryByIdQueryValidator : AbstractValidator<GetNotificationCategoryByIdQuery>
{
    public GetNotificationCategoryByIdQueryValidator() => RuleFor(x => x.CategoryId).NotEmpty();
}

public sealed class GetNotificationCategoryByIdQueryHandler
    : IRequestHandler<GetNotificationCategoryByIdQuery, Result<NotificationCategoryDetailDto>>
{
    private readonly INotificationService _service;
    public GetNotificationCategoryByIdQueryHandler(INotificationService service) => _service = service;
    public Task<Result<NotificationCategoryDetailDto>> Handle(GetNotificationCategoryByIdQuery request, CancellationToken ct) =>
        _service.GetCategoryByIdAsync(request.CategoryId, ct);
}

// Notifications

public sealed record SearchNotificationsQuery(PaginationRequest Pagination, NotificationSearchFilter Filter)
    : IRequest<Result<PaginatedList<NotificationListItemDto>>>;

public sealed class SearchNotificationsQueryValidator : AbstractValidator<SearchNotificationsQuery>
{
    public SearchNotificationsQueryValidator()
    {
        RuleFor(x => x.Pagination.PageNumber).GreaterThan(0);
        RuleFor(x => x.Pagination.PageSize).InclusiveBetween(1, 200);
    }
}

public sealed class SearchNotificationsQueryHandler
    : IRequestHandler<SearchNotificationsQuery, Result<PaginatedList<NotificationListItemDto>>>
{
    private readonly INotificationService _service;
    public SearchNotificationsQueryHandler(INotificationService service) => _service = service;
    public Task<Result<PaginatedList<NotificationListItemDto>>> Handle(SearchNotificationsQuery request, CancellationToken ct) =>
        _service.SearchNotificationsAsync(request.Pagination, request.Filter, ct);
}

public sealed record GetNotificationByIdQuery(Guid NotificationId) : IRequest<Result<NotificationDetailDto>>;

public sealed class GetNotificationByIdQueryValidator : AbstractValidator<GetNotificationByIdQuery>
{
    public GetNotificationByIdQueryValidator() => RuleFor(x => x.NotificationId).NotEmpty();
}

public sealed class GetNotificationByIdQueryHandler : IRequestHandler<GetNotificationByIdQuery, Result<NotificationDetailDto>>
{
    private readonly INotificationService _service;
    public GetNotificationByIdQueryHandler(INotificationService service) => _service = service;
    public Task<Result<NotificationDetailDto>> Handle(GetNotificationByIdQuery request, CancellationToken ct) =>
        _service.GetNotificationByIdAsync(request.NotificationId, ct);
}

// Inbox

public sealed record SearchNotificationInboxQuery(PaginationRequest Pagination, NotificationInboxSearchFilter Filter)
    : IRequest<Result<PaginatedList<NotificationInboxItemDto>>>;

public sealed class SearchNotificationInboxQueryValidator : AbstractValidator<SearchNotificationInboxQuery>
{
    public SearchNotificationInboxQueryValidator()
    {
        RuleFor(x => x.Pagination).NotNull();
        RuleFor(x => x.Filter).NotNull();
    }
}

public sealed class SearchNotificationInboxQueryHandler
    : IRequestHandler<SearchNotificationInboxQuery, Result<PaginatedList<NotificationInboxItemDto>>>
{
    private readonly INotificationService _service;
    public SearchNotificationInboxQueryHandler(INotificationService service) => _service = service;
    public Task<Result<PaginatedList<NotificationInboxItemDto>>> Handle(SearchNotificationInboxQuery request, CancellationToken ct) =>
        _service.SearchInboxAsync(request.Pagination, request.Filter, ct);
}

public sealed record GetNotificationInboxItemByIdQuery(Guid InboxItemId) : IRequest<Result<NotificationInboxItemDto>>;

public sealed class GetNotificationInboxItemByIdQueryValidator : AbstractValidator<GetNotificationInboxItemByIdQuery>
{
    public GetNotificationInboxItemByIdQueryValidator() => RuleFor(x => x.InboxItemId).NotEmpty();
}

public sealed class GetNotificationInboxItemByIdQueryHandler
    : IRequestHandler<GetNotificationInboxItemByIdQuery, Result<NotificationInboxItemDto>>
{
    private readonly INotificationService _service;
    public GetNotificationInboxItemByIdQueryHandler(INotificationService service) => _service = service;
    public Task<Result<NotificationInboxItemDto>> Handle(GetNotificationInboxItemByIdQuery request, CancellationToken ct) =>
        _service.GetInboxItemByIdAsync(request.InboxItemId, ct);
}

public sealed record GetNotificationUnreadCountQuery() : IRequest<Result<int>>;

public sealed class GetNotificationUnreadCountQueryHandler : IRequestHandler<GetNotificationUnreadCountQuery, Result<int>>
{
    private readonly INotificationService _service;
    public GetNotificationUnreadCountQueryHandler(INotificationService service) => _service = service;
    public Task<Result<int>> Handle(GetNotificationUnreadCountQuery request, CancellationToken ct) =>
        _service.GetUnreadCountAsync(ct);
}

// Preferences

public sealed record GetMyNotificationPreferencesQuery() : IRequest<Result<NotificationUserPreferenceDto>>;

public sealed class GetMyNotificationPreferencesQueryHandler
    : IRequestHandler<GetMyNotificationPreferencesQuery, Result<NotificationUserPreferenceDto>>
{
    private readonly INotificationService _service;
    public GetMyNotificationPreferencesQueryHandler(INotificationService service) => _service = service;
    public Task<Result<NotificationUserPreferenceDto>> Handle(GetMyNotificationPreferencesQuery request, CancellationToken ct) =>
        _service.GetMyPreferencesAsync(ct);
}

// Deliveries

public sealed record SearchNotificationDeliveriesQuery(PaginationRequest Pagination, NotificationDeliverySearchFilter Filter)
    : IRequest<Result<PaginatedList<NotificationDeliveryListItemDto>>>;

public sealed class SearchNotificationDeliveriesQueryValidator : AbstractValidator<SearchNotificationDeliveriesQuery>
{
    public SearchNotificationDeliveriesQueryValidator()
    {
        RuleFor(x => x.Pagination).NotNull();
        RuleFor(x => x.Filter).NotNull();
    }
}

public sealed class SearchNotificationDeliveriesQueryHandler
    : IRequestHandler<SearchNotificationDeliveriesQuery, Result<PaginatedList<NotificationDeliveryListItemDto>>>
{
    private readonly INotificationService _service;
    public SearchNotificationDeliveriesQueryHandler(INotificationService service) => _service = service;
    public Task<Result<PaginatedList<NotificationDeliveryListItemDto>>> Handle(SearchNotificationDeliveriesQuery request, CancellationToken ct) =>
        _service.SearchDeliveriesAsync(request.Pagination, request.Filter, ct);
}

// Dashboard

public sealed record GetNotificationDashboardQuery() : IRequest<Result<NotificationDashboardDto>>;

public sealed class GetNotificationDashboardQueryHandler : IRequestHandler<GetNotificationDashboardQuery, Result<NotificationDashboardDto>>
{
    private readonly INotificationService _service;
    public GetNotificationDashboardQueryHandler(INotificationService service) => _service = service;
    public Task<Result<NotificationDashboardDto>> Handle(GetNotificationDashboardQuery request, CancellationToken ct) =>
        _service.GetDashboardAsync(ct);
}

// Templates

public sealed record GetNotificationTemplatesQuery() : IRequest<Result<IReadOnlyList<NotificationTemplateListItemDto>>>;

public sealed class GetNotificationTemplatesQueryHandler
    : IRequestHandler<GetNotificationTemplatesQuery, Result<IReadOnlyList<NotificationTemplateListItemDto>>>
{
    private readonly INotificationService _service;
    public GetNotificationTemplatesQueryHandler(INotificationService service) => _service = service;
    public Task<Result<IReadOnlyList<NotificationTemplateListItemDto>>> Handle(GetNotificationTemplatesQuery request, CancellationToken ct) =>
        _service.GetTemplatesAsync(ct);
}

public sealed record GetNotificationTemplateByIdQuery(Guid TemplateId) : IRequest<Result<NotificationTemplateDetailDto>>;

public sealed class GetNotificationTemplateByIdQueryValidator : AbstractValidator<GetNotificationTemplateByIdQuery>
{
    public GetNotificationTemplateByIdQueryValidator() => RuleFor(x => x.TemplateId).NotEmpty();
}

public sealed class GetNotificationTemplateByIdQueryHandler
    : IRequestHandler<GetNotificationTemplateByIdQuery, Result<NotificationTemplateDetailDto>>
{
    private readonly INotificationService _service;
    public GetNotificationTemplateByIdQueryHandler(INotificationService service) => _service = service;
    public Task<Result<NotificationTemplateDetailDto>> Handle(GetNotificationTemplateByIdQuery request, CancellationToken ct) =>
        _service.GetTemplateByIdAsync(request.TemplateId, ct);
}
