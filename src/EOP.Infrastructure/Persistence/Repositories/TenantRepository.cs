using EOP.BuildingBlocks.Messaging;
using EOP.BuildingBlocks.Persistence;
using EOP.Domain.Platform.Entities;
using EOP.Domain.Platform.Enums;
using EOP.Domain.Platform.Repositories;
using EOP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Persistence.Repositories;

internal sealed class TenantRepository : ITenantRepository
{
    private readonly ApplicationDbContext _dbContext;

    public TenantRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Tenant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Tenants
            .IgnoreQueryFilters()
            .Include(tenant => tenant.ConfigurationEntries)
            .FirstOrDefaultAsync(tenant => tenant.Id == id, cancellationToken);
    }

    public async Task<Tenant?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        var normalizedSlug = slug.Trim().ToLowerInvariant();

        return await _dbContext.Tenants
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(tenant => tenant.Slug == normalizedSlug, cancellationToken);
    }

    public async Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken = default)
    {
        var normalizedSlug = slug.Trim().ToLowerInvariant();

        return await _dbContext.Tenants
            .IgnoreQueryFilters()
            .AnyAsync(tenant => tenant.Slug == normalizedSlug, cancellationToken);
    }

    public async Task AddAsync(Tenant tenant, CancellationToken cancellationToken = default)
    {
        await _dbContext.Tenants.AddAsync(tenant, cancellationToken);
    }

    public void Update(Tenant tenant)
    {
        _dbContext.Tenants.Update(tenant);
    }

    public async Task<bool> IsActiveAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Tenants
            .IgnoreQueryFilters()
            .AnyAsync(
                tenant => tenant.Id == tenantId && tenant.Status == TenantStatus.Active,
                cancellationToken);
    }
}
