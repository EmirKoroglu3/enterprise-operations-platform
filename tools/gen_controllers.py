import os

root = r"c:\Users\emir.koroglu\Desktop\eop\src\EOP.Api\Controllers\Admin"


def write(name, content):
    path = os.path.join(root, name)
    os.makedirs(root, exist_ok=True)
    with open(path, "w", encoding="utf-8", newline="\n") as f:
        f.write(content)


write("UsersController.cs", '''using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Application.Administration.Users.Commands;
using EOP.Application.Administration.Users.Models;
using EOP.Application.Administration.Users.Queries;
using EOP.Application.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Admin;

[ApiController]
[Authorize]
[Route("api/admin/users")]
public sealed class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [RequirePermission("identity.users.read")]
    public async Task<IActionResult> GetUsers([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetUsersQuery(pageNumber, pageSize, search), cancellationToken)).ToActionResult();

    [HttpGet("{userId:guid}")]
    [RequirePermission("identity.users.read")]
    public async Task<IActionResult> GetUser(Guid userId, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetUserByIdQuery(userId), cancellationToken)).ToActionResult();

    [HttpPost]
    [RequirePermission("identity.users.create")]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserCommand command, CancellationToken cancellationToken)
        => (await _mediator.Send(command, cancellationToken)).ToCreatedResult("GetUser", new { userId = (await _mediator.Send(command, cancellationToken)).IsSuccess ? Guid.Empty : Guid.Empty }));

    [HttpPut("{userId:guid}")]
    [RequirePermission("identity.users.update")]
    public async Task<IActionResult> UpdateUser(Guid userId, [FromBody] UpdateUserRequest body, CancellationToken cancellationToken)
        => (await _mediator.Send(new UpdateUserCommand(userId, body.FirstName, body.LastName, body.Status, body.PreferredLanguage, body.TimeZone, body.AvatarUrl), cancellationToken)).ToActionResult();

    [HttpDelete("{userId:guid}")]
    [RequirePermission("identity.users.delete")]
    public async Task<IActionResult> DeleteUser(Guid userId, CancellationToken cancellationToken)
        => (await _mediator.Send(new DeleteUserCommand(userId), cancellationToken)).ToActionResult();

    [HttpPost("{userId:guid}/reset-password")]
    [RequirePermission("identity.users.update")]
    public async Task<IActionResult> ResetPassword(Guid userId, [FromBody] ResetPasswordCommand body, CancellationToken cancellationToken)
        => (await _mediator.Send(body with { UserId = userId }, cancellationToken)).ToActionResult();

    [HttpPost("{userId:guid}/force-password-change")]
    [RequirePermission("identity.users.update")]
    public async Task<IActionResult> ForcePasswordChange(Guid userId, CancellationToken cancellationToken)
        => (await _mediator.Send(new ForcePasswordChangeCommand(userId), cancellationToken)).ToActionResult();

    [HttpGet("{userId:guid}/login-history")]
    [RequirePermission("identity.users.read")]
    public async Task<IActionResult> GetLoginHistory(Guid userId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetLoginHistoryQuery(userId, pageNumber, pageSize), cancellationToken)).ToActionResult();

    [HttpGet("{userId:guid}/sessions")]
    [RequirePermission("identity.users.read")]
    public async Task<IActionResult> GetSessions(Guid userId, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetSessionsQuery(userId), cancellationToken)).ToActionResult();

    [HttpDelete("{userId:guid}/sessions/{sessionId:guid}")]
    [RequirePermission("identity.users.update")]
    public async Task<IActionResult> RevokeSession(Guid userId, Guid sessionId, CancellationToken cancellationToken)
        => (await _mediator.Send(new RevokeSessionCommand(userId, sessionId), cancellationToken)).ToActionResult();
}
''')

