using EOP.Api.Authorization;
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
