namespace EOP.Domain.Meetings.Enums;

public enum MeetingStatus
{
    Draft = 0,
    Published = 1,
    Cancelled = 2,
    Completed = 3,
    Rescheduled = 4
}

public enum MeetingPriority
{
    Low = 0,
    Medium = 1,
    High = 2,
    Critical = 3
}

public enum MeetingFormat
{
    Physical = 0,
    Online = 1,
    Hybrid = 2
}

public enum MeetingScope
{
    Internal = 0,
    External = 1
}

public enum ParticipantRole
{
    Organizer = 0,
    Coordinator = 1,
    Reporter = 2,
    Participant = 3,
    Guest = 4
}

public enum AttendanceRequirement
{
    Required = 0,
    Optional = 1
}

public enum ParticipantSource
{
    User = 0,
    Department = 1,
    Role = 2,
    External = 3
}

public enum InvitationStatus
{
    Pending = 0,
    Accepted = 1,
    Rejected = 2,
    Tentative = 3
}

public enum RecurrenceFrequency
{
    None = 0,
    Daily = 1,
    Weekly = 2,
    Monthly = 3,
    Yearly = 4
}

public enum MeetingDocumentType
{
    Attachment = 0,
    Reference = 1,
    PreRead = 2
}

public enum CalendarScope
{
    Personal = 0,
    Department = 1,
    Company = 2
}

public enum CalendarView
{
    Month = 0,
    Week = 1,
    Day = 2
}
