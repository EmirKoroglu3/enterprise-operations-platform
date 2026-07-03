using EOP.BuildingBlocks.Context;
using EOP.BuildingBlocks.Persistence;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;
using EOP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Persistence.Repositories;

public abstract class TenantAwareRepository<TEntity> : Repository<TEntity>, ITenantRepository<TEntity>
    where TEntity : TenantEntity
{
    private readonly ITenantContext _tenantContext;

    protected TenantAwareRepository(ApplicationDbContext dbContext, ITenantContext tenantContext)
        : base(dbContext)
    {
        _tenantContext = tenantContext;
    }

    public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        EnsureTenantContext();
        return await DbSet.AsNoTracking().ToListAsync(cancellationToken);
    }

    public override async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        EnsureTenantContext();
        return await DbSet.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);
    }

    public override async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        EnsureTenantScope(entity);
        await base.AddAsync(entity, cancellationToken);
    }

    public override void Update(TEntity entity)
    {
        EnsureTenantScope(entity);
        base.Update(entity);
    }

    public override void Remove(TEntity entity)
    {
        EnsureTenantScope(entity);
        base.Remove(entity);
    }

    protected void EnsureTenantContext()
    {
        if (!_tenantContext.HasTenant)
        {
            throw new DomainException("Tenant context is required for this operation.");
        }
    }

    protected void EnsureTenantScope(TEntity entity)
    {
        EnsureTenantContext();

        if (entity.TenantId != _tenantContext.TenantId)
        {
            throw new DomainException("Entity does not belong to the current tenant.");
        }
    }
}
