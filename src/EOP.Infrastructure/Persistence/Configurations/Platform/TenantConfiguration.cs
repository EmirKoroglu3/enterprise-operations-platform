using EOP.Domain.Platform.Entities;
using EOP.Domain.Platform.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EOP.Infrastructure.Persistence.Configurations.Platform;

public sealed class TenantConfiguration : AuditableEntityConfiguration<Tenant>
{
    public override void Configure(EntityTypeBuilder<Tenant> builder)
    {
        base.Configure(builder);

        builder.ToTable("tenants");

        builder.Property(tenant => tenant.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(tenant => tenant.Slug)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(tenant => tenant.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(tenant => tenant.PlanType)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(tenant => tenant.Slug)
            .IsUnique();

        builder.HasIndex(tenant => tenant.Status);

        builder.HasMany(tenant => tenant.ConfigurationEntries)
            .WithOne()
            .HasForeignKey(entry => entry.TenantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(tenant => tenant.ConfigurationEntries)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasOne<Tenant>()
            .WithMany()
            .HasForeignKey(tenant => tenant.ParentTenantId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class TenantConfigurationEntryConfiguration : BaseEntityConfiguration<TenantConfigurationEntry>
{
    public override void Configure(EntityTypeBuilder<TenantConfigurationEntry> builder)
    {
        base.Configure(builder);

        builder.ToTable("tenant_configuration_entries");

        builder.Property(entry => entry.Key)
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(entry => entry.Value)
            .HasMaxLength(4000)
            .IsRequired();

        builder.Property(entry => entry.UpdatedAt)
            .IsRequired();

        builder.Property(entry => entry.UpdatedById)
            .IsRequired();

        builder.HasIndex(entry => new { entry.TenantId, entry.Key })
            .IsUnique();
    }
}
