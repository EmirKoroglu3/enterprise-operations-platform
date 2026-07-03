namespace EOP.Domain.Tasks.Enums;

public enum WorkTaskStatus
{
    Draft = 0,
    Todo = 1,
    InProgress = 2,
    Blocked = 3,
    OnHold = 4,
    Done = 5,
    Cancelled = 6
}

public enum WorkTaskPriority
{
    Low = 0,
    Medium = 1,
    High = 2,
    Critical = 3
}

public enum WorkTaskSource
{
    Manual = 0,
    MeetingMinutes = 1,
    Decision = 2,
    PendingActionItem = 3
}

public enum WorkTaskAssigneeRole
{
    Assignee = 0,
    Responsible = 1,
    Watcher = 2,
    Follower = 3
}

public enum WorkTaskDependencyType
{
    Blocks = 0,
    BlockedBy = 1,
    Related = 2
}

public enum WorkTaskActivityType
{
    Created = 0,
    Updated = 1,
    Assigned = 2,
    StatusChanged = 3,
    Completed = 4,
    Reopened = 5,
    Deleted = 6,
    Commented = 7,
    AttachmentAdded = 8,
    ProgressUpdated = 9
}

public enum WorkTaskViewScope
{
    My = 0,
    Department = 1,
    Team = 2,
    Company = 3,
    Overdue = 4,
    Upcoming = 5
}

public enum SlaEscalationLevel
{
    None = 0,
    Warning = 1,
    Escalated = 2
}

public enum CalendarViewMode
{
    Day = 0,
    Week = 1,
    Month = 2,
    Timeline = 3
}