# Fix UsersController CreateUser - the generated version is wrong. Let me rewrite UsersController properly
write("UsersController.cs", '''using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Application.Administration.Users.Commands;
using EOP.Application.Administration.Users.Models;
using EOP.Application.Administration.Users.Queries;
using EOP.Domain.Identity.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Admin;

[ApiController]
[Authorize]
[Route("api/admin/users")]
public sealed class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [RequirePermission("identity.users.read")]
    public async Task<IActionResult> GetUsers([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetUsersQuery(pageNumber, pageSize, search), cancellationToken)).ToActionResult();

    [HttpGet("{userId:guid}", Name = "GetUser")]
    [RequirePermission("identity.users.read")]
    public async Task<IActionResult> GetUser(Guid userId, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetUserByIdQuery(userId), cancellationToken)).ToActionResult();

    [HttpPost]
    [RequirePermission("identity.users.create")]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserBody body, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new CreateUserCommand(body.Email, body.FirstName, body.LastName, body.Password, body.Status), cancellationToken);
        return result.ToCreatedResult("GetUser", new { userId = result.IsSuccess ? result.Value : Guid.Empty });
    }

    [HttpPut("{userId:guid}")]
    [RequirePermission("identity.users.update")]
    public async Task<IActionResult> UpdateUser(Guid userId, [FromBody] UpdateUserRequest body, CancellationToken cancellationToken)
        => (await _mediator.Send(new UpdateUserCommand(userId, body.FirstName, body.LastName, body.Status, body.PreferredLanguage, body.TimeZone, body.AvatarUrl), cancellationToken)).ToActionResult();

    [HttpDelete("{userId:guid}")]
    [RequirePermission("identity.users.delete")]
    public async Task<IActionResult> DeleteUser(Guid userId, CancellationToken cancellationToken)
        => (await _mediator.Send(new DeleteUserCommand(userId), cancellationToken)).ToActionResult();

    [HttpPost("{userId:guid}/reset-password")]
    [RequirePermission("identity.users.update")]
    public async Task<IActionResult> ResetPassword(Guid userId, [FromBody] ResetPasswordBody body, CancellationToken cancellationToken)
        => (await _mediator.Send(new ResetPasswordCommand(userId, body.NewPassword), cancellationToken)).ToActionResult();

    [HttpPost("{userId:guid}/force-password-change")]
    [RequirePermission("identity.users.update")]
    public async Task<IActionResult> ForcePasswordChange(Guid userId, CancellationToken cancellationToken)
        => (await _mediator.Send(new ForcePasswordChangeCommand(userId), cancellationToken)).ToActionResult();

    [HttpGet("{userId:guid}/login-history")]
    [RequirePermission("identity.users.read")]
    public async Task<IActionResult> GetLoginHistory(Guid userId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetLoginHistoryQuery(userId, pageNumber, pageSize), cancellationToken)).ToActionResult();

    [HttpGet("{userId:guid}/sessions")]
    [RequirePermission("identity.users.read")]
    public async Task<IActionResult> GetSessions(Guid userId, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetSessionsQuery(userId), cancellationToken)).ToActionResult();

    [HttpDelete("{userId:guid}/sessions/{sessionId:guid}")]
    [RequirePermission("identity.users.update")]
    public async Task<IActionResult> RevokeSession(Guid userId, Guid sessionId, CancellationToken cancellationToken)
        => (await _mediator.Send(new RevokeSessionCommand(userId, sessionId), cancellationToken)).ToActionResult();

    public sealed record CreateUserBody(string Email, string FirstName, string LastName, string Password, UserStatus Status = UserStatus.Active);
    public sealed record ResetPasswordBody(string NewPassword);
}
''')

