using EOP.Application.BackgroundJobs.Models;
using EOP.Application.Decisions.Models;
using EOP.Application.Documents.Models;
using EOP.Application.Microsoft.Models;
using EOP.Application.Notifications.Models;
using EOP.Application.Tasks.Models;
using EOP.Application.Workflows.Models;
using EOP.Domain.Analytics.Enums;

namespace EOP.Application.Analytics.Models;

// Filters

public sealed record AnalyticsGlobalFilter(
    DateTimeOffset? From = null,
    DateTimeOffset? To = null,
    Guid? DepartmentId = null,
    Guid? CompanyId = null,
    Guid? BranchId = null,
    Guid? TeamId = null,
    Guid? UserId = null,
    string? MeetingType = null,
    string? DecisionStatus = null,
    string? TaskStatus = null,
    string? WorkflowStatus = null);

// Chart primitives

public sealed record AnalyticsChartSeriesDto(
    string Name,
    AnalyticsChartType ChartType,
    IReadOnlyList<AnalyticsDataPointDto> Points);

public sealed record AnalyticsDataPointDto(string Label, decimal Value, DateTimeOffset? Timestamp = null);

public sealed record AnalyticsKpiDto(
    string Code,
    string Name,
    decimal CurrentValue,
    decimal? TargetValue,
    decimal? TrendPercent,
    AnalyticsKpiPeriod Period,
    bool IsOnTarget);

// Meeting analytics (read-only aggregate)

public sealed record MeetingAnalyticsDto(
    int TotalMeetings,
    int CompletedMeetings,
    int CancelledMeetings,
    double AverageDurationMinutes,
    IReadOnlyList<AnalyticsDataPointDto> MeetingTrends);

// Identity analytics

public sealed record IdentityAnalyticsDto(
    int ActiveUsers,
    int DailyLogins,
    IReadOnlyList<AnalyticsDataPointDto> LoginTrend);

// Executive

public sealed record ExecutiveDashboardDto(
    MeetingAnalyticsDto Meetings,
    DecisionDashboardDto Decisions,
    TaskDashboardDto Tasks,
    WorkflowDashboardDto Workflows,
    NotificationDashboardDto Notifications,
    DocumentDashboardDto Documents,
    BackgroundJobDashboardDto Jobs,
    MicrosoftDashboardDto Microsoft,
    IdentityAnalyticsDto Identity,
    IReadOnlyList<AnalyticsKpiDto> Kpis,
    IReadOnlyList<AnalyticsChartSeriesDto> Charts,
    DateTimeOffset GeneratedAt);

// Personal

public sealed record PersonalDashboardDto(
    IReadOnlyList<PersonalMeetingItemDto> MyMeetings,
    IReadOnlyList<TaskListItemDto> MyTasks,
    IReadOnlyList<DecisionListItemDto> MyDecisions,
    int PendingApprovals,
    int UnreadNotifications,
    IReadOnlyList<DocumentRecentAccessDto> RecentDocuments,
    IReadOnlyList<PersonalMeetingItemDto> UpcomingMeetings,
    TaskPersonalWorkloadDto Workload,
    DateTimeOffset GeneratedAt);

public sealed record PersonalMeetingItemDto(
    Guid Id, string Title, DateTimeOffset StartAt, DateTimeOffset EndAt, string Status);

// Department

public sealed record DepartmentDashboardDto(
    Guid? DepartmentId,
    string? DepartmentName,
    TaskDashboardDto Tasks,
    DecisionDashboardDto Decisions,
    MeetingAnalyticsDto Meetings,
    int PendingApprovals,
    IReadOnlyList<AnalyticsKpiDto> Kpis,
    DateTimeOffset GeneratedAt);

// Widget framework

public sealed record AnalyticsWidgetCatalogItemDto(
    string WidgetType,
    string Title,
    string Category,
    string Description,
    AnalyticsChartType? DefaultChartType,
    IReadOnlyList<string> RequiredPermissions);

public sealed record AnalyticsWidgetLayoutDto(
    Guid WidgetId,
    string WidgetType,
    string Title,
    string ConfigurationJson,
    int DisplayOrder,
    bool IsPinned,
    bool IsHidden,
    int Width,
    int Height,
    int LayoutX,
    int LayoutY);

public sealed record SaveAnalyticsLayoutRequest(
    Guid DashboardId,
    string LayoutJson,
    IReadOnlyList<UpdateWidgetLayoutItem> Widgets);

public sealed record UpdateWidgetLayoutItem(
    Guid? WidgetId,
    string WidgetType,
    string Title,
    string ConfigurationJson,
    int DisplayOrder,
    bool IsPinned,
    bool IsHidden,
    int Width,
    int Height,
    int LayoutX,
    int LayoutY);

// Reports & export

public sealed record AnalyticsExportRequest(
    AnalyticsReportType ReportType,
    AnalyticsExportFormat Format,
    AnalyticsGlobalFilter? Filter = null);

public sealed record AnalyticsExportResultDto(
    byte[] Content,
    string FileName,
    string ContentType);

public sealed record CreateScheduledReportRequest(
    string Name,
    AnalyticsReportType ReportType,
    AnalyticsExportFormat Format,
    AnalyticsScheduleFrequency Frequency,
    string? FilterJson = null,
    Guid? RecipientUserId = null);

public sealed record ScheduledReportDto(
    Guid Id,
    string Name,
    AnalyticsReportType ReportType,
    AnalyticsExportFormat Format,
    AnalyticsScheduleFrequency Frequency,
    bool IsActive,
    DateTimeOffset? LastRunAt,
    DateTimeOffset CreatedAt);

// Search

public sealed record AnalyticsSearchResultDto(
    IReadOnlyList<AnalyticsSearchHitDto> Dashboards,
    IReadOnlyList<AnalyticsSearchHitDto> Widgets,
    IReadOnlyList<AnalyticsSearchHitDto> Reports);

public sealed record AnalyticsSearchHitDto(string Id, string Title, string Category, string? Url);

// Real-time

public sealed record AnalyticsLiveUpdateDto(
    string WidgetType,
    string MetricKey,
    decimal Value,
    DateTimeOffset Timestamp);
