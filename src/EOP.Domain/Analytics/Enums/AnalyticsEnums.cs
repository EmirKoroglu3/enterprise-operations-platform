namespace EOP.Domain.Analytics.Enums;

public enum AnalyticsChartType
{
    Line = 0,
    Bar = 1,
    Area = 2,
    Pie = 3,
    Donut = 4,
    StackedBar = 5,
    HeatMap = 6,
    Timeline = 7,
    CalendarHeatmap = 8
}

public enum AnalyticsExportFormat
{
    Pdf = 0,
    Excel = 1,
    Csv = 2
}

public enum AnalyticsReportType
{
    Meeting = 0,
    Decision = 1,
    Task = 2,
    Workflow = 3,
    Department = 4,
    User = 5,
    Audit = 6,
    Notification = 7,
    Microsoft = 8
}

public enum AnalyticsScheduleFrequency
{
    Daily = 0,
    Weekly = 1,
    Monthly = 2
}

public enum AnalyticsKpiPeriod
{
    Monthly = 0,
    Quarterly = 1,
    Yearly = 2
}

public enum AnalyticsDashboardType
{
    Executive = 0,
    Personal = 1,
    Department = 2,
    Custom = 3
}
