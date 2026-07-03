using EOP.Api.Authorization;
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
