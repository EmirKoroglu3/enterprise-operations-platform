namespace EOP.Domain.Documents.Enums;

public enum DocumentPermissionLevel
{
    View = 0,
    Download = 1,
    Edit = 2,
    Share = 3,
    Owner = 4
}

public enum DocumentRelatedModule
{
    System = 0,
    Meetings = 1,
    Agenda = 2,
    Minutes = 3,
    Decisions = 4,
    Tasks = 5,
    Workflows = 6,
    Notifications = 7,
    Administration = 8
}

public enum DocumentAuditAction
{
    Upload = 0,
    Download = 1,
    Edit = 2,
    Delete = 3,
    Restore = 4,
    Share = 5,
    VersionChange = 6,
    Checkout = 7,
    Checkin = 8,
    Lock = 9,
    Unlock = 10
}

public enum DocumentShareLinkStatus
{
    Active = 0,
    Expired = 1,
    Revoked = 2,
    Exhausted = 3
}

public enum DocumentPreviewType
{
    Pdf = 0,
    Image = 1,
    Office = 2,
    Unsupported = 99
}

public enum DocumentCheckoutState
{
    Available = 0,
    CheckedOut = 1,
    Locked = 2
}
