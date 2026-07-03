namespace EOP.Domain.BackgroundJobs.Enums;

public enum BackgroundJobDefinitionStatus
{
    Draft = 0,
    Active = 1,
    Inactive = 2,
    Archived = 3
}

public enum BackgroundJobScheduleType
{
    OneTime = 0,
    Delayed = 1,
    Recurring = 2,
    Cron = 3
}

public enum BackgroundJobExecutionState
{
    Pending = 0,
    Queued = 1,
    Running = 2,
    Succeeded = 3,
    Failed = 4,
    Cancelled = 5,
    Retrying = 6,
    DeadLettered = 7
}

public enum BackgroundJobRetryBackoffType
{
    Fixed = 0,
    Linear = 1,
    Exponential = 2
}

public enum BackgroundJobSourceType
{
    Manual = 0,
    Workflow = 1,
    System = 2,
    Scheduled = 3
}

public enum BackgroundJobPriority
{
    Low = 0,
    Normal = 1,
    High = 2,
    Critical = 3
}
