using EOP.Application.Administration.Common;
using EOP.Application.Administration.Permissions;
using EOP.Application.Administration.Permissions.Models;
using EOP.Application.Common.Models;
using EOP.BuildingBlocks.Context;
using EOP.BuildingBlocks.Persistence;
using EOP.BuildingBlocks.Time;
using EOP.Domain.Identity.Entities;
using EOP.Infrastructure.Identity;
using EOP.Infrastructure.Persistence;
using EOP.SharedKernel.Results;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Administration;

internal sealed class PermissionAdministrationService : IPermissionAdministrationService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public PermissionAdministrationService(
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

    public async Task<Result<PaginatedList<PermissionListItemDto>>> GetPermissionsAsync(
        PaginationRequest pagination, string? search, string? category, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Permissions.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(permission =>
                permission.Code.Contains(term) || permission.Description.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            var normalized = category.Trim().ToLowerInvariant();
            query = query.Where(permission => permission.Category == normalized);
        }

        var projected = query
            .OrderBy(permission => permission.Code)
            .Select(permission => new PermissionListItemDto(
                permission.Id,
                permission.Code,
                permission.Module,
                permission.Resource,
                permission.Action,
                permission.Category,
                permission.Description));

        return Result.Success(await projected.ToPaginatedListAsync(pagination, cancellationToken));
    }

    public async Task<Result<PermissionDetailDto>> GetPermissionByIdAsync(Guid permissionId, CancellationToken cancellationToken = default)
    {
        var permission = await _dbContext.Permissions.FirstOrDefaultAsync(p => p.Id == permissionId, cancellationToken);
        return permission is null
            ? NotFound<PermissionDetailDto>()
            : Result.Success(MapDetail(permission));
    }

    public async Task<Result<Guid>> CreatePermissionAsync(CreatePermissionRequest request, CancellationToken cancellationToken = default)
    {
        var code = request.Code.Trim().ToLowerInvariant();
        if (await _dbContext.Permissions.AnyAsync(permission => permission.Code == code, cancellationToken))
        {
            return Result.Failure<Guid>(Error.Conflict("Admin.Permissions.Conflict", "Permission code already exists."));
        }

        var permission = Permission.Create(
            Guid.NewGuid(),
            request.Code,
            request.Module,
            request.Resource,
            request.Action,
            request.Description,
            request.Category);

        await _dbContext.Permissions.AddAsync(permission, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(permission.Id);
    }

    public async Task<Result> UpdatePermissionAsync(Guid permissionId, UpdatePermissionRequest request, CancellationToken cancellationToken = default)
    {
        var permission = await _dbContext.Permissions.FirstOrDefaultAsync(p => p.Id == permissionId, cancellationToken);
        if (permission is null)
        {
            return NotFound();
        }

        if (PermissionCatalog.All.Any(definition => definition.PermissionId == permissionId))
        {
            return Result.Failure(Error.Forbidden("Admin.Permissions.Forbidden", "System permissions cannot be modified."));
        }

        _dbContext.Entry(permission).Property(nameof(Permission.Description)).CurrentValue = request.Description.Trim();
        _dbContext.Entry(permission).Property(nameof(Permission.Category)).CurrentValue =
            (request.Category ?? permission.Category).Trim().ToLowerInvariant();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> DeletePermissionAsync(Guid permissionId, CancellationToken cancellationToken = default)
    {
        if (PermissionCatalog.All.Any(definition => definition.PermissionId == permissionId))
        {
            return Result.Failure(Error.Forbidden("Admin.Permissions.Forbidden", "System permissions cannot be deleted."));
        }

        var permission = await _dbContext.Permissions.FirstOrDefaultAsync(p => p.Id == permissionId, cancellationToken);
        if (permission is null)
        {
            return NotFound();
        }

        _dbContext.Permissions.Remove(permission);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result<PermissionMatrixDto>> GetPermissionMatrixAsync(CancellationToken cancellationToken = default)
    {
        if (!TryGetTenant(out _))
        {
            return AdministrationQueryExtensions.TenantFailure<PermissionMatrixDto>();
        }

        var permissionCodes = await _dbContext.Permissions.OrderBy(p => p.Code).Select(p => p.Code).ToListAsync(cancellationToken);
        var roles = await _dbContext.AuthorizationRoles
            .Include(role => role.Permissions)
            .OrderBy(role => role.Name)
            .ToListAsync(cancellationToken);

        var permissionLookup = await _dbContext.Permissions.ToDictionaryAsync(permission => permission.Id, permission => permission.Code, cancellationToken);

        var rows = roles.Select(role =>
        {
            var assigned = role.Permissions
                .Select(rp => permissionLookup.GetValueOrDefault(rp.PermissionId))
                .Where(code => code is not null)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var map = permissionCodes.ToDictionary(
                code => code,
                code => assigned.Contains(code),
                StringComparer.OrdinalIgnoreCase);

            return new PermissionMatrixRowDto(role.Id, role.Name, map);
        }).ToList();

        return Result.Success(new PermissionMatrixDto(permissionCodes, rows));
    }

    public async Task<Result<PaginatedList<PermissionGroupListItemDto>>> GetPermissionGroupsAsync(
        PaginationRequest pagination, string? search, CancellationToken cancellationToken = default)
    {
        if (!TryGetTenant(out _))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<PermissionGroupListItemDto>>();
        }

        var query = _dbContext.PermissionGroups.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(group => group.Name.ToLower().Contains(term) || group.Code.Contains(term));
        }

        var projected = query
            .OrderBy(group => group.Name)
            .Select(group => new PermissionGroupListItemDto(group.Id, group.Name, group.Code, group.Items.Count));

        return Result.Success(await projected.ToPaginatedListAsync(pagination, cancellationToken));
    }

    public async Task<Result<PermissionGroupDetailDto>> GetPermissionGroupByIdAsync(Guid groupId, CancellationToken cancellationToken = default)
    {
        var group = await _dbContext.PermissionGroups
            .Include(g => g.Items)
            .FirstOrDefaultAsync(g => g.Id == groupId, cancellationToken);

        if (group is null)
        {
            return NotFound<PermissionGroupDetailDto>();
        }

        return Result.Success(new PermissionGroupDetailDto(
            group.Id,
            group.Name,
            group.Code,
            group.Description,
            group.Items.Select(item => item.PermissionId).ToList()));
    }

    public async Task<Result<Guid>> CreatePermissionGroupAsync(CreatePermissionGroupRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out var tenantId, out var userId, out var error))
        {
            return Result.Failure<Guid>(error);
        }

        var group = PermissionGroup.Create(
            tenantId, request.Name, request.Code, request.Description, userId, _dateTimeProvider.UtcNow);
        group.SetPermissions(request.PermissionIds, userId, _dateTimeProvider.UtcNow);

        await _dbContext.PermissionGroups.AddAsync(group, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(group.Id);
    }

    public async Task<Result> UpdatePermissionGroupAsync(Guid groupId, UpdatePermissionGroupRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out _, out var userId, out var error))
        {
            return Result.Failure(error);
        }

        var group = await _dbContext.PermissionGroups
            .Include(g => g.Items)
            .FirstOrDefaultAsync(g => g.Id == groupId, cancellationToken);

        if (group is null)
        {
            return NotFound();
        }

        group.Update(request.Name, request.Description, userId, _dateTimeProvider.UtcNow);
        group.SetPermissions(request.PermissionIds, userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> DeletePermissionGroupAsync(Guid groupId, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out _, out var userId, out var error))
        {
            return Result.Failure(error);
        }

        var group = await _dbContext.PermissionGroups.FirstOrDefaultAsync(g => g.Id == groupId, cancellationToken);
        if (group is null)
        {
            return NotFound();
        }

        group.SoftDelete(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result<IReadOnlyList<PermissionListItemDto>>> GetPermissionCatalogAsync(CancellationToken cancellationToken = default)
    {
        var items = await _dbContext.Permissions
            .OrderBy(permission => permission.Code)
            .Select(permission => new PermissionListItemDto(
                permission.Id,
                permission.Code,
                permission.Module,
                permission.Resource,
                permission.Action,
                permission.Category,
                permission.Description))
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<PermissionListItemDto>>(items);
    }

    private static PermissionDetailDto MapDetail(Permission permission) =>
        new(permission.Id, permission.Code, permission.Module, permission.Resource, permission.Action, permission.Category, permission.Description);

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
        Result.Failure(Error.NotFound("Admin.Permissions.NotFound", "Permission resource was not found."));

    private static Result<T> NotFound<T>() =>
        Result.Failure<T>(Error.NotFound("Admin.Permissions.NotFound", "Permission resource was not found."));
}
