using EOP.BuildingBlocks.Notifications;
using EOP.Domain.Notifications.Enums;
using EOP.Infrastructure.Persistence;
using EOP.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Notifications.Senders;

internal sealed class InAppNotificationSender
{
    private static readonly Guid SystemActorId = Guid.Empty;

    private readonly ApplicationDbContext _dbContext;

    public InAppNotificationSender(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task SendAsync(
        Guid deliveryId,
        Guid tenantId,
        Guid userId,
        string title,
        string? summary,
        string? actionUrl,
        DateTimeOffset timestamp,
        CancellationToken ct)
    {
        TenantFilterContext.CurrentTenantId = tenantId;

        var delivery = await _dbContext.NotificationDeliveries
            .FirstOrDefaultAsync(d => d.TenantId == tenantId && d.Id == deliveryId, ct);

        if (delivery is null || delivery.Channel != NotificationChannelType.InApp)
        {
            return;
        }

        var inboxExists = await _dbContext.NotificationInboxItems
            .AnyAsync(i => i.TenantId == tenantId && i.NotificationId == delivery.NotificationId && i.UserId == userId, ct);

        if (!inboxExists)
        {
            var notification = await _dbContext.Notifications
                .FirstOrDefaultAsync(n => n.TenantId == tenantId && n.Id == delivery.NotificationId, ct);

            if (notification is not null)
            {
                var inboxItem = notification.AddInboxItem(userId, SystemActorId, timestamp);
                await _dbContext.NotificationInboxItems.AddAsync(inboxItem, ct);
            }
        }

        delivery.MarkDelivered(timestamp, SystemActorId);
    }
}
