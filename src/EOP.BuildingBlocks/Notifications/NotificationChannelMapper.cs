namespace EOP.BuildingBlocks.Notifications;

public interface IPushNotificationSender
{
    Task SendAsync(
        Guid userId,
        string title,
        string body,
        string? actionUrl = null,
        CancellationToken cancellationToken = default);
}

public static class NotificationChannelMapper
{
    public static string ToHandlerKey(NotificationChannel channel) => channel switch
    {
        NotificationChannel.InApp => BackgroundJobs.BackgroundJobHandlerKeys.Notification.InApp,
        NotificationChannel.Email => BackgroundJobs.BackgroundJobHandlerKeys.Notification.Email,
        NotificationChannel.SignalR => BackgroundJobs.BackgroundJobHandlerKeys.Notification.SignalR,
        NotificationChannel.Teams => BackgroundJobs.BackgroundJobHandlerKeys.Notification.Teams,
        NotificationChannel.Sms => BackgroundJobs.BackgroundJobHandlerKeys.Notification.Sms,
        NotificationChannel.Push => BackgroundJobs.BackgroundJobHandlerKeys.Notification.Push,
        NotificationChannel.Webhook => BackgroundJobs.BackgroundJobHandlerKeys.Notification.Webhook,
        _ => throw new ArgumentOutOfRangeException(nameof(channel), channel, null)
    };

    public static NotificationChannel FromChannelType(int channelType) => (NotificationChannel)channelType;
}
