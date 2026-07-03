namespace EOP.Domain.Workflows.Enums;

public enum WorkflowLifecycleState
{
    Draft = 0,
    Published = 1,
    Archived = 2
}

public enum WorkflowRunStatus
{
    NotStarted = 0,
    Running = 1,
    Paused = 2,
    Cancelled = 3,
    Completed = 4,
    Failed = 5
}

public enum WorkflowNodeType
{
    Start = 0,
    End = 1,
    Approval = 2,
    Task = 3,
    Decision = 4,
    Notification = 5,
    Delay = 6,
    Condition = 7,
    ParallelBranch = 8,
    Merge = 9,
    Custom = 10
}

public enum WorkflowTemplateScope
{
    System = 0,
    Tenant = 1,
    Company = 2,
    Department = 3
}

public enum WorkflowSimulationStatus
{
    Pending = 0,
    Running = 1,
    Completed = 2,
    Cancelled = 3
}

public enum WorkflowEdgeType
{
    Default = 0,
    True = 1,
    False = 2,
    ConditionMatched = 3
}

public enum WorkflowApprovalMode
{
    Single = 0,
    Sequential = 1,
    Parallel = 2,
    Majority = 3,
    Unanimous = 4,
    Department = 5,
    RoleBased = 6,
    UserBased = 7
}

public enum WorkflowApprovalDecision
{
    Pending = 0,
    Approved = 1,
    Rejected = 2,
    AutoApproved = 3,
    AutoRejected = 4
}

public enum WorkflowConditionOperand
{
    TaskStatus = 0,
    DecisionStatus = 1,
    Priority = 2,
    Department = 3,
    BusinessUnit = 4,
    Date = 5,
    UserRole = 6,
    Permission = 7,
    CustomExpression = 8
}

public enum WorkflowConditionOperator
{
    Equals = 0,
    NotEquals = 1,
    GreaterThan = 2,
    GreaterThanOrEqual = 3,
    LessThan = 4,
    LessThanOrEqual = 5,
    Contains = 6,
    In = 7
}

public enum WorkflowEventType
{
    Started = 0,
    Resumed = 1,
    Paused = 2,
    Cancelled = 3,
    Completed = 4,
    Failed = 5,
    StepEntered = 6,
    StepExited = 7,
    Assigned = 8,
    Approved = 9,
    Rejected = 10,
    Escalated = 11,
    ReminderSent = 12,
    Timeout = 13,
    AutoApproval = 14,
    AutoReject = 15
}

public enum WorkflowAttachedObjectType
{
    Meeting = 0,
    AgendaItem = 1,
    MinutesSection = 2,
    Decision = 3,
    Task = 4,
    External = 5
}

