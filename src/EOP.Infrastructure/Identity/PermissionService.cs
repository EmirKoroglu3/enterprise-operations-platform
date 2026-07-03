using EOP.BuildingBlocks.Authorization;
using EOP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Identity;

internal sealed class PermissionService : IPermissionService
{
    private readonly ApplicationDbContext _dbContext;

    public PermissionService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyCollection<string>> GetUserPermissionsAsync(
        Guid userId,
        Guid tenantId,
        CancellationToken cancellationToken = default)
    {
        var permissions = await _dbContext.UserRoleAssignments
            .IgnoreQueryFilters()
            .Where(assignment => assignment.UserId == userId && assignment.TenantId == tenantId)
            .Join(
                _dbContext.RolePermissions.IgnoreQueryFilters(),
                assignment => assignment.RoleId,
                rolePermission => rolePermission.RoleId,
                (_, rolePermission) => rolePermission.PermissionId)
            .Join(
                _dbContext.Permissions,
                permissionId => permissionId,
                permission => permission.Id,
                (_, permission) => permission.Code)
            .Distinct()
            .ToListAsync(cancellationToken);

        return permissions;
    }

    public async Task<bool> HasPermissionAsync(
        Guid userId,
        Guid tenantId,
        string permissionCode,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.UserRoleAssignments
            .IgnoreQueryFilters()
            .Where(assignment => assignment.UserId == userId && assignment.TenantId == tenantId)
            .Join(
                _dbContext.RolePermissions.IgnoreQueryFilters(),
                assignment => assignment.RoleId,
                rolePermission => rolePermission.RoleId,
                (_, rolePermission) => rolePermission.PermissionId)
            .Join(
                _dbContext.Permissions,
                permissionId => permissionId,
                permission => permission.Id,
                (_, permission) => permission.Code)
            .AnyAsync(code => code == permissionCode, cancellationToken);
    }
}
