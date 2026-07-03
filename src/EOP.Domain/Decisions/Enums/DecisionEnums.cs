namespace EOP.Domain.Decisions.Enums;

public enum DecisionStatus
{
    Draft = 0,
    Proposed = 1,
    Approved = 2,
    Rejected = 3,
    Cancelled = 4,
    Archived = 5
}

public enum DecisionPriority
{
    Low = 0,
    Medium = 1,
    High = 2,
    Critical = 3
}

public enum DecisionApprovalMode
{
    Single = 0,
    MultiLevelSequential = 1,
    MultiLevelParallel = 2
}

public enum DecisionApprovalAction
{
    Proposed = 0,
    Approved = 1,
    Rejected = 2,
    Cancelled = 3,
    Archived = 4,
    Reviewed = 5,
    Updated = 6,
    Created = 7
}

