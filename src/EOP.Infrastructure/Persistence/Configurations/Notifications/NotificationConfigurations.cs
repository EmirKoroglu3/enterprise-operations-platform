using EOP.Domain.Notifications.Entities;
using EOP.Domain.Notifications.Enums;
using EOP.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EOP.Infrastructure.Persistence.Configurations.Notifications;

public sealed class NotificationTypeDefinitionConfiguration : TenantEntityConfiguration<NotificationTypeDefinition>
{
    public override void Configure(EntityTypeBuilder<NotificationTypeDefinition> builder)
    {
        base.Configure(builder);
        builder.ToTable("notification_types");
        builder.Property(t => t.Code).HasMaxLength(100).IsRequired();
        builder.Property(t => t.Name).HasMaxLength(200).IsRequired();
        builder.Property(t => t.Description).HasMaxLength(2000);
        builder.Property(t => t.DefaultPriority).HasConversion<string>().HasMaxLength(32).IsRequired();

        builder.HasIndex(t => new { t.TenantId, t.Code }).IsUnique();
        builder.HasIndex(t => new { t.TenantId, t.IsActive });
    }
}

public sealed class NotificationCategoryDefinitionConfiguration : TenantEntityConfiguration<NotificationCategoryDefinition>
{
    public override void Configure(EntityTypeBuilder<NotificationCategoryDefinition> builder)
    {
        base.Configure(builder);
        builder.ToTable("notification_categories");
        builder.Property(c => c.Code).HasMaxLength(100).IsRequired();
        builder.Property(c => c.Name).HasMaxLength(200).IsRequired();
        builder.Property(c => c.Description).HasMaxLength(2000);

        builder.HasIndex(c => new { c.TenantId, c.Code }).IsUnique();
        builder.HasIndex(c => new { c.TenantId, c.IsActive });
    }
}

public sealed class NotificationMessageConfiguration : TenantEntityConfiguration<NotificationMessage>
{
    public override void Configure(EntityTypeBuilder<NotificationMessage> builder)
    {
        base.Configure(builder);
        builder.ToTable("notifications");
        builder.Property(n => n.Title).HasMaxLength(500).IsRequired();
        builder.Property(n => n.Body).IsRequired();
        builder.Property(n => n.Summary).HasMaxLength(1000);
        builder.Property(n => n.Priority).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(n => n.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(n => n.SourceModule).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(n => n.SourceEventType).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(n => n.SourceObjectType).HasMaxLength(200);
        builder.Property(n => n.TemplateCode).HasMaxLength(100);
        builder.Property(n => n.CorrelationId).HasMaxLength(200);
        builder.Property(n => n.ActionUrl).HasMaxLength(2000);
        builder.Property(n => n.MetadataJson).HasColumnType("jsonb");

        builder.Navigation(n => n.InboxItems).HasField("_inboxItems").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(n => n.Deliveries).HasField("_deliveries").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.HasMany(n => n.InboxItems).WithOne().HasForeignKey(i => i.NotificationId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(n => n.Deliveries).WithOne().HasForeignKey(d => d.NotificationId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(n => new { n.TenantId, n.Status });
        builder.HasIndex(n => new { n.TenantId, n.Priority });
        builder.HasIndex(n => new { n.TenantId, n.SourceModule });
        builder.HasIndex(n => new { n.TenantId, n.CorrelationId });
        builder.HasIndex(n => new { n.TenantId, n.ScheduledAt });
        builder.HasIndex(n => new { n.TenantId, n.CreatedAt });
    }
}

public sealed class NotificationInboxItemConfiguration : TenantEntityConfiguration<NotificationInboxItem>
{
    public override void Configure(EntityTypeBuilder<NotificationInboxItem> builder)
    {
        base.Configure(builder);
        builder.ToTable("notification_inbox_items");
        builder.Property(i => i.InboxState).HasConversion<string>().HasMaxLength(32).IsRequired();

        builder.HasIndex(i => new { i.TenantId, i.UserId, i.InboxState });
        builder.HasIndex(i => new { i.TenantId, i.UserId, i.IsPinned });
        builder.HasIndex(i => new { i.TenantId, i.NotificationId, i.UserId }).IsUnique();
        builder.HasIndex(i => new { i.TenantId, i.CreatedAt });
    }
}

public sealed class NotificationDeliveryConfiguration : TenantEntityConfiguration<NotificationDelivery>
{
    public override void Configure(EntityTypeBuilder<NotificationDelivery> builder)
    {
        base.Configure(builder);
        builder.ToTable("notification_deliveries");
        builder.Property(d => d.Channel).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(d => d.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(d => d.LastErrorMessage).HasMaxLength(4000);

        builder.HasIndex(d => new { d.TenantId, d.Status });
        builder.HasIndex(d => new { d.TenantId, d.Channel });
        builder.HasIndex(d => new { d.TenantId, d.UserId });
        builder.HasIndex(d => new { d.TenantId, d.NotificationId });
        builder.HasIndex(d => new { d.TenantId, d.NextRetryAt });
        builder.HasIndex(d => new { d.TenantId, d.ScheduledAt });
    }
}

public sealed class NotificationUserPreferenceConfiguration : TenantEntityConfiguration<NotificationUserPreference>
{
    public override void Configure(EntityTypeBuilder<NotificationUserPreference> builder)
    {
        base.Configure(builder);
        builder.ToTable("notification_user_preferences");
        builder.Property(p => p.EnabledChannelsJson).HasColumnType("jsonb").IsRequired();
        builder.Property(p => p.DeliveryMode).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(p => p.MinPriorityForInstant).HasConversion<string>().HasMaxLength(32).IsRequired();

        builder.HasIndex(p => new { p.TenantId, p.UserId }).IsUnique();
        builder.HasIndex(p => new { p.TenantId, p.IsActive });
    }
}
