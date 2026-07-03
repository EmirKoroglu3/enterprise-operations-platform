using EOP.Api.Authorization;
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

    [HttpGet("by-key")]
    [RequirePermission("admin.settings.manage")]
    public async Task<IActionResult> GetSettingByKey([FromQuery] SettingCategory category, [FromQuery] string key, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetSettingByKeyQuery(category, key), cancellationToken)).ToActionResult();

    [HttpPost]
    [RequirePermission("admin.settings.manage")]
    public async Task<IActionResult> CreateSetting([FromBody] CreateSettingCommand command, CancellationToken cancellationToken)
        => (await _mediator.Send(command, cancellationToken)).ToActionResult();

    [HttpPut("{settingId:guid}")]
    [RequirePermission("admin.settings.manage")]
    public async Task<IActionResult> UpdateSetting(Guid settingId, [FromBody] UpdateSettingBody body, CancellationToken cancellationToken)
        => (await _mediator.Send(new UpdateSettingCommand(settingId, body.Value), cancellationToken)).ToActionResult();

    [HttpDelete("{settingId:guid}")]
    [RequirePermission("admin.settings.manage")]
    public async Task<IActionResult> DeleteSetting(Guid settingId, CancellationToken cancellationToken)
        => (await _mediator.Send(new DeleteSettingCommand(settingId), cancellationToken)).ToActionResult();

    public sealed record UpdateSettingBody(string Value);
}
