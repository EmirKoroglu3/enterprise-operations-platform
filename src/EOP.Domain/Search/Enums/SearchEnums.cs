namespace EOP.Domain.Search.Enums;

public enum SearchIndexHealth
{
    Healthy = 0,
    Degraded = 1,
    Rebuilding = 2,
    Failed = 3
}

public enum SearchIndexJobType
{
    Incremental = 0,
    FullRebuild = 1,
    Repair = 2,
    Cleanup = 3
}
