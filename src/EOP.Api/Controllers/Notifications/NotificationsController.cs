using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Application.Notifications;
using EOP.Application.Notifications.Models;
using EOP.Domain.Notifications.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Notifications;

[ApiController]
[Authorize]
[Route("api/notifications")]
[Tags("Notifications")]
public sealed class NotificationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public NotificationsController(IMediator mediator) => _mediator = mediator;

    // Types

    [HttpGet("types")]
    [RequirePermission("notifications.read")]
    public async Task<IActionResult> SearchTypes(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? keywords = null,
        CancellationToken ct = default)
    {
        var pagination = new PaginationRequest(pageNumber, pageSize);
        return (await _mediator.Send(new SearchNotificationTypesQuery(pagination, keywords), ct)).ToActionResult();
    }

    [HttpGet("types/{typeId:guid}")]
    [RequirePermission("notifications.read")]
    public async Task<IActionResult> GetTypeById(Guid typeId, CancellationToken ct)
        => (await _mediator.Send(new GetNotificationTypeByIdQuery(typeId), ct)).ToActionResult();

    [HttpPost("types")]
    [RequirePermission("notifications.manage")]
    public async Task<IActionResult> CreateType([FromBody] CreateNotificationTypeRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateNotificationTypeCommand(body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPut("types/{typeId:guid}")]
    [RequirePermission("notifications.manage")]
    public async Task<IActionResult> UpdateType(Guid typeId, [FromBody] UpdateNotificationTypeRequest body, CancellationToken ct)
        => (await _mediator.Send(new UpdateNotificationTypeCommand(typeId, body), ct)).ToActionResult();

    [HttpDelete("types/{typeId:guid}")]
    [RequirePermission("notifications.manage")]
    public async Task<IActionResult> DeleteType(Guid typeId, CancellationToken ct)
        => (await _mediator.Send(new DeleteNotificationTypeCommand(typeId), ct)).ToActionResult();

    // Categories

    [HttpGet("categories")]
    [RequirePermission("notifications.read")]
    public async Task<IActionResult> SearchCategories(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? keywords = null,
        CancellationToken ct = default)
    {
        var pagination = new PaginationRequest(pageNumber, pageSize);
        return (await _mediator.Send(new SearchNotificationCategoriesQuery(pagination, keywords), ct)).ToActionResult();
    }

    [HttpGet("categories/{categoryId:guid}")]
    [RequirePermission("notifications.read")]
    public async Task<IActionResult> GetCategoryById(Guid categoryId, CancellationToken ct)
        => (await _mediator.Send(new GetNotificationCategoryByIdQuery(categoryId), ct)).ToActionResult();

    [HttpPost("categories")]
    [RequirePermission("notifications.manage")]
    public async Task<IActionResult> CreateCategory([FromBody] CreateNotificationCategoryRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateNotificationCategoryCommand(body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPut("categories/{categoryId:guid}")]
    [RequirePermission("notifications.manage")]
    public async Task<IActionResult> UpdateCategory(Guid categoryId, [FromBody] UpdateNotificationCategoryRequest body, CancellationToken ct)
        => (await _mediator.Send(new UpdateNotificationCategoryCommand(categoryId, body), ct)).ToActionResult();

    [HttpDelete("categories/{categoryId:guid}")]
    [RequirePermission("notifications.manage")]
    public async Task<IActionResult> DeleteCategory(Guid categoryId, CancellationToken ct)
        => (await _mediator.Send(new DeleteNotificationCategoryCommand(categoryId), ct)).ToActionResult();

    // Notifications

    [HttpGet]
    [RequirePermission("notifications.read")]
    public async Task<IActionResult> Search(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] NotificationStatus? status = null,
        [FromQuery] NotificationPriority? priority = null,
        [FromQuery] NotificationSourceModule? sourceModule = null,
        [FromQuery] Guid? typeId = null,
        [FromQuery] Guid? categoryId = null,
        [FromQuery] DateTimeOffset? from = null,
        [FromQuery] DateTimeOffset? to = null,
        [FromQuery] string? keywords = null,
        CancellationToken ct = default)
    {
        var pagination = new PaginationRequest(pageNumber, pageSize);
        var filter = new NotificationSearchFilter(status, priority, sourceModule, typeId, categoryId, from, to, keywords);
        return (await _mediator.Send(new SearchNotificationsQuery(pagination, filter), ct)).ToActionResult();
    }

    [HttpGet("{notificationId:guid}")]
    [RequirePermission("notifications.read")]
    public async Task<IActionResult> GetById(Guid notificationId, CancellationToken ct)
        => (await _mediator.Send(new GetNotificationByIdQuery(notificationId), ct)).ToActionResult();

    [HttpPost]
    [RequirePermission("notifications.manage")]
    public async Task<IActionResult> Create([FromBody] CreateNotificationRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateNotificationCommand(body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPut("{notificationId:guid}")]
    [RequirePermission("notifications.manage")]
    public async Task<IActionResult> Update(Guid notificationId, [FromBody] UpdateNotificationRequest body, CancellationToken ct)
        => (await _mediator.Send(new UpdateNotificationCommand(notificationId, body), ct)).ToActionResult();

    [HttpDelete("{notificationId:guid}")]
    [RequirePermission("notifications.manage")]
    public async Task<IActionResult> Delete(Guid notificationId, CancellationToken ct)
        => (await _mediator.Send(new DeleteNotificationCommand(notificationId), ct)).ToActionResult();

    [HttpPost("dispatch")]
    [RequirePermission("notifications.manage")]
    public async Task<IActionResult> Dispatch([FromBody] DispatchNotificationRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new DispatchNotificationCommand(body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    // Inbox

    [HttpGet("inbox")]
    [RequirePermission("notifications.read")]
    public async Task<IActionResult> SearchInbox(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] NotificationInboxState? inboxState = null,
        [FromQuery] bool? isPinned = null,
        [FromQuery] NotificationPriority? priority = null,
        [FromQuery] NotificationSourceModule? sourceModule = null,
        [FromQuery] bool includeSnoozed = false,
        [FromQuery] DateTimeOffset? from = null,
        [FromQuery] DateTimeOffset? to = null,
        [FromQuery] string? keywords = null,
        CancellationToken ct = default)
    {
        var pagination = new PaginationRequest(pageNumber, pageSize);
        var filter = new NotificationInboxSearchFilter(inboxState, isPinned, priority, sourceModule, includeSnoozed, from, to, keywords);
        return (await _mediator.Send(new SearchNotificationInboxQuery(pagination, filter), ct)).ToActionResult();
    }

    [HttpGet("inbox/{inboxItemId:guid}")]
    [RequirePermission("notifications.read")]
    public async Task<IActionResult> GetInboxItemById(Guid inboxItemId, CancellationToken ct)
        => (await _mediator.Send(new GetNotificationInboxItemByIdQuery(inboxItemId), ct)).ToActionResult();

    [HttpGet("inbox/unread-count")]
    [RequirePermission("notifications.read")]
    public async Task<IActionResult> GetUnreadCount(CancellationToken ct)
        => (await _mediator.Send(new GetNotificationUnreadCountQuery(), ct)).ToActionResult();

    [HttpPost("inbox/{inboxItemId:guid}/read")]
    [RequirePermission("notifications.read")]
    public async Task<IActionResult> MarkInboxRead(Guid inboxItemId, CancellationToken ct)
        => (await _mediator.Send(new MarkInboxReadCommand(inboxItemId), ct)).ToActionResult();

    [HttpPost("inbox/{inboxItemId:guid}/unread")]
    [RequirePermission("notifications.read")]
    public async Task<IActionResult> MarkInboxUnread(Guid inboxItemId, CancellationToken ct)
        => (await _mediator.Send(new MarkInboxUnreadCommand(inboxItemId), ct)).ToActionResult();

    [HttpPost("inbox/{inboxItemId:guid}/archive")]
    [RequirePermission("notifications.read")]
    public async Task<IActionResult> ArchiveInboxItem(Guid inboxItemId, CancellationToken ct)
        => (await _mediator.Send(new ArchiveInboxItemCommand(inboxItemId), ct)).ToActionResult();

    [HttpPost("inbox/{inboxItemId:guid}/snooze")]
    [RequirePermission("notifications.read")]
    public async Task<IActionResult> SnoozeInboxItem(Guid inboxItemId, [FromBody] SnoozeInboxRequest body, CancellationToken ct)
        => (await _mediator.Send(new SnoozeInboxItemCommand(inboxItemId, body.SnoozedUntil), ct)).ToActionResult();

    [HttpPost("inbox/{inboxItemId:guid}/pin")]
    [RequirePermission("notifications.read")]
    public async Task<IActionResult> PinInboxItem(Guid inboxItemId, CancellationToken ct)
        => (await _mediator.Send(new PinInboxItemCommand(inboxItemId), ct)).ToActionResult();

    [HttpPost("inbox/{inboxItemId:guid}/unpin")]
    [RequirePermission("notifications.read")]
    public async Task<IActionResult> UnpinInboxItem(Guid inboxItemId, CancellationToken ct)
        => (await _mediator.Send(new UnpinInboxItemCommand(inboxItemId), ct)).ToActionResult();

    [HttpDelete("inbox/{inboxItemId:guid}")]
    [RequirePermission("notifications.read")]
    public async Task<IActionResult> DeleteInboxItem(Guid inboxItemId, CancellationToken ct)
        => (await _mediator.Send(new DeleteInboxItemCommand(inboxItemId), ct)).ToActionResult();

    // Preferences

    [HttpGet("preferences/me")]
    [RequirePermission("notifications.preferences")]
    public async Task<IActionResult> GetMyPreferences(CancellationToken ct)
        => (await _mediator.Send(new GetMyNotificationPreferencesQuery(), ct)).ToActionResult();

    [HttpPut("preferences/me")]
    [RequirePermission("notifications.preferences")]
    public async Task<IActionResult> UpdateMyPreferences([FromBody] UpdateNotificationUserPreferenceRequest body, CancellationToken ct)
        => (await _mediator.Send(new UpdateNotificationUserPreferenceCommand(body), ct)).ToActionResult();

    // Deliveries

    [HttpGet("deliveries")]
    [RequirePermission("notifications.manage")]
    public async Task<IActionResult> SearchDeliveries(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] NotificationDeliveryStatus? status = null,
        [FromQuery] NotificationChannelType? channel = null,
        [FromQuery] Guid? userId = null,
        [FromQuery] Guid? notificationId = null,
        [FromQuery] DateTimeOffset? from = null,
        [FromQuery] DateTimeOffset? to = null,
        [FromQuery] string? keywords = null,
        CancellationToken ct = default)
    {
        var pagination = new PaginationRequest(pageNumber, pageSize);
        var filter = new NotificationDeliverySearchFilter(status, channel, userId, notificationId, from, to, keywords);
        return (await _mediator.Send(new SearchNotificationDeliveriesQuery(pagination, filter), ct)).ToActionResult();
    }

    [HttpPost("deliveries/{deliveryId:guid}/retry")]
    [RequirePermission("notifications.manage")]
    public async Task<IActionResult> RetryDelivery(Guid deliveryId, CancellationToken ct)
        => (await _mediator.Send(new RetryNotificationDeliveryCommand(deliveryId), ct)).ToActionResult();

    // Dashboard

    [HttpGet("dashboard")]
    [RequirePermission("notifications.read")]
    public async Task<IActionResult> GetDashboard(CancellationToken ct)
        => (await _mediator.Send(new GetNotificationDashboardQuery(), ct)).ToActionResult();

    // Templates

    [HttpGet("templates")]
    [RequirePermission("notifications.read")]
    public async Task<IActionResult> GetTemplates(CancellationToken ct)
        => (await _mediator.Send(new GetNotificationTemplatesQuery(), ct)).ToActionResult();

    [HttpGet("templates/{templateId:guid}")]
    [RequirePermission("notifications.read")]
    public async Task<IActionResult> GetTemplateById(Guid templateId, CancellationToken ct)
        => (await _mediator.Send(new GetNotificationTemplateByIdQuery(templateId), ct)).ToActionResult();

    [HttpPost("templates")]
    [RequirePermission("notifications.manage")]
    public async Task<IActionResult> CreateTemplate([FromBody] CreateNotificationTemplateRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateNotificationTemplateCommand(body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPut("templates/{templateId:guid}")]
    [RequirePermission("notifications.manage")]
    public async Task<IActionResult> UpdateTemplate(Guid templateId, [FromBody] UpdateNotificationTemplateRequest body, CancellationToken ct)
        => (await _mediator.Send(new UpdateNotificationTemplateCommand(templateId, body), ct)).ToActionResult();

    [HttpDelete("templates/{templateId:guid}")]
    [RequirePermission("notifications.manage")]
    public async Task<IActionResult> DeleteTemplate(Guid templateId, CancellationToken ct)
        => (await _mediator.Send(new DeleteNotificationTemplateCommand(templateId), ct)).ToActionResult();
}

public sealed record SnoozeInboxRequest(DateTimeOffset SnoozedUntil);
