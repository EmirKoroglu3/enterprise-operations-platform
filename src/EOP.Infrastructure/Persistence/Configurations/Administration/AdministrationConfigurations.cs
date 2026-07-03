using EOP.Domain.Administration.Entities;
using EOP.Domain.Administration.Enums;
using EOP.Domain.Identity.Entities;
using EOP.Domain.Organization.Entities;
using EOP.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EOP.Infrastructure.Persistence.Configurations.Administration;

public sealed class UserLoginHistoryConfiguration : TenantEntityConfiguration<UserLoginHistory>
{
    public override void Configure(EntityTypeBuilder<UserLoginHistory> builder)
    {
        base.Configure(builder);
        builder.ToTable("user_login_histories");
        builder.Property(entry => entry.IpAddress).HasMaxLength(64);
        builder.Property(entry => entry.UserAgent).HasMaxLength(512);
        builder.Property(entry => entry.FailureReason).HasMaxLength(256);
        builder.HasIndex(entry => new { entry.TenantId, entry.UserId, entry.OccurredAt });
    }
}

public sealed class UserSessionConfiguration : TenantEntityConfiguration<UserSession>
{
    public override void Configure(EntityTypeBuilder<UserSession> builder)
    {
        base.Configure(builder);
        builder.ToTable("user_sessions");
        builder.Property(session => session.SessionTokenHash).HasMaxLength(128).IsRequired();
        builder.Property(session => session.IpAddress).HasMaxLength(64);
        builder.Property(session => session.UserAgent).HasMaxLength(512);
        builder.HasIndex(session => new { session.TenantId, session.UserId });
    }
}

public sealed class UserOrganizationAssignmentConfiguration : TenantEntityConfiguration<UserOrganizationAssignment>
{
    public override void Configure(EntityTypeBuilder<UserOrganizationAssignment> builder)
    {
        base.Configure(builder);
        builder.ToTable("user_organization_assignments");
        builder.HasIndex(assignment => new { assignment.TenantId, assignment.UserId, assignment.IsPrimary });
    }
}

