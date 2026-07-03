using EOP.Domain.Analytics.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Analytics.Entities;

public class AnalyticsKpiDefinition : TenantEntity
{
    private AnalyticsKpiDefinition() { }

    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public decimal? TargetValue { get; private set; }
    public decimal? WarningThreshold { get; private set; }
    public decimal? CriticalThreshold { get; private set; }
    public AnalyticsKpiPeriod Period { get; private set; }
    public string DataSourceKey { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }

    public static AnalyticsKpiDefinition Create(
        Guid tenantId, string code, string name, string dataSourceKey,
        Guid createdById, DateTimeOffset createdAt,
        AnalyticsKpiPeriod period = AnalyticsKpiPeriod.Monthly,
        decimal? targetValue = null, string? description = null)
    {
        var e = new AnalyticsKpiDefinition
        {
            Id = Guid.NewGuid(),
            Code = code.Trim().ToLowerInvariant(),
            Name = name.Trim(),
            DataSourceKey = dataSourceKey.Trim(),
            Period = period,
            TargetValue = targetValue,
            Description = description?.Trim(),
            IsActive = true
        };
        e.AssignTenant(tenantId);
        e.MarkAsCreated(createdById, createdAt);
        return e;
    }

    public void Update(
        string name, decimal? targetValue, decimal? warningThreshold, decimal? criticalThreshold,
        bool isActive, Guid updatedById, DateTimeOffset updatedAt)
    {
        Name = name.Trim();
        TargetValue = targetValue;
        WarningThreshold = warningThreshold;
        CriticalThreshold = criticalThreshold;
        IsActive = isActive;
        MarkAsUpdated(updatedById, updatedAt);
    }
}

public class AnalyticsScheduledReport : TenantEntity
{
    private AnalyticsScheduledReport() { }

    public string Name { get; private set; } = string.Empty;
    public AnalyticsReportType ReportType { get; private set; }
    public AnalyticsExportFormat Format { get; private set; }
    public AnalyticsScheduleFrequency Frequency { get; private set; }
    public string? FilterJson { get; private set; }
    public string? CronExpression { get; private set; }
    public Guid? RecipientUserId { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset? LastRunAt { get; private set; }
    public Guid? BackgroundJobScheduleId { get; private set; }

    public static AnalyticsScheduledReport Create(
        Guid tenantId, string name, AnalyticsReportType reportType,
        AnalyticsExportFormat format, AnalyticsScheduleFrequency frequency,
        Guid createdById, DateTimeOffset createdAt,
        string? filterJson = null, Guid? recipientUserId = null)
    {
        var e = new AnalyticsScheduledReport
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            ReportType = reportType,
            Format = format,
            Frequency = frequency,
            FilterJson = filterJson,
            RecipientUserId = recipientUserId,
            IsActive = true
        };
        e.AssignTenant(tenantId);
        e.MarkAsCreated(createdById, createdAt);
        return e;
    }

    public void RecordRun(DateTimeOffset runAt) => LastRunAt = runAt;

    public void SetBackgroundJobSchedule(Guid scheduleId) => BackgroundJobScheduleId = scheduleId;

    public void SetCronExpression(string cron) => CronExpression = cron;

    public void Deactivate(Guid updatedById, DateTimeOffset updatedAt)
    {
        IsActive = false;
        MarkAsUpdated(updatedById, updatedAt);
    }
}

public class AnalyticsDashboardAccessLog : TenantEntity
{
    private AnalyticsDashboardAccessLog() { }

    public Guid UserId { get; private set; }
    public AnalyticsDashboardType DashboardType { get; private set; }
    public string? DepartmentId { get; private set; }
    public DateTimeOffset AccessedAt { get; private set; }

    public static AnalyticsDashboardAccessLog Create(
        Guid tenantId, Guid userId, AnalyticsDashboardType dashboardType,
        DateTimeOffset accessedAt, string? departmentId = null)
    {
        var e = new AnalyticsDashboardAccessLog
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            DashboardType = dashboardType,
            DepartmentId = departmentId,
            AccessedAt = accessedAt
        };
        e.AssignTenant(tenantId);
        e.MarkAsCreated(userId, accessedAt);
        return e;
    }
}
