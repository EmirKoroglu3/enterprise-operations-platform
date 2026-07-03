using EOP.Domain.Identity.Enums;

namespace EOP.Application.Administration.Roles.Models;

public sealed record RoleListItemDto(Guid Id, string Name, string? Description, bool IsSystem, RoleScope Scope, int PermissionCount);
public sealed record RoleDetailDto(Guid Id, string Name, string? Description, bool IsSystem, RoleScope Scope, IReadOnlyCollection<string> Permissions);
public sealed record CreateRoleRequest(string Name, string? Description, RoleScope Scope = RoleScope.TenantWide);
public sealed record UpdateRoleRequest(string? Description);
public sealed record CloneRoleRequest(string NewName);
public sealed record AssignRolePermissionsRequest(IReadOnlyCollection<Guid> PermissionIds);
