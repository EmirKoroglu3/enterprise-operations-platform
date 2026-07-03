using EOP.BuildingBlocks.Context;
using EOP.BuildingBlocks.Time;
using EOP.SharedKernel.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace EOP.Infrastructure.Persistence.Interceptors;

public sealed class AuditInterceptor : SaveChangesInterceptor
{
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IDateTimeProvider _dateTimeProvider;

    public AuditInterceptor(
        ICurrentUserContext currentUserContext,
        IDateTimeProvider dateTimeProvider)
    {
        _currentUserContext = currentUserContext;
        _dateTimeProvider = dateTimeProvider;
    }

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        ApplyAudit(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        ApplyAudit(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void ApplyAudit(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        var userId = _currentUserContext.UserId ?? Guid.Empty;
        var timestamp = _dateTimeProvider.UtcNow;

        foreach (var entry in context.ChangeTracker.Entries<IAuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    if (entry.Entity is AuditableEntity auditableAdded)
                    {
                        auditableAdded.ApplyCreation(userId, timestamp);
                    }

                    break;

                case EntityState.Modified:
                    if (entry.Entity is AuditableEntity auditableModified &&
                        entry.Entity is not ISoftDeletable { IsDeleted: true })
                    {
                        auditableModified.ApplyUpdate(userId, timestamp);
                    }

                    break;
            }
        }
    }
}
