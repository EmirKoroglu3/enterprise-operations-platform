namespace EOP.Domain.Notifications.Enums;

public enum NotificationPriority
{
    Low = 0,
    Normal = 1,
    High = 2,
    Critical = 3
}

public enum NotificationStatus
{
    Draft = 0,
    Pending = 1,
    Scheduled = 2,
    Delivering = 3,
    Delivered = 4,
    PartiallyDelivered = 5,
    Failed = 6,
    Cancelled = 7
}

public enum NotificationChannelType
{
    InApp = 0,
    Email = 1,
    SignalR = 2,
    Teams = 3,
    Sms = 4,
    Push = 5,
    Webhook = 6
}

public enum NotificationDeliveryStatus
{
    Pending = 0,
    Queued = 1,
    Sending = 2,
    Delivered = 3,
    Failed = 4,
    Skipped = 5,
    Retrying = 6
}

public enum NotificationDeliveryMode
{
    Instant = 0,
    Digest = 1,
    Scheduled = 2
}

public enum NotificationInboxState
{
    Unread = 0,
    Read = 1,
    Archived = 2,
    Snoozed = 3
}

public enum NotificationSourceModule
{
    System = 0,
    Meetings = 1,
    Agenda = 2,
    Minutes = 3,
    Decisions = 4,
    Tasks = 5,
    Workflows = 6,
    BackgroundJobs = 7,
    Administration = 8
}

public enum NotificationTriggerEventType
{
    Created = 0,
    Updated = 1,
    Assigned = 2,
    Reminder = 3,
    Escalation = 4,
    ApprovalRequired = 5,
    Approved = 6,
    Rejected = 7,
    Completed = 8,
    Failed = 9,
    Overdue = 10,
    Custom = 99
}
