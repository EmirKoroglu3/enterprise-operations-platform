import os

root = r"c:\Users\emir.koroglu\Desktop\eop\src\EOP.Application\Administration"


def write(path, content):
    full = os.path.join(root, path.replace("/", os.sep))
    os.makedirs(os.path.dirname(full), exist_ok=True)
    with open(full, "w", encoding="utf-8", newline="\n") as f:
        f.write(content)


# === ROLES ===
write("Roles/IRoleAdministrationService.cs", """using EOP.Application.Administration.Common;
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
""")

write("Roles/Models/RoleDtos.cs", """using EOP.Domain.Identity.Enums;

namespace EOP.Application.Administration.Roles.Models;

public sealed record RoleListItemDto(Guid Id, string Name, string? Description, bool IsSystem, RoleScope Scope, int PermissionCount);
public sealed record RoleDetailDto(Guid Id, string Name, string? Description, bool IsSystem, RoleScope Scope, IReadOnlyCollection<string> Permissions);
public sealed record CreateRoleRequest(string Name, string? Description, RoleScope Scope = RoleScope.TenantWide);
public sealed record UpdateRoleRequest(string? Description);
public sealed record CloneRoleRequest(string NewName);
public sealed record AssignRolePermissionsRequest(IReadOnlyCollection<Guid> PermissionIds);
""")

role_cmds = [
    ("GetRolesQuery", "PaginatedList<RoleListItemDto>", "int PageNumber, int PageSize, string? Search", "GetRolesAsync(new PaginationRequest(request.PageNumber, request.PageSize), request.Search, ct)", "RuleFor(q => q.PageNumber).GreaterThan(0); RuleFor(q => q.PageSize).InclusiveBetween(1, 100);", "Queries"),
    ("GetRoleByIdQuery", "RoleDetailDto", "Guid RoleId", "GetRoleByIdAsync(request.RoleId, ct)", "RuleFor(q => q.RoleId).NotEmpty();", "Queries"),
    ("CreateRoleCommand", "Guid", "string Name, string? Description, RoleScope Scope", "CreateRoleAsync(new CreateRoleRequest(request.Name, request.Description, request.Scope), ct)", "RuleFor(c => c.Name).NotEmpty();", "Commands"),
    ("UpdateRoleCommand", "Result", "Guid RoleId, string? Description", "UpdateRoleAsync(request.RoleId, new UpdateRoleRequest(request.Description), ct)", "RuleFor(c => c.RoleId).NotEmpty();", "Commands", True),
    ("DeleteRoleCommand", "Result", "Guid RoleId", "DeleteRoleAsync(request.RoleId, ct)", "RuleFor(c => c.RoleId).NotEmpty();", "Commands", True),
    ("CloneRoleCommand", "Guid", "Guid RoleId, string NewName", "CloneRoleAsync(request.RoleId, new CloneRoleRequest(request.NewName), ct)", "RuleFor(c => c.RoleId).NotEmpty(); RuleFor(c => c.NewName).NotEmpty();", "Commands"),
    ("AssignRolePermissionsCommand", "Result", "Guid RoleId, IReadOnlyCollection<Guid> PermissionIds", "AssignPermissionsAsync(request.RoleId, new AssignRolePermissionsRequest(request.PermissionIds), ct)", "RuleFor(c => c.RoleId).NotEmpty();", "Commands", True),
]

for item in role_cmds:
    name, ret, params, call, rules, folder = item[:6]
    is_result = len(item) > 6 and item[6]
    svc = "IRoleAdministrationService"
    ns_models = "EOP.Application.Administration.Roles.Models"
    if ret == "Result":
        iret = "Result"
    elif name.endswith("Query"):
        iret = f"Result<{ret}>"
    else:
        iret = f"Result<{ret}>"

    extra_usings = ""
    if "RoleScope" in params:
        extra_usings = "using EOP.Domain.Identity.Enums;\n"
    if "PaginatedList" in ret:
        extra_usings += "using EOP.Application.Administration.Common;\nusing EOP.Application.Common.Models;\n"

    handler_ret = "Result" if is_result or ret == "Result" else iret
    write(f"Roles/{folder}/{name}.cs", f"""using {ns_models};
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;
{extra_usings}
namespace EOP.Application.Administration.Roles.{folder};

public sealed record {name}({params}) : IRequest<{handler_ret}>;

public sealed class {name}Validator : AbstractValidator<{name}>
{{
    public {name}Validator()
    {{
        {rules}
    }}
}}

public sealed class {name}Handler : IRequestHandler<{name}, {handler_ret}>
{{
    private readonly {svc} _service;
    public {name}Handler({svc} service) => _service = service;
    public Task<{handler_ret}> Handle({name} request, CancellationToken ct) =>
        _service.{call};
}}
""")

