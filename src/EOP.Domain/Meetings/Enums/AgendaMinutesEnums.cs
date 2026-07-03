namespace EOP.Domain.Meetings.Enums;

public enum AgendaItemStatus
{
    Draft = 0,
    Ready = 1,
    InProgress = 2,
    Completed = 3,
    Skipped = 4,
    Cancelled = 5
}

public enum AgendaTemplateStatus
{
    Active = 0,
    Inactive = 1
}

public enum MinutesStatus
{
    Draft = 0,
    Published = 1
}

public enum DiscussionStatus
{
    Open = 0,
    InProgress = 1,
    Resolved = 2,
    Deferred = 3
}

public enum MeetingSessionStatus
{
    NotStarted = 0,
    InProgress = 1,
    Paused = 2,
    Finished = 3
}

public enum TimelineEventType
{
    MeetingStarted = 0,
    AgendaStarted = 1,
    AgendaFinished = 2,
    DiscussionCreated = 3,
    MinutesUpdated = 4,
    ParticipantJoined = 5,
    ParticipantLeft = 6,
    MeetingPaused = 7,
    MeetingResumed = 8,
    MeetingFinished = 9
}

public enum AttachmentKind
{
    File = 0,
    Image = 1,
    Link = 2,
    ExternalReference = 3
}

public enum PendingDecisionStatus
{
    Draft = 0,
    Pending = 1
}

public enum PendingActionItemStatus
{
    Draft = 0,
    Pending = 1
}