write("OrganizationController.cs", '''using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Application.Administration.Organization.Commands;
using EOP.Application.Administration.Organization.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Admin;

[ApiController]
[Authorize]
[Route("api/admin/organization")]
public sealed class OrganizationController : ControllerBase
{
    private readonly IMediator _mediator;
    public OrganizationController(IMediator mediator) => _mediator = mediator;

    [HttpGet("tree")]
    [RequirePermission("organization.structure.read")]
    public async Task<IActionResult> GetTree(CancellationToken cancellationToken)
        => (await _mediator.Send(new GetOrganizationTreeQuery(), cancellationToken)).ToActionResult();

    [HttpGet("business-units")]
    [RequirePermission("organization.structure.read")]
    public async Task<IActionResult> GetBusinessUnits([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetBusinessUnitsQuery(pageNumber, pageSize, search), cancellationToken)).ToActionResult();

    [HttpPost("business-units")]
    [RequirePermission("organization.structure.manage")]
    public async Task<IActionResult> CreateBusinessUnit([FromBody] CreateBusinessUnitCommand command, CancellationToken cancellationToken)
        => (await _mediator.Send(command, cancellationToken)).ToActionResult();

    [HttpGet("companies")]
    [RequirePermission("organization.structure.read")]
    public async Task<IActionResult> GetCompanies([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetCompaniesQuery(pageNumber, pageSize, search), cancellationToken)).ToActionResult();

    [HttpPost("companies")]
    [RequirePermission("organization.structure.manage")]
    public async Task<IActionResult> CreateCompany([FromBody] CreateCompanyCommand command, CancellationToken cancellationToken)
        => (await _mediator.Send(command, cancellationToken)).ToActionResult();

    [HttpGet("branches")]
    [RequirePermission("organization.structure.read")]
    public async Task<IActionResult> GetBranches([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] Guid? companyId = null, [FromQuery] string? search = null, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetBranchesQuery(pageNumber, pageSize, companyId, search), cancellationToken)).ToActionResult();

    [HttpPost("branches")]
    [RequirePermission("organization.structure.manage")]
    public async Task<IActionResult> CreateBranch([FromBody] CreateBranchCommand command, CancellationToken cancellationToken)
        => (await _mediator.Send(command, cancellationToken)).ToActionResult();

    [HttpGet("departments")]
    [RequirePermission("organization.structure.read")]
    public async Task<IActionResult> GetDepartments([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] Guid? branchId = null, [FromQuery] string? search = null, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetDepartmentsQuery(pageNumber, pageSize, branchId, search), cancellationToken)).ToActionResult();

    [HttpPost("departments")]
    [RequirePermission("organization.structure.manage")]
    public async Task<IActionResult> CreateDepartment([FromBody] CreateDepartmentCommand command, CancellationToken cancellationToken)
        => (await _mediator.Send(command, cancellationToken)).ToActionResult();

    [HttpPost("users/move")]
    [RequirePermission("organization.structure.manage")]
    public async Task<IActionResult> MoveUser([FromBody] MoveUserOrganizationCommand command, CancellationToken cancellationToken)
        => (await _mediator.Send(command, cancellationToken)).ToActionResult();
}
''')

