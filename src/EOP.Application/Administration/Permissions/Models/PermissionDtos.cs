namespace EOP.Application.Administration.Permissions.Models;

public sealed record PermissionListItemDto(Guid Id, string Code, string Module, string Resource, string Action, string Category, string Description);
public sealed record PermissionDetailDto(Guid Id, string Code, string Module, string Resource, string Action, string Category, string Description);
public sealed record CreatePermissionRequest(string Code, string Module, string Resource, string Action, string Description, string? Category = null);
public sealed record UpdatePermissionRequest(string Description, string? Category);
public sealed record PermissionMatrixRowDto(Guid RoleId, string RoleName, IReadOnlyDictionary<string, bool> Permissions);
public sealed record PermissionMatrixDto(IReadOnlyList<string> PermissionCodes, IReadOnlyList<PermissionMatrixRowDto> Rows);
public sealed record PermissionGroupListItemDto(Guid Id, string Name, string Code, int PermissionCount);
public sealed record PermissionGroupDetailDto(Guid Id, string Name, string Code, string? Description, IReadOnlyCollection<Guid> PermissionIds);
public sealed record CreatePermissionGroupRequest(string Name, string Code, string? Description, IReadOnlyCollection<Guid> PermissionIds);
public sealed record UpdatePermissionGroupRequest(string Name, string? Description, IReadOnlyCollection<Guid> PermissionIds);
