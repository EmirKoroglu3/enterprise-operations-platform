using EOP.Domain.Analytics.Entities;
using EOP.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EOP.Infrastructure.Persistence.Configurations.Analytics;

public sealed class AnalyticsKpiDefinitionConfiguration : TenantEntityConfiguration<AnalyticsKpiDefinition>
{
    public override void Configure(EntityTypeBuilder<AnalyticsKpiDefinition> builder)
    {
        base.Configure(builder);
        builder.ToTable("analytics_kpi_definitions");
        builder.Property(e => e.Code).HasMaxLength(64).IsRequired();
        builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        builder.Property(e => e.DataSourceKey).HasMaxLength(128).IsRequired();
        builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique();
    }
}

public sealed class AnalyticsScheduledReportConfiguration : TenantEntityConfiguration<AnalyticsScheduledReport>
{
    public override void Configure(EntityTypeBuilder<AnalyticsScheduledReport> builder)
    {
        base.Configure(builder);
        builder.ToTable("analytics_scheduled_reports");
        builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        builder.Property(e => e.FilterJson).HasColumnType("jsonb");
        builder.Property(e => e.CronExpression).HasMaxLength(64);
    }
}

public sealed class AnalyticsDashboardAccessLogConfiguration : TenantEntityConfiguration<AnalyticsDashboardAccessLog>
{
    public override void Configure(EntityTypeBuilder<AnalyticsDashboardAccessLog> builder)
    {
        base.Configure(builder);
        builder.ToTable("analytics_dashboard_access_logs");
        builder.Property(e => e.DepartmentId).HasMaxLength(64);
        builder.HasIndex(e => new { e.TenantId, e.UserId, e.AccessedAt });
    }
}