write("RolesController.cs", '''using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Application.Administration.Roles.Commands;
using EOP.Application.Administration.Roles.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Admin;

[ApiController]
[Authorize]
[Route("api/admin/roles")]
public sealed class RolesController : ControllerBase
{
    private readonly IMediator _mediator;
    public RolesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [RequirePermission("identity.roles.manage")]
    public async Task<IActionResult> GetRoles([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetRolesQuery(pageNumber, pageSize, search), cancellationToken)).ToActionResult();

    [HttpGet("{roleId:guid}")]
    [RequirePermission("identity.roles.manage")]
    public async Task<IActionResult> GetRole(Guid roleId, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetRoleByIdQuery(roleId), cancellationToken)).ToActionResult();

    [HttpPost]
    [RequirePermission("identity.roles.manage")]
    public async Task<IActionResult> CreateRole([FromBody] CreateRoleCommand command, CancellationToken cancellationToken)
        => (await _mediator.Send(command, cancellationToken)).ToActionResult();

    [HttpPut("{roleId:guid}")]
    [RequirePermission("identity.roles.manage")]
    public async Task<IActionResult> UpdateRole(Guid roleId, [FromBody] UpdateRoleBody body, CancellationToken cancellationToken)
        => (await _mediator.Send(new UpdateRoleCommand(roleId, body.Description), cancellationToken)).ToActionResult();

    [HttpDelete("{roleId:guid}")]
    [RequirePermission("identity.roles.manage")]
    public async Task<IActionResult> DeleteRole(Guid roleId, CancellationToken cancellationToken)
        => (await _mediator.Send(new DeleteRoleCommand(roleId), cancellationToken)).ToActionResult();

    [HttpPost("{roleId:guid}/clone")]
    [RequirePermission("identity.roles.manage")]
    public async Task<IActionResult> CloneRole(Guid roleId, [FromBody] CloneRoleBody body, CancellationToken cancellationToken)
        => (await _mediator.Send(new CloneRoleCommand(roleId, body.NewName), cancellationToken)).ToActionResult();

    [HttpPut("{roleId:guid}/permissions")]
    [RequirePermission("identity.roles.manage")]
    public async Task<IActionResult> AssignPermissions(Guid roleId, [FromBody] AssignPermissionsBody body, CancellationToken cancellationToken)
        => (await _mediator.Send(new AssignRolePermissionsCommand(roleId, body.PermissionIds), cancellationToken)).ToActionResult();

    public sealed record UpdateRoleBody(string? Description);
    public sealed record CloneRoleBody(string NewName);
    public sealed record AssignPermissionsBody(IReadOnlyCollection<Guid> PermissionIds);
}
''')

write("PermissionsController.cs", '''using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Application.Administration.Permissions.Commands;
using EOP.Application.Administration.Permissions.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Admin;

[ApiController]
[Authorize]
[Route("api/admin/permissions")]
public sealed class PermissionsController : ControllerBase
{
    private readonly IMediator _mediator;
    public PermissionsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [RequirePermission("identity.permissions.manage")]
    public async Task<IActionResult> GetPermissions([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null, [FromQuery] string? category = null, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetPermissionsQuery(pageNumber, pageSize, search, category), cancellationToken)).ToActionResult();

    [HttpGet("matrix")]
    [RequirePermission("identity.permissions.manage")]
    public async Task<IActionResult> GetMatrix(CancellationToken cancellationToken)
        => (await _mediator.Send(new GetPermissionMatrixQuery(), cancellationToken)).ToActionResult();

    [HttpGet("groups")]
    [RequirePermission("identity.permission-groups.manage")]
    public async Task<IActionResult> GetGroups([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetPermissionGroupsQuery(pageNumber, pageSize, search), cancellationToken)).ToActionResult();

    [HttpPost]
    [RequirePermission("identity.permissions.manage")]
    public async Task<IActionResult> CreatePermission([FromBody] CreatePermissionCommand command, CancellationToken cancellationToken)
        => (await _mediator.Send(command, cancellationToken)).ToActionResult();

    [HttpPost("groups")]
    [RequirePermission("identity.permission-groups.manage")]
    public async Task<IActionResult> CreateGroup([FromBody] CreatePermissionGroupCommand command, CancellationToken cancellationToken)
        => (await _mediator.Send(command, cancellationToken)).ToActionResult();
}
''')

write("TenantsController.cs", '''using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Application.Administration.Tenants.Commands;
using EOP.Application.Administration.Tenants.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Admin;

[ApiController]
[Authorize]
[Route("api/admin/tenants")]
public sealed class TenantsController : ControllerBase
{
    private readonly IMediator _mediator;
    public TenantsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [RequirePermission("platform.tenants.manage")]
    public async Task<IActionResult> GetTenants([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetTenantsQuery(pageNumber, pageSize, search), cancellationToken)).ToActionResult();

    [HttpGet("{tenantId:guid}")]
    [RequirePermission("platform.tenants.manage")]
    public async Task<IActionResult> GetTenant(Guid tenantId, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetTenantByIdQuery(tenantId), cancellationToken)).ToActionResult();

    [HttpPost]
    [RequirePermission("platform.tenants.manage")]
    public async Task<IActionResult> CreateTenant([FromBody] CreateTenantCommand command, CancellationToken cancellationToken)
        => (await _mediator.Send(command, cancellationToken)).ToActionResult();

    [HttpGet("calendars")]
    [RequirePermission("platform.tenants.manage")]
    public async Task<IActionResult> GetCalendars([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetBusinessCalendarsQuery(pageNumber, pageSize), cancellationToken)).ToActionResult();

    [HttpPost("calendars")]
    [RequirePermission("platform.tenants.manage")]
    public async Task<IActionResult> CreateCalendar([FromBody] CreateBusinessCalendarCommand command, CancellationToken cancellationToken)
        => (await _mediator.Send(command, cancellationToken)).ToActionResult();
}
''')