# === PERMISSIONS ===
write("Permissions/IPermissionAdministrationService.cs", """using EOP.Application.Administration.Common;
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
}
""")

write("Permissions/Models/PermissionDtos.cs", """namespace EOP.Application.Administration.Permissions.Models;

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
""")

perm_items = [
    ("GetPermissionsQuery", "PaginatedList<PermissionListItemDto>", "int PageNumber, int PageSize, string? Search, string? Category", "GetPermissionsAsync(new PaginationRequest(request.PageNumber, request.PageSize), request.Search, request.Category, ct)", "RuleFor(q => q.PageNumber).GreaterThan(0); RuleFor(q => q.PageSize).InclusiveBetween(1, 100);", "Queries"),
    ("GetPermissionByIdQuery", "PermissionDetailDto", "Guid PermissionId", "GetPermissionByIdAsync(request.PermissionId, ct)", "RuleFor(q => q.PermissionId).NotEmpty();", "Queries"),
    ("CreatePermissionCommand", "Guid", "string Code, string Module, string Resource, string Action, string Description, string? Category", "CreatePermissionAsync(new CreatePermissionRequest(request.Code, request.Module, request.Resource, request.Action, request.Description, request.Category), ct)", "RuleFor(c => c.Code).NotEmpty(); RuleFor(c => c.Module).NotEmpty();", "Commands"),
    ("UpdatePermissionCommand", None, "Guid PermissionId, string Description, string? Category", "UpdatePermissionAsync(request.PermissionId, new UpdatePermissionRequest(request.Description, request.Category), ct)", "RuleFor(c => c.PermissionId).NotEmpty();", "Commands"),
    ("DeletePermissionCommand", None, "Guid PermissionId", "DeletePermissionAsync(request.PermissionId, ct)", "RuleFor(c => c.PermissionId).NotEmpty();", "Commands"),
    ("GetPermissionMatrixQuery", "PermissionMatrixDto", "", "GetPermissionMatrixAsync(ct)", "", "Queries"),
    ("GetPermissionGroupsQuery", "PaginatedList<PermissionGroupListItemDto>", "int PageNumber, int PageSize, string? Search", "GetPermissionGroupsAsync(new PaginationRequest(request.PageNumber, request.PageSize), request.Search, ct)", "RuleFor(q => q.PageNumber).GreaterThan(0); RuleFor(q => q.PageSize).InclusiveBetween(1, 100);", "Queries"),
    ("GetPermissionGroupByIdQuery", "PermissionGroupDetailDto", "Guid GroupId", "GetPermissionGroupByIdAsync(request.GroupId, ct)", "RuleFor(q => q.GroupId).NotEmpty();", "Queries"),
    ("CreatePermissionGroupCommand", "Guid", "string Name, string Code, string? Description, IReadOnlyCollection<Guid> PermissionIds", "CreatePermissionGroupAsync(new CreatePermissionGroupRequest(request.Name, request.Code, request.Description, request.PermissionIds), ct)", "RuleFor(c => c.Name).NotEmpty(); RuleFor(c => c.Code).NotEmpty();", "Commands"),
    ("UpdatePermissionGroupCommand", None, "Guid GroupId, string Name, string? Description, IReadOnlyCollection<Guid> PermissionIds", "UpdatePermissionGroupAsync(request.GroupId, new UpdatePermissionGroupRequest(request.Name, request.Description, request.PermissionIds), ct)", "RuleFor(c => c.GroupId).NotEmpty(); RuleFor(c => c.Name).NotEmpty();", "Commands"),
    ("DeletePermissionGroupCommand", None, "Guid GroupId", "DeletePermissionGroupAsync(request.GroupId, ct)", "RuleFor(c => c.GroupId).NotEmpty();", "Commands"),
]

