using EOP.Application.Administration.Common;
using EOP.Application.Administration.Roles;
using EOP.Application.Administration.Roles.Models;
using EOP.Application.Common.Models;
using EOP.BuildingBlocks.Context;
using EOP.BuildingBlocks.Persistence;
using EOP.BuildingBlocks.Time;
using EOP.Domain.Identity.Entities;
using EOP.Domain.Identity.Enums;
using EOP.Infrastructure.Persistence;
using EOP.SharedKernel.Results;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Administration;

internal sealed class RoleAdministrationService : IRoleAdministrationService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public RoleAdministrationService(
        ApplicationDbContext dbContext,
        ITenantContext tenantContext,
        ICurrentUserContext currentUserContext,
        IDateTimeProvider dateTimeProvider,
        IUnitOfWork unitOfWork)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
        _dateTimeProvider = dateTimeProvider;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<PaginatedList<RoleListItemDto>>> GetRolesAsync(
        PaginationRequest pagination, string? search, CancellationToken cancellationToken = default)
    {
        if (!TryGetTenant(out _))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<RoleListItemDto>>();
        }

        var query = _dbContext.AuthorizationRoles.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(role => role.Name.ToLower().Contains(term));
        }

        var projected = query
            .OrderBy(role => role.Name)
            .Select(role => new RoleListItemDto(
                role.Id,
                role.Name,
                role.Description,
                role.IsSystem,
                role.Scope,
                role.Permissions.Count));

        return Result.Success(await projected.ToPaginatedListAsync(pagination, cancellationToken));
    }

    public async Task<Result<RoleDetailDto>> GetRoleByIdAsync(Guid roleId, CancellationToken cancellationToken = default)
    {
        var role = await FindRoleAsync(roleId, cancellationToken);
        if (role is null)
        {
            return NotFound<RoleDetailDto>();
        }

        var permissionCodes = await _dbContext.RolePermissions
            .Where(permission => permission.RoleId == roleId)
            .Join(_dbContext.Permissions, rp => rp.PermissionId, permission => permission.Id, (_, permission) => permission.Code)
            .ToListAsync(cancellationToken);

        return Result.Success(new RoleDetailDto(role.Id, role.Name, role.Description, role.IsSystem, role.Scope, permissionCodes));
    }

    public async Task<Result<Guid>> CreateRoleAsync(CreateRoleRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out var tenantId, out var userId, out var error))
        {
            return Result.Failure<Guid>(error);
        }

        if (await _dbContext.AuthorizationRoles.AnyAsync(
                role => role.NormalizedName == request.Name.Trim().ToUpperInvariant(),
                cancellationToken))
        {
            return Result.Failure<Guid>(Error.Conflict("Admin.Roles.Conflict", "Role name already exists."));
        }

        var role = Role.Create(
            Guid.NewGuid(),
            tenantId,
            request.Name,
            request.Description,
            false,
            request.Scope,
            userId,
            _dateTimeProvider.UtcNow);

        await _dbContext.AuthorizationRoles.AddAsync(role, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(role.Id);
    }

    public async Task<Result> UpdateRoleAsync(Guid roleId, UpdateRoleRequest request, CancellationToken cancellationToken = default)
    {
        var role = await FindRoleAsync(roleId, cancellationToken);
        if (role is null)
        {
            return NotFound();
        }

        if (role.IsSystem)
        {
            return Result.Failure(Error.Forbidden("Admin.Roles.Forbidden", "System roles cannot be modified."));
        }

        _dbContext.Entry(role).Property(nameof(Role.Description)).CurrentValue = request.Description?.Trim();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> DeleteRoleAsync(Guid roleId, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out _, out var userId, out var error))
        {
            return Result.Failure(error);
        }

        var role = await FindRoleAsync(roleId, cancellationToken);
        if (role is null)
        {
            return NotFound();
        }

        if (role.IsSystem)
        {
            return Result.Failure(Error.Forbidden("Admin.Roles.Forbidden", "System roles cannot be deleted."));
        }

        role.SoftDelete(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result<Guid>> CloneRoleAsync(Guid roleId, CloneRoleRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out _, out var userId, out var error))
        {
            return Result.Failure<Guid>(error);
        }

        var role = await _dbContext.AuthorizationRoles
            .Include(r => r.Permissions)
            .FirstOrDefaultAsync(r => r.Id == roleId, cancellationToken);

        if (role is null)
        {
            return NotFound<Guid>();
        }

        var clone = role.Clone(Guid.NewGuid(), request.NewName, userId, _dateTimeProvider.UtcNow);
        await _dbContext.AuthorizationRoles.AddAsync(clone, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(clone.Id);
    }

    public async Task<Result> AssignPermissionsAsync(
        Guid roleId,
        AssignRolePermissionsRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out _, out var userId, out var error))
        {
            return Result.Failure(error);
        }

        var role = await _dbContext.AuthorizationRoles
            .Include(r => r.Permissions)
            .FirstOrDefaultAsync(r => r.Id == roleId, cancellationToken);

        if (role is null)
        {
            return NotFound();
        }

        foreach (var permissionId in request.PermissionIds.Distinct())
        {
            role.AssignPermission(permissionId, userId, _dateTimeProvider.UtcNow);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    private async Task<Role?> FindRoleAsync(Guid roleId, CancellationToken cancellationToken)
    {
        if (!TryGetTenant(out _))
        {
            return null;
        }

        return await _dbContext.AuthorizationRoles.FirstOrDefaultAsync(role => role.Id == roleId, cancellationToken);
    }

    private bool TryGetTenant(out Guid tenantId)
    {
        if (_tenantContext.HasTenant && _tenantContext.TenantId.HasValue)
        {
            tenantId = _tenantContext.TenantId.Value;
            return true;
        }

        tenantId = Guid.Empty;
        return false;
    }

    private bool TryGetActor(out Guid tenantId, out Guid userId, out Error error)
    {
        if (!_tenantContext.HasTenant || !_tenantContext.TenantId.HasValue)
        {
            tenantId = Guid.Empty;
            userId = Guid.Empty;
            error = Error.Validation("Admin.TenantRequired", "Tenant context is required.");
            return false;
        }

        if (!_currentUserContext.UserId.HasValue)
        {
            tenantId = Guid.Empty;
            userId = Guid.Empty;
            error = Error.Forbidden("Admin.Forbidden", "Authenticated user is required.");
            return false;
        }

        tenantId = _tenantContext.TenantId.Value;
        userId = _currentUserContext.UserId.Value;
        error = Error.None;
        return true;
    }

    private static Result NotFound() =>
        Result.Failure(Error.NotFound("Admin.Roles.NotFound", "Role was not found."));

    private static Result<T> NotFound<T>() =>
        Result.Failure<T>(Error.NotFound("Admin.Roles.NotFound", "Role was not found."));
}
