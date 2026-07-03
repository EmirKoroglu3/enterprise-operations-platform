using EOP.Domain.BackgroundJobs.Entities;
using EOP.Domain.BackgroundJobs.Enums;
using EOP.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EOP.Infrastructure.Persistence.Configurations.BackgroundJobs;

public sealed class BackgroundJobDefinitionConfiguration : TenantEntityConfiguration<BackgroundJobDefinition>
{
    public override void Configure(EntityTypeBuilder<BackgroundJobDefinition> builder)
    {
        base.Configure(builder);
        builder.ToTable("background_job_definitions");
        builder.Property(d => d.Name).HasMaxLength(200).IsRequired();
        builder.Property(d => d.Code).HasMaxLength(100).IsRequired();
        builder.Property(d => d.Description).HasMaxLength(2000);
        builder.Property(d => d.HandlerKey).HasMaxLength(200).IsRequired();
        builder.Property(d => d.DefaultPayloadJson).HasColumnType("jsonb");
        builder.Property(d => d.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(d => d.DefaultScheduleType).HasConversion<string>().HasMaxLength(32).IsRequired();

        builder.Navigation(d => d.Schedules).HasField("_schedules").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.HasMany(d => d.Schedules).WithOne().HasForeignKey(s => s.JobDefinitionId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(d => new { d.TenantId, d.Code }).IsUnique();
        builder.HasIndex(d => new { d.TenantId, d.HandlerKey });
        builder.HasIndex(d => new { d.TenantId, d.Status });
    }
}

public sealed class BackgroundJobScheduleConfiguration : TenantEntityConfiguration<BackgroundJobSchedule>
{
    public override void Configure(EntityTypeBuilder<BackgroundJobSchedule> builder)
    {
        base.Configure(builder);
        builder.ToTable("background_job_schedules");
        builder.Property(s => s.ScheduleType).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(s => s.CronExpression).HasMaxLength(200);
        builder.Property(s => s.TimeZoneId).HasMaxLength(100);
        builder.Property(s => s.ExternalRecurringJobId).HasMaxLength(200);
        builder.Property(s => s.PayloadJson).HasColumnType("jsonb");

        builder.HasIndex(s => new { s.TenantId, s.JobDefinitionId });
        builder.HasIndex(s => new { s.TenantId, s.IsActive, s.NextRunAt });
        builder.HasIndex(s => s.ExternalRecurringJobId);
    }
}

public sealed class BackgroundJobRetryPolicyConfiguration : TenantEntityConfiguration<BackgroundJobRetryPolicy>
{
    public override void Configure(EntityTypeBuilder<BackgroundJobRetryPolicy> builder)
    {
        base.Configure(builder);
        builder.ToTable("background_job_retry_policies");
        builder.Property(p => p.Name).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(2000);
        builder.Property(p => p.BackoffType).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(p => p.BackoffMultiplier).HasPrecision(8, 2);

        builder.HasIndex(p => new { p.TenantId, p.Name }).IsUnique();
    }
}

public sealed class BackgroundJobExecutionConfiguration : TenantEntityConfiguration<BackgroundJobExecution>
{
    public override void Configure(EntityTypeBuilder<BackgroundJobExecution> builder)
    {
        base.Configure(builder);
        builder.ToTable("background_job_executions");
        builder.Property(e => e.HandlerKey).HasMaxLength(200).IsRequired();
        builder.Property(e => e.PayloadJson).HasColumnType("jsonb");
        builder.Property(e => e.State).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(e => e.ScheduleType).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(e => e.SourceType).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(e => e.CorrelationId).HasMaxLength(200);
        builder.Property(e => e.ExternalJobId).HasMaxLength(200);
        builder.Property(e => e.LastErrorMessage).HasMaxLength(4000);
        builder.Property(e => e.LastErrorDetailsJson).HasColumnType("jsonb");

        builder.Navigation(e => e.Attempts).HasField("_attempts").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.HasMany(e => e.Attempts).WithOne().HasForeignKey(a => a.ExecutionId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(e => new { e.TenantId, e.State });
        builder.HasIndex(e => new { e.TenantId, e.HandlerKey });
        builder.HasIndex(e => new { e.TenantId, e.JobDefinitionId });
        builder.HasIndex(e => new { e.TenantId, e.CorrelationId });
        builder.HasIndex(e => new { e.TenantId, e.ScheduledAt });
        builder.HasIndex(e => new { e.TenantId, e.NextRetryAt });
        builder.HasIndex(e => e.ExternalJobId);
    }
}

public sealed class BackgroundJobExecutionAttemptConfiguration : TenantEntityConfiguration<BackgroundJobExecutionAttempt>
{
    public override void Configure(EntityTypeBuilder<BackgroundJobExecutionAttempt> builder)
    {
        base.Configure(builder);
        builder.ToTable("background_job_execution_attempts");
        builder.Property(a => a.State).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(a => a.ErrorMessage).HasMaxLength(4000);

        builder.HasIndex(a => new { a.TenantId, a.ExecutionId, a.AttemptNumber }).IsUnique();
    }
}

public sealed class BackgroundJobDeadLetterItemConfiguration : TenantEntityConfiguration<BackgroundJobDeadLetterItem>
{
    public override void Configure(EntityTypeBuilder<BackgroundJobDeadLetterItem> builder)
    {
        base.Configure(builder);
        builder.ToTable("background_job_dead_letter_items");
        builder.Property(d => d.HandlerKey).HasMaxLength(200).IsRequired();
        builder.Property(d => d.PayloadJson).HasColumnType("jsonb");
        builder.Property(d => d.CorrelationId).HasMaxLength(200);
        builder.Property(d => d.ErrorMessage).HasMaxLength(4000).IsRequired();
        builder.Property(d => d.ErrorDetailsJson).HasColumnType("jsonb");

        builder.HasIndex(d => new { d.TenantId, d.ExecutionId }).IsUnique();
        builder.HasIndex(d => new { d.TenantId, d.HandlerKey });
        builder.HasIndex(d => new { d.TenantId, d.DeadLetteredAt });
    }
}
