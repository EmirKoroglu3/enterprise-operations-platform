using EOP.Application.Administration.Common;
using EOP.Application.Administration.Permissions.Models;
using EOP.Application.Common.Models;
using EOP.SharedKernel.Results;

namespace EOP.Application.Administration.Permissions;

public interface IPermissionAdministrationService
{
    Task<Result<PaginatedList<PermissionListItemDto>>> GetPermissionsAsync(PaginationRequest pagination, string? search, string? category, CancellationToken cancellationToken = default);
    Task<Result<PermissionDetailDto>> GetPermissionByIdAsync(Guid permissionId, CancellationToken cancellationToken = default);
    Task<Result<Guid>> CreatePermissionAsync(CreatePermissionRequest request, CancellationToken cancellationToken = default);
    Task<Result> UpdatePermissionAsync(Guid permissionId, UpdatePermissionRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeletePermissionAsync(Guid permissionId, CancellationToken cancellationToken = default);
    Task<Result<PermissionMatrixDto>> GetPermissionMatrixAsync(CancellationToken cancellationToken = default);
    Task<Result<PaginatedList<PermissionGroupListItemDto>>> GetPermissionGroupsAsync(PaginationRequest pagination, string? search, CancellationToken cancellationToken = default);
    Task<Result<PermissionGroupDetailDto>> GetPermissionGroupByIdAsync(Guid groupId, CancellationToken cancellationToken = default);
    Task<Result<Guid>> CreatePermissionGroupAsync(CreatePermissionGroupRequest request, CancellationToken cancellationToken = default);
    Task<Result> UpdatePermissionGroupAsync(Guid groupId, UpdatePermissionGroupRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeletePermissionGroupAsync(Guid groupId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<PermissionListItemDto>>> GetPermissionCatalogAsync(CancellationToken cancellationToken = default);
}
