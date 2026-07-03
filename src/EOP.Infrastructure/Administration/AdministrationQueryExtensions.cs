using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.BuildingBlocks.Context;
using EOP.SharedKernel.Results;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Administration;

internal static class AdministrationQueryExtensions
{
    public static async Task<PaginatedList<T>> ToPaginatedListAsync<T>(
        this IQueryable<T> query,
        PaginationRequest pagination,
        CancellationToken cancellationToken)
    {
        var pageNumber = pagination.NormalizedPageNumber;
        var pageSize = pagination.NormalizedPageSize;
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PaginatedList<T>(items, totalCount, pageNumber, pageSize);
    }

    public static Result RequireTenant(ITenantContext tenantContext)
    {
        if (!tenantContext.HasTenant)
        {
            return Result.Failure(Error.Validation("Admin.TenantRequired", "Tenant context is required."));
        }

        return Result.Success();
    }

    public static Result<T> TenantFailure<T>() =>
        Result.Failure<T>(Error.Validation("Admin.TenantRequired", "Tenant context is required."));
}
