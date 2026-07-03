using EOP.SharedKernel.Entities;

namespace EOP.BuildingBlocks.Persistence;

public interface ITenantRepository<TEntity> : IRepository<TEntity>
    where TEntity : TenantEntity
{
    Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);
}