for name, ret, params, call, rules, folder in perm_items:
    iret = "Result" if ret is None else f"Result<{ret}>"
    extra = ""
    if ret and "PaginatedList" in ret:
        extra = "using EOP.Application.Administration.Common;\nusing EOP.Application.Common.Models;\n"
    record_params = params if params else ""
    write(f"Permissions/{folder}/{name}.cs", f"""using EOP.Application.Administration.Permissions.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;
{extra}
namespace EOP.Application.Administration.Permissions.{folder};

public sealed record {name}({record_params}) : IRequest<{iret}>;

public sealed class {name}Validator : AbstractValidator<{name}>
{{
    public {name}Validator()
    {{
        {rules}
    }}
}}

public sealed class {name}Handler : IRequestHandler<{name}, {iret}>
{{
    private readonly IPermissionAdministrationService _service;
    public {name}Handler(IPermissionAdministrationService service) => _service = service;
    public Task<{iret}> Handle({name} request, CancellationToken ct) =>
        _service.{call};
}}
""")

# === TENANTS ===
write("Tenants/ITenantAdministrationService.cs", """using EOP.Application.Administration.Common;
using EOP.Application.Administration.Tenants.Models;
using EOP.Application.Common.Models;
using EOP.Domain.Platform.Enums;
using EOP.SharedKernel.Results;

namespace EOP.Application.Administration.Tenants;

public interface ITenantAdministrationService
{
    Task<Result<PaginatedList<TenantListItemDto>>> GetTenantsAsync(PaginationRequest pagination, string? search, CancellationToken cancellationToken = default);
    Task<Result<TenantDetailDto>> GetTenantByIdAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task<Result<Guid>> CreateTenantAsync(CreateTenantRequest request, CancellationToken cancellationToken = default);
    Task<Result> UpdateTenantAsync(Guid tenantId, UpdateTenantRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeleteTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task<Result> SuspendTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task<Result> ActivateTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task<Result<PaginatedList<BusinessCalendarListItemDto>>> GetBusinessCalendarsAsync(PaginationRequest pagination, CancellationToken cancellationToken = default);
    Task<Result<BusinessCalendarDetailDto>> GetBusinessCalendarByIdAsync(Guid calendarId, CancellationToken cancellationToken = default);
    Task<Result<Guid>> CreateBusinessCalendarAsync(CreateBusinessCalendarRequest request, CancellationToken cancellationToken = default);
    Task<Result> UpdateBusinessCalendarAsync(Guid calendarId, UpdateBusinessCalendarRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeleteBusinessCalendarAsync(Guid calendarId, CancellationToken cancellationToken = default);
}
""")

write("Tenants/Models/TenantDtos.cs", """using EOP.Domain.Platform.Enums;

namespace EOP.Application.Administration.Tenants.Models;

public sealed record TenantListItemDto(Guid Id, string Name, string Slug, TenantStatus Status, TenantPlanType PlanType);
public sealed record TenantDetailDto(Guid Id, string Name, string Slug, TenantStatus Status, TenantPlanType PlanType, Guid? ParentTenantId, IReadOnlyDictionary<string, string> Configuration);
public sealed record CreateTenantRequest(string Name, string Slug, TenantPlanType PlanType, Guid? ParentTenantId = null);
public sealed record UpdateTenantRequest(string Name, IReadOnlyDictionary<string, string>? Configuration);
public sealed record BusinessCalendarListItemDto(Guid Id, string Name, string TimeZone, bool IsDefault);
public sealed record BusinessCalendarDetailDto(Guid Id, string Name, string TimeZone, string WorkingDays, TimeOnly WorkDayStart, TimeOnly WorkDayEnd, bool IsDefault);
public sealed record CreateBusinessCalendarRequest(string Name, string TimeZone, bool IsDefault = false);
public sealed record UpdateBusinessCalendarRequest(string TimeZone, string WorkingDays, TimeOnly WorkDayStart, TimeOnly WorkDayEnd);
""")