write("AuditController.cs", '''using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Application.Administration.Audit.Queries;
using EOP.Domain.Identity.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Admin;

[ApiController]
[Authorize]
[Route("api/admin/audit")]
public sealed class AuditController : ControllerBase
{
    private readonly IMediator _mediator;
    public AuditController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [RequirePermission("audit.logs.read")]
    public async Task<IActionResult> GetLogs([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] Guid? userId = null, [FromQuery] AuditAction? action = null, [FromQuery] string? entityType = null, [FromQuery] DateTimeOffset? from = null, [FromQuery] DateTimeOffset? to = null, [FromQuery] string? search = null, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetAuditLogsQuery(pageNumber, pageSize, userId, action, entityType, from, to, search), cancellationToken)).ToActionResult();

    [HttpGet("export")]
    [RequirePermission("audit.logs.export")]
    public async Task<IActionResult> Export([FromQuery] Guid? userId = null, [FromQuery] AuditAction? action = null, [FromQuery] string? entityType = null, [FromQuery] DateTimeOffset? from = null, [FromQuery] DateTimeOffset? to = null, [FromQuery] string? search = null, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new ExportAuditLogsQuery(userId, action, entityType, from, to, search), cancellationToken);
        if (result.IsFailure) return result.ToActionResult();
        return File(result.Value, "text/csv", "audit-logs.csv");
    }

    [HttpGet("users/{userId:guid}/activity")]
    [RequirePermission("audit.logs.read")]
    public async Task<IActionResult> GetUserActivity(Guid userId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetUserActivityQuery(userId, pageNumber, pageSize), cancellationToken)).ToActionResult();
}
''')

write("SettingsController.cs", '''using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Application.Administration.Settings.Commands;
using EOP.Application.Administration.Settings.Queries;
using EOP.Domain.Administration.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Admin;

[ApiController]
[Authorize]
[Route("api/admin/settings")]
public sealed class SettingsController : ControllerBase
{
    private readonly IMediator _mediator;
    public SettingsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [RequirePermission("admin.settings.manage")]
    public async Task<IActionResult> GetSettings([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] SettingCategory? category = null, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetSettingsQuery(pageNumber, pageSize, category), cancellationToken)).ToActionResult();

    [HttpPost]
    [RequirePermission("admin.settings.manage")]
    public async Task<IActionResult> CreateSetting([FromBody] CreateSettingCommand command, CancellationToken cancellationToken)
        => (await _mediator.Send(command, cancellationToken)).ToActionResult();

    [HttpPut("{settingId:guid}")]
    [RequirePermission("admin.settings.manage")]
    public async Task<IActionResult> UpdateSetting(Guid settingId, [FromBody] UpdateSettingBody body, CancellationToken cancellationToken)
        => (await _mediator.Send(new UpdateSettingCommand(settingId, body.Value), cancellationToken)).ToActionResult();

    public sealed record UpdateSettingBody(string Value);
}
''')

