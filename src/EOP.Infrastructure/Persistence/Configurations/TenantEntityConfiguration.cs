using EOP.SharedKernel.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EOP.Infrastructure.Persistence.Configurations;

public abstract class TenantEntityConfiguration<TEntity> : AuditableEntityConfiguration<TEntity>
    where TEntity : TenantEntity
{
    public override void Configure(EntityTypeBuilder<TEntity> builder)
    {
        base.Configure(builder);

        builder.Property(entity => entity.TenantId)
            .IsRequired();

        builder.HasIndex(entity => entity.TenantId);

        builder.HasQueryFilter(entity =>
            !entity.IsDeleted &&
            TenantFilterContext.CurrentTenantId != null &&
            entity.TenantId == TenantFilterContext.CurrentTenantId);
    }
}
