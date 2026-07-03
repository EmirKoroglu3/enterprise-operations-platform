namespace EOP.Domain.Microsoft.Enums;

public enum MicrosoftAuthFlowType
{
    AuthorizationCode = 0,
    ClientCredentials = 1
}

public enum MicrosoftConnectionStatus
{
    Disconnected = 0,
    Connected = 1,
    Expired = 2,
    Error = 3
}

public enum MicrosoftProviderKind
{
    Graph = 0,
    Teams = 1,
    Outlook = 2,
    Exchange = 3,
    SharePoint = 4,
    OneDrive = 5
}

public enum MicrosoftSyncType
{
    Manual = 0,
    Scheduled = 1,
    Incremental = 2,
    Full = 3
}

public enum MicrosoftSyncStatus
{
    Pending = 0,
    Running = 1,
    Completed = 2,
    Failed = 3,
    Cancelled = 4
}

public enum MicrosoftApiCallStatus
{
    Success = 0,
    Failed = 1,
    RateLimited = 2
}

public enum MicrosoftMailQueueStatus
{
    Pending = 0,
    Sending = 1,
    Sent = 2,
    Failed = 3
}

public enum MicrosoftProviderHealthStatus
{
    Unknown = 0,
    Healthy = 1,
    Degraded = 2,
    Unhealthy = 3
}