write("FilesController.cs", '''using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Application.Administration.Files.Commands;
using EOP.Application.Administration.Files.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Admin;

[ApiController]
[Authorize]
[Route("api/admin/files")]
public sealed class FilesController : ControllerBase
{
    private readonly IMediator _mediator;
    public FilesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [RequirePermission("admin.files.read")]
    public async Task<IActionResult> GetFiles([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] Guid? folderId = null, [FromQuery] string? search = null, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetFilesQuery(pageNumber, pageSize, folderId, search), cancellationToken)).ToActionResult();

    [HttpPost("upload")]
    [RequirePermission("admin.files.manage")]
    public async Task<IActionResult> Upload(IFormFile file, [FromQuery] Guid? folderId, CancellationToken cancellationToken)
    {
        await using var stream = file.OpenReadStream();
        var result = await _mediator.Send(new UploadFileCommand(file.FileName, file.ContentType, stream, folderId), cancellationToken);
        return result.ToActionResult();
    }

    [HttpGet("{fileId:guid}/download")]
    [RequirePermission("admin.files.read")]
    public async Task<IActionResult> Download(Guid fileId, [FromQuery] int? version, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new DownloadFileQuery(fileId, version), cancellationToken);
        if (result.IsFailure) return result.ToActionResult();
        return File(result.Value.Content, result.Value.ContentType, result.Value.FileName);
    }

    [HttpGet("folders")]
    [RequirePermission("admin.files.read")]
    public async Task<IActionResult> GetFolders([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] Guid? parentFolderId = null, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetFoldersQuery(pageNumber, pageSize, parentFolderId), cancellationToken)).ToActionResult();
}
''')

write("NotificationTemplatesController.cs", '''using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Application.Administration.NotificationTemplates.Commands;
using EOP.Application.Administration.NotificationTemplates.Queries;
using EOP.Domain.Administration.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Admin;

[ApiController]
[Authorize]
[Route("api/admin/notification-templates")]
public sealed class NotificationTemplatesController : ControllerBase
{
    private readonly IMediator _mediator;
    public NotificationTemplatesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [RequirePermission("admin.notifications.manage")]
    public async Task<IActionResult> GetTemplates([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] NotificationTemplateType? type = null, [FromQuery] string? search = null, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetNotificationTemplatesQuery(pageNumber, pageSize, type, search), cancellationToken)).ToActionResult();

    [HttpPost]
    [RequirePermission("admin.notifications.manage")]
    public async Task<IActionResult> CreateTemplate([FromBody] CreateNotificationTemplateCommand command, CancellationToken cancellationToken)
        => (await _mediator.Send(command, cancellationToken)).ToActionResult();
}
''')

write("DashboardsController.cs", '''using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Application.Administration.Dashboards.Commands;
using EOP.Application.Administration.Dashboards.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Admin;

[ApiController]
[Authorize]
[Route("api/admin/dashboards")]
public sealed class DashboardsController : ControllerBase
{
    private readonly IMediator _mediator;
    public DashboardsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [RequirePermission("admin.dashboard.manage")]
    public async Task<IActionResult> GetDashboards([FromQuery] Guid? userId, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetDashboardsQuery(userId), cancellationToken)).ToActionResult();

    [HttpGet("{dashboardId:guid}")]
    [RequirePermission("admin.dashboard.manage")]
    public async Task<IActionResult> GetDashboard(Guid dashboardId, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetDashboardByIdQuery(dashboardId), cancellationToken)).ToActionResult();

    [HttpPost]
    [RequirePermission("admin.dashboard.manage")]
    public async Task<IActionResult> CreateDashboard([FromBody] CreateDashboardCommand command, CancellationToken cancellationToken)
        => (await _mediator.Send(command, cancellationToken)).ToActionResult();

    [HttpPost("{dashboardId:guid}/widgets")]
    [RequirePermission("admin.dashboard.manage")]
    public async Task<IActionResult> AddWidget(Guid dashboardId, [FromBody] AddWidgetBody body, CancellationToken cancellationToken)
        => (await _mediator.Send(new AddWidgetCommand(dashboardId, body.WidgetType, body.Title, body.ConfigurationJson, body.DisplayOrder), cancellationToken)).ToActionResult();

    public sealed record AddWidgetBody(string WidgetType, string Title, string ConfigurationJson, int DisplayOrder);
}
''')

print('Controllers created')
