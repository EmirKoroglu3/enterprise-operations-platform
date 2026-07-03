using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Application.Notifications.Models;
using EOP.SharedKernel.Results;

namespace EOP.Application.Notifications;

public interface INotificationService
{
    // Types
    Task<Result<PaginatedList<NotificationTypeListItemDto>>> SearchTypesAsync(
        PaginationRequest pagination,
        string? keywords = null,
        CancellationToken ct = default);

    Task<Result<NotificationTypeDetailDto>> GetTypeByIdAsync(Guid typeId, CancellationToken ct = default);

    Task<Result<Guid>> CreateTypeAsync(CreateNotificationTypeRequest request, CancellationToken ct = default);

    Task<Result> UpdateTypeAsync(Guid typeId, UpdateNotificationTypeRequest request, CancellationToken ct = default);

    Task<Result> DeleteTypeAsync(Guid typeId, CancellationToken ct = default);

    // Categories
    Task<Result<PaginatedList<NotificationCategoryListItemDto>>> SearchCategoriesAsync(
        PaginationRequest pagination,
        string? keywords = null,
        CancellationToken ct = default);

    Task<Result<NotificationCategoryDetailDto>> GetCategoryByIdAsync(Guid categoryId, CancellationToken ct = default);

    Task<Result<Guid>> CreateCategoryAsync(CreateNotificationCategoryRequest request, CancellationToken ct = default);

    Task<Result> UpdateCategoryAsync(Guid categoryId, UpdateNotificationCategoryRequest request, CancellationToken ct = default);

    Task<Result> DeleteCategoryAsync(Guid categoryId, CancellationToken ct = default);

    // Notifications
    Task<Result<PaginatedList<NotificationListItemDto>>> SearchNotificationsAsync(
        PaginationRequest pagination,
        NotificationSearchFilter filter,
        CancellationToken ct = default);

    Task<Result<NotificationDetailDto>> GetNotificationByIdAsync(Guid notificationId, CancellationToken ct = default);

    Task<Result<Guid>> CreateNotificationAsync(CreateNotificationRequest request, CancellationToken ct = default);

    Task<Result> UpdateNotificationAsync(Guid notificationId, UpdateNotificationRequest request, CancellationToken ct = default);

    Task<Result> DeleteNotificationAsync(Guid notificationId, CancellationToken ct = default);

    Task<Result<Guid>> DispatchNotificationAsync(DispatchNotificationRequest request, CancellationToken ct = default);

    // Inbox
    Task<Result<PaginatedList<NotificationInboxItemDto>>> SearchInboxAsync(
        PaginationRequest pagination,
        NotificationInboxSearchFilter filter,
        CancellationToken ct = default);

    Task<Result<NotificationInboxItemDto>> GetInboxItemByIdAsync(Guid inboxItemId, CancellationToken ct = default);

    Task<Result> MarkInboxReadAsync(Guid inboxItemId, CancellationToken ct = default);

    Task<Result> MarkInboxUnreadAsync(Guid inboxItemId, CancellationToken ct = default);

    Task<Result> ArchiveInboxItemAsync(Guid inboxItemId, CancellationToken ct = default);

    Task<Result> SnoozeInboxItemAsync(Guid inboxItemId, DateTimeOffset snoozedUntil, CancellationToken ct = default);

    Task<Result> PinInboxItemAsync(Guid inboxItemId, CancellationToken ct = default);

    Task<Result> UnpinInboxItemAsync(Guid inboxItemId, CancellationToken ct = default);

    Task<Result> DeleteInboxItemAsync(Guid inboxItemId, CancellationToken ct = default);

    Task<Result<int>> GetUnreadCountAsync(CancellationToken ct = default);

    // Preferences
    Task<Result<NotificationUserPreferenceDto>> GetMyPreferencesAsync(CancellationToken ct = default);

    Task<Result> UpdateMyPreferencesAsync(UpdateNotificationUserPreferenceRequest request, CancellationToken ct = default);

    // Deliveries
    Task<Result<PaginatedList<NotificationDeliveryListItemDto>>> SearchDeliveriesAsync(
        PaginationRequest pagination,
        NotificationDeliverySearchFilter filter,
        CancellationToken ct = default);

    Task<Result> RetryDeliveryAsync(Guid deliveryId, CancellationToken ct = default);

    // Dashboard
    Task<Result<NotificationDashboardDto>> GetDashboardAsync(CancellationToken ct = default);

    // Templates
    Task<Result<IReadOnlyList<NotificationTemplateListItemDto>>> GetTemplatesAsync(CancellationToken ct = default);

    Task<Result<NotificationTemplateDetailDto>> GetTemplateByIdAsync(Guid templateId, CancellationToken ct = default);

    Task<Result<Guid>> CreateTemplateAsync(CreateNotificationTemplateRequest request, CancellationToken ct = default);

    Task<Result> UpdateTemplateAsync(Guid templateId, UpdateNotificationTemplateRequest request, CancellationToken ct = default);

    Task<Result> DeleteTemplateAsync(Guid templateId, CancellationToken ct = default);

    // Delivery engine (internal / background job)
    Task<Result> ProcessDeliveryAsync(Guid deliveryId, CancellationToken ct = default);
}
