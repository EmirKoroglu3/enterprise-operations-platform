using EOP.Domain.Identity.Entities;
using EOP.Domain.Identity.Enums;
using EOP.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EOP.Infrastructure.Persistence.Configurations.Identity;

public sealed class PermissionConfiguration : BaseEntityConfiguration<Permission>
{
    public override void Configure(EntityTypeBuilder<Permission> builder)
    {
        base.Configure(builder);
        builder.ToTable("permissions");

        builder.Property(permission => permission.Code).HasMaxLength(128).IsRequired();
        builder.Property(permission => permission.Module).HasMaxLength(64).IsRequired();
        builder.Property(permission => permission.Resource).HasMaxLength(64).IsRequired();
        builder.Property(permission => permission.Action).HasMaxLength(64).IsRequired();
        builder.Property(permission => permission.Description).HasMaxLength(512).IsRequired();
        builder.Property(permission => permission.Category).HasMaxLength(64).IsRequired();

        builder.HasIndex(permission => permission.Code).IsUnique();
    }
}

public sealed class RoleConfiguration : TenantEntityConfiguration<Role>
{
    public override void Configure(EntityTypeBuilder<Role> builder)
    {
        base.Configure(builder);
        builder.ToTable("roles");

        builder.Property(role => role.Name).HasMaxLength(128).IsRequired();
        builder.Property(role => role.NormalizedName).HasMaxLength(128).IsRequired();
        builder.Property(role => role.Description).HasMaxLength(512);
        builder.Property(role => role.Scope).HasConversion<string>().HasMaxLength(32).IsRequired();

        builder.HasIndex(role => new { role.TenantId, role.NormalizedName }).IsUnique();

        builder.HasMany(role => role.Permissions)
            .WithOne()
            .HasForeignKey(permission => permission.RoleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(role => role.Permissions).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class RolePermissionConfiguration : BaseEntityConfiguration<RolePermission>
{
    public override void Configure(EntityTypeBuilder<RolePermission> builder)
    {
        base.Configure(builder);
        builder.ToTable("role_permissions");

        builder.HasIndex(permission => new { permission.RoleId, permission.PermissionId }).IsUnique();
        builder.HasIndex(permission => permission.TenantId);
    }
}

public sealed class UserTenantMembershipConfiguration : BaseEntityConfiguration<UserTenantMembership>
{
    public override void Configure(EntityTypeBuilder<UserTenantMembership> builder)
    {
        base.Configure(builder);
        builder.ToTable("user_tenant_memberships");

        builder.Property(membership => membership.JoinedAt).IsRequired();
        builder.HasIndex(membership => new { membership.UserId, membership.TenantId }).IsUnique();
    }
}

public sealed class UserRoleAssignmentConfiguration : BaseEntityConfiguration<UserRoleAssignment>
{
    public override void Configure(EntityTypeBuilder<UserRoleAssignment> builder)
    {
        base.Configure(builder);
        builder.ToTable("user_role_assignments");

        builder.HasIndex(assignment => new { assignment.UserId, assignment.RoleId, assignment.TenantId, assignment.DepartmentId })
            .IsUnique();
    }
}

public sealed class RefreshTokenConfiguration : BaseEntityConfiguration<RefreshToken>
{
    public override void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        base.Configure(builder);
        builder.ToTable("refresh_tokens");

        builder.Property(token => token.TokenHash).HasMaxLength(128).IsRequired();
        builder.Property(token => token.ReplacedByTokenHash).HasMaxLength(128);
        builder.HasIndex(token => token.TokenHash).IsUnique();
        builder.HasIndex(token => new { token.UserId, token.TenantId });
    }
}

public sealed class AuditLogConfiguration : BaseEntityConfiguration<AuditLog>
{
    public override void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        base.Configure(builder);
        builder.Ignore(log => log.RowVersion);
        builder.ToTable("audit_logs");
        builder.Property(log => log.EntityType).HasMaxLength(256).IsRequired();
        builder.Property(log => log.Action).HasConversion<string>().HasMaxLength(64).IsRequired();
        builder.Property(log => log.OldValues).HasColumnType("jsonb");
        builder.Property(log => log.NewValues).HasColumnType("jsonb");
        builder.Property(log => log.IpAddress).HasMaxLength(64);
        builder.Property(log => log.UserAgent).HasMaxLength(512);
        builder.HasIndex(log => new { log.TenantId, log.Timestamp });
        builder.HasIndex(log => log.UserId);
    }
}