# Generate tenant handlers similarly - abbreviated
tenant_items = [
    ("GetTenantsQuery", "PaginatedList<TenantListItemDto>", "int PageNumber, int PageSize, string? Search", "GetTenantsAsync(new PaginationRequest(request.PageNumber, request.PageSize), request.Search, ct)", "RuleFor(q => q.PageNumber).GreaterThan(0); RuleFor(q => q.PageSize).InclusiveBetween(1, 100);", "Queries"),
    ("GetTenantByIdQuery", "TenantDetailDto", "Guid TenantId", "GetTenantByIdAsync(request.TenantId, ct)", "RuleFor(q => q.TenantId).NotEmpty();", "Queries"),
    ("CreateTenantCommand", "Guid", "string Name, string Slug, TenantPlanType PlanType, Guid? ParentTenantId", "CreateTenantAsync(new CreateTenantRequest(request.Name, request.Slug, request.PlanType, request.ParentTenantId), ct)", "RuleFor(c => c.Name).NotEmpty(); RuleFor(c => c.Slug).NotEmpty();", "Commands"),
    ("UpdateTenantCommand", None, "Guid TenantId, string Name, IReadOnlyDictionary<string, string>? Configuration", "UpdateTenantAsync(request.TenantId, new UpdateTenantRequest(request.Name, request.Configuration), ct)", "RuleFor(c => c.TenantId).NotEmpty(); RuleFor(c => c.Name).NotEmpty();", "Commands"),
    ("DeleteTenantCommand", None, "Guid TenantId", "DeleteTenantAsync(request.TenantId, ct)", "RuleFor(c => c.TenantId).NotEmpty();", "Commands"),
    ("SuspendTenantCommand", None, "Guid TenantId", "SuspendTenantAsync(request.TenantId, ct)", "RuleFor(c => c.TenantId).NotEmpty();", "Commands"),
    ("ActivateTenantCommand", None, "Guid TenantId", "ActivateTenantAsync(request.TenantId, ct)", "RuleFor(c => c.TenantId).NotEmpty();", "Commands"),
    ("GetBusinessCalendarsQuery", "PaginatedList<BusinessCalendarListItemDto>", "int PageNumber, int PageSize", "GetBusinessCalendarsAsync(new PaginationRequest(request.PageNumber, request.PageSize), ct)", "RuleFor(q => q.PageNumber).GreaterThan(0); RuleFor(q => q.PageSize).InclusiveBetween(1, 100);", "Queries"),
    ("GetBusinessCalendarByIdQuery", "BusinessCalendarDetailDto", "Guid CalendarId", "GetBusinessCalendarByIdAsync(request.CalendarId, ct)", "RuleFor(c => c.CalendarId).NotEmpty();", "Queries"),
    ("CreateBusinessCalendarCommand", "Guid", "string Name, string TimeZone, bool IsDefault", "CreateBusinessCalendarAsync(new CreateBusinessCalendarRequest(request.Name, request.TimeZone, request.IsDefault), ct)", "RuleFor(c => c.Name).NotEmpty();", "Commands"),
    ("UpdateBusinessCalendarCommand", None, "Guid CalendarId, string TimeZone, string WorkingDays, TimeOnly WorkDayStart, TimeOnly WorkDayEnd", "UpdateBusinessCalendarAsync(request.CalendarId, new UpdateBusinessCalendarRequest(request.TimeZone, request.WorkingDays, request.WorkDayStart, request.WorkDayEnd), ct)", "RuleFor(c => c.CalendarId).NotEmpty();", "Commands"),
    ("DeleteBusinessCalendarCommand", None, "Guid CalendarId", "DeleteBusinessCalendarAsync(request.CalendarId, ct)", "RuleFor(c => c.CalendarId).NotEmpty();", "Commands"),
]

for name, ret, params, call, rules, folder in tenant_items:
    iret = "Result" if ret is None else f"Result<{ret}>"
    extra = "using EOP.Domain.Platform.Enums;\n" if "TenantPlanType" in params or name.startswith("CreateTenant") or name.startswith("GetTenant") else ""
    if ret and "PaginatedList" in ret:
        extra += "using EOP.Application.Administration.Common;\nusing EOP.Application.Common.Models;\n"
    write(f"Tenants/{folder}/{name}.cs", f"""using EOP.Application.Administration.Tenants.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;
{extra}
namespace EOP.Application.Administration.Tenants.{folder};

public sealed record {name}({params}) : IRequest<{iret}>;

public sealed class {name}Validator : AbstractValidator<{name}>
{{
    public {name}Validator()
    {{
        {rules}
    }}
}}

public sealed class {name}Handler : IRequestHandler<{name}, {iret}>
{{
    private readonly ITenantAdministrationService _service;
    public {name}Handler(ITenantAdministrationService service) => _service = service;
    public Task<{iret}> Handle({name} request, CancellationToken ct) =>
        _service.{call};
}}
""")

print("Roles, Permissions, Tenants done")
