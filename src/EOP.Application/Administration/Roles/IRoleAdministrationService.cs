using EOP.Application.Administration.Common;
using EOP.Application.Administration.Roles.Models;
using EOP.Application.Common.Models;
using EOP.SharedKernel.Results;

namespace EOP.Application.Administration.Roles;

public interface IRoleAdministrationService
{
    Task<Result<PaginatedList<RoleListItemDto>>> GetRolesAsync(PaginationRequest pagination, string? search, CancellationToken cancellationToken = default);
    Task<Result<RoleDetailDto>> GetRoleByIdAsync(Guid roleId, CancellationToken cancellationToken = default);
    Task<Result<Guid>> CreateRoleAsync(CreateRoleRequest request, CancellationToken cancellationToken = default);
    Task<Result> UpdateRoleAsync(Guid roleId, UpdateRoleRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeleteRoleAsync(Guid roleId, CancellationToken cancellationToken = default);
    Task<Result<Guid>> CloneRoleAsync(Guid roleId, CloneRoleRequest request, CancellationToken cancellationToken = default);
    Task<Result> AssignPermissionsAsync(Guid roleId, AssignRolePermissionsRequest request, CancellationToken cancellationToken = default);
}
