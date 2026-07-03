namespace EOP.BuildingBlocks.Search;

public enum SearchEntityType
{
    Meeting = 0,
    AgendaItem = 1,
    MeetingMinutes = 2,
    Discussion = 3,
    Decision = 4,
    Task = 5,
    Workflow = 6,
    Notification = 7,
    Document = 8,
    User = 9,
    Department = 10,
    Company = 11,
    Branch = 12,
    Team = 13,
    AuditLog = 14,
    Microsoft365 = 15
}

public enum SearchProviderKind
{
    PostgreSql = 0,
    ElasticSearch = 1,
    AzureAiSearch = 2,
    OpenSearch = 3,
    Meilisearch = 4
}

public enum SearchSortBy
{
    Relevance = 0,
    DateDesc = 1,
    DateAsc = 2,
    Title = 3
}