public sealed class BusinessUnitConfiguration : TenantEntityConfiguration<BusinessUnit>
{
    public override void Configure(EntityTypeBuilder<BusinessUnit> builder)
    {
        base.Configure(builder);
        builder.ToTable("business_units");
        builder.Property(unit => unit.Name).HasMaxLength(200).IsRequired();
        builder.Property(unit => unit.Code).HasMaxLength(20).IsRequired();
        builder.Property(unit => unit.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.HasIndex(unit => new { unit.TenantId, unit.Code }).IsUnique();
    }
}

public sealed class TenantSettingConfiguration : TenantEntityConfiguration<TenantSetting>
{
    public override void Configure(EntityTypeBuilder<TenantSetting> builder)
    {
        base.Configure(builder);
        builder.ToTable("tenant_settings");
        builder.Property(setting => setting.Category).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(setting => setting.Key).HasMaxLength(128).IsRequired();
        builder.Property(setting => setting.Value).HasColumnType("text").IsRequired();
        builder.HasIndex(setting => new { setting.TenantId, setting.Category, setting.Key }).IsUnique();
    }
}

public sealed class BusinessCalendarConfiguration : TenantEntityConfiguration<BusinessCalendar>
{
    public override void Configure(EntityTypeBuilder<BusinessCalendar> builder)
    {
        base.Configure(builder);
        builder.ToTable("business_calendars");
        builder.Property(calendar => calendar.Name).HasMaxLength(200).IsRequired();
        builder.Property(calendar => calendar.TimeZone).HasMaxLength(64).IsRequired();
        builder.Property(calendar => calendar.WorkingDays).HasMaxLength(32).IsRequired();
    }
}

public sealed class NotificationTemplateConfiguration : TenantEntityConfiguration<NotificationTemplate>
{
    public override void Configure(EntityTypeBuilder<NotificationTemplate> builder)
    {
        base.Configure(builder);
        builder.ToTable("notification_templates");
        builder.Property(template => template.TemplateType).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(template => template.Code).HasMaxLength(64).IsRequired();
        builder.Property(template => template.Name).HasMaxLength(200).IsRequired();
        builder.Property(template => template.Subject).HasMaxLength(500).IsRequired();
        builder.Property(template => template.Body).HasColumnType("text").IsRequired();
        builder.HasIndex(template => new { template.TenantId, template.Code }).IsUnique();
    }
}

public sealed class StoredFileConfiguration : TenantEntityConfiguration<StoredFile>
{
    public override void Configure(EntityTypeBuilder<StoredFile> builder)
    {
        base.Configure(builder);
        builder.ToTable("stored_files");
        builder.Property(file => file.FileName).HasMaxLength(260).IsRequired();
        builder.Property(file => file.ContentType).HasMaxLength(128).IsRequired();
        builder.Property(file => file.StorageKey).HasMaxLength(512).IsRequired();
        builder.HasMany(file => file.Versions)
            .WithOne()
            .HasForeignKey(version => version.StoredFileId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(file => file.Versions).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class FileVersionConfiguration : BaseEntityConfiguration<FileVersion>
{
    public override void Configure(EntityTypeBuilder<FileVersion> builder)
    {
        base.Configure(builder);
        builder.ToTable("file_versions");
        builder.Property(version => version.StorageKey).HasMaxLength(512).IsRequired();
        builder.Property(version => version.Comment).HasMaxLength(2000);
        builder.HasIndex(version => new { version.StoredFileId, version.VersionNumber }).IsUnique();
    }
}

public sealed class FileFolderConfiguration : TenantEntityConfiguration<FileFolder>
{
    public override void Configure(EntityTypeBuilder<FileFolder> builder)
    {
        base.Configure(builder);
        builder.ToTable("file_folders");
        builder.Property(folder => folder.Name).HasMaxLength(200).IsRequired();
        builder.Property(folder => folder.Path).HasMaxLength(1000).IsRequired();
        builder.HasIndex(folder => new { folder.TenantId, folder.Path }).IsUnique();
    }
}

public sealed class FileAccessGrantConfiguration : TenantEntityConfiguration<FileAccessGrant>
{
    public override void Configure(EntityTypeBuilder<FileAccessGrant> builder)
    {
        base.Configure(builder);
        builder.ToTable("file_access_grants");
        builder.Property(grant => grant.Permission).HasMaxLength(32).IsRequired();
        builder.HasIndex(grant => new { grant.TenantId, grant.StoredFileId, grant.UserId, grant.RoleId });
    }
}

public sealed class UserDashboardConfiguration : TenantEntityConfiguration<UserDashboard>
{
    public override void Configure(EntityTypeBuilder<UserDashboard> builder)
    {
        base.Configure(builder);
        builder.ToTable("user_dashboards");
        builder.Property(dashboard => dashboard.Name).HasMaxLength(200).IsRequired();
        builder.Property(dashboard => dashboard.LayoutJson).HasColumnType("jsonb").IsRequired();
        builder.HasMany(dashboard => dashboard.Widgets)
            .WithOne()
            .HasForeignKey(widget => widget.DashboardId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(dashboard => dashboard.Widgets).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class DashboardWidgetConfiguration : BaseEntityConfiguration<DashboardWidget>
{
    public override void Configure(EntityTypeBuilder<DashboardWidget> builder)
    {
        base.Configure(builder);
        builder.ToTable("dashboard_widgets");
        builder.Property(widget => widget.WidgetType).HasMaxLength(64).IsRequired();
        builder.Property(widget => widget.Title).HasMaxLength(200).IsRequired();
        builder.Property(widget => widget.ConfigurationJson).HasColumnType("jsonb").IsRequired();
        builder.Property(widget => widget.Width).HasDefaultValue(4);
        builder.Property(widget => widget.Height).HasDefaultValue(2);
    }
}

public sealed class PermissionGroupConfiguration : TenantEntityConfiguration<PermissionGroup>
{
    public override void Configure(EntityTypeBuilder<PermissionGroup> builder)
    {
        base.Configure(builder);
        builder.ToTable("permission_groups");
        builder.Property(group => group.Name).HasMaxLength(200).IsRequired();
        builder.Property(group => group.Code).HasMaxLength(64).IsRequired();
        builder.Property(group => group.Description).HasMaxLength(512);
        builder.HasIndex(group => new { group.TenantId, group.Code }).IsUnique();
        builder.HasMany(group => group.Items)
            .WithOne()
            .HasForeignKey(item => item.PermissionGroupId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(group => group.Items).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class PermissionGroupItemConfiguration : BaseEntityConfiguration<PermissionGroupItem>
{
    public override void Configure(EntityTypeBuilder<PermissionGroupItem> builder)
    {
        base.Configure(builder);
        builder.ToTable("permission_group_items");
        builder.HasIndex(item => new { item.PermissionGroupId, item.PermissionId }).IsUnique();
    }
}
