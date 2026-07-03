using EOP.Api.Authorization;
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

    [HttpGet("catalog")]
    [RequirePermission("identity.permissions.manage")]
    public async Task<IActionResult> GetCatalog(CancellationToken cancellationToken)
        => (await _mediator.Send(new GetPermissionCatalogQuery(), cancellationToken)).ToActionResult();

    [HttpGet("matrix")]
    [RequirePermission("identity.permissions.manage")]
    public async Task<IActionResult> GetMatrix(CancellationToken cancellationToken)
        => (await _mediator.Send(new GetPermissionMatrixQuery(), cancellationToken)).ToActionResult();

    [HttpGet("groups")]
    [RequirePermission("identity.permission-groups.manage")]
    public async Task<IActionResult> GetGroups([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetPermissionGroupsQuery(pageNumber, pageSize, search), cancellationToken)).ToActionResult();

    [HttpGet("groups/{groupId:guid}")]
    [RequirePermission("identity.permission-groups.manage")]
    public async Task<IActionResult> GetGroup(Guid groupId, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetPermissionGroupByIdQuery(groupId), cancellationToken)).ToActionResult();

    [HttpPost]
    [RequirePermission("identity.permissions.manage")]
    public async Task<IActionResult> CreatePermission([FromBody] CreatePermissionCommand command, CancellationToken cancellationToken)
        => (await _mediator.Send(command, cancellationToken)).ToActionResult();

    [HttpPost("groups")]
    [RequirePermission("identity.permission-groups.manage")]
    public async Task<IActionResult> CreateGroup([FromBody] CreatePermissionGroupCommand command, CancellationToken cancellationToken)
        => (await _mediator.Send(command, cancellationToken)).ToActionResult();

    [HttpGet("{permissionId:guid}")]
    [RequirePermission("identity.permissions.manage")]
    public async Task<IActionResult> GetPermission(Guid permissionId, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetPermissionByIdQuery(permissionId), cancellationToken)).ToActionResult();

    [HttpPut("{permissionId:guid}")]
    [RequirePermission("identity.permissions.manage")]
    public async Task<IActionResult> UpdatePermission(Guid permissionId, [FromBody] UpdatePermissionBody body, CancellationToken cancellationToken)
        => (await _mediator.Send(new UpdatePermissionCommand(permissionId, body.Description, body.Category), cancellationToken)).ToActionResult();

    [HttpDelete("{permissionId:guid}")]
    [RequirePermission("identity.permissions.manage")]
    public async Task<IActionResult> DeletePermission(Guid permissionId, CancellationToken cancellationToken)
        => (await _mediator.Send(new DeletePermissionCommand(permissionId), cancellationToken)).ToActionResult();

    [HttpPut("groups/{groupId:guid}")]
    [RequirePermission("identity.permission-groups.manage")]
    public async Task<IActionResult> UpdateGroup(Guid groupId, [FromBody] UpdatePermissionGroupBody body, CancellationToken cancellationToken)
        => (await _mediator.Send(new UpdatePermissionGroupCommand(groupId, body.Name, body.Description, body.PermissionIds), cancellationToken)).ToActionResult();

    [HttpDelete("groups/{groupId:guid}")]
    [RequirePermission("identity.permission-groups.manage")]
    public async Task<IActionResult> DeleteGroup(Guid groupId, CancellationToken cancellationToken)
        => (await _mediator.Send(new DeletePermissionGroupCommand(groupId), cancellationToken)).ToActionResult();

    public sealed record UpdatePermissionBody(string Description, string? Category);
    public sealed record UpdatePermissionGroupBody(string Name, string? Description, IReadOnlyCollection<Guid> PermissionIds);
}
