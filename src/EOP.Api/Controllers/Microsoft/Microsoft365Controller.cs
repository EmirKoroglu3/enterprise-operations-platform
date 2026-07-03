using EOP.Application.Administration.Common;
using EOP.Application.Microsoft;
using EOP.Application.Microsoft.Models;
using EOP.Domain.Microsoft.Enums;
using EOP.Api.Authorization;
using EOP.Api.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Microsoft;

[ApiController]
[Authorize]
[Route("api/microsoft")]
[Tags("Microsoft 365")]
public sealed class Microsoft365Controller : ControllerBase
{
    private readonly IMediator _mediator;

    public Microsoft365Controller(IMediator mediator) => _mediator = mediator;

    // Configuration

    [HttpGet("config")]
    [RequirePermission("microsoft.read")]
    public async Task<IActionResult> GetConfig(CancellationToken ct)
        => (await _mediator.Send(new GetMicrosoftTenantConfigQuery(), ct)).ToActionResult();

    [HttpPut("config")]
    [RequirePermission("microsoft.admin")]
    public async Task<IActionResult> UpsertConfig([FromBody] UpsertMicrosoftTenantConfigRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new UpsertMicrosoftTenantConfigCommand(body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    // OAuth / connections

    [HttpGet("connect/authorize")]
    [RequirePermission("microsoft.connect")]
    public async Task<IActionResult> GetAuthorizationUrl(CancellationToken ct)
        => (await _mediator.Send(new GetMicrosoftAuthorizationUrlQuery(), ct)).ToActionResult();

    [HttpPost("connect/callback")]
    [RequirePermission("microsoft.connect")]
    public async Task<IActionResult> CompleteConnection([FromBody] MicrosoftConnectCallbackRequest body, CancellationToken ct)
        => (await _mediator.Send(new CompleteMicrosoftConnectionCommand(body), ct)).ToActionResult();

    [HttpGet("connections")]
    [RequirePermission("microsoft.read")]
    public async Task<IActionResult> GetMyConnections(CancellationToken ct)
        => (await _mediator.Send(new GetMyMicrosoftConnectionsQuery(), ct)).ToActionResult();

    [HttpDelete("connections/{connectionId:guid}")]
    [RequirePermission("microsoft.connect")]
    public async Task<IActionResult> Disconnect(Guid connectionId, CancellationToken ct)
        => (await _mediator.Send(new DisconnectMicrosoftConnectionCommand(connectionId), ct)).ToActionResult();

    [HttpPost("connections/{connectionId:guid}/refresh")]
    [RequirePermission("microsoft.connect")]
    public async Task<IActionResult> RefreshConnection(Guid connectionId, CancellationToken ct)
        => (await _mediator.Send(new RefreshMicrosoftConnectionCommand(connectionId), ct)).ToActionResult();

    [HttpPost("connections/{connectionId:guid}/default")]
    [RequirePermission("microsoft.connect")]
    public async Task<IActionResult> SetDefaultConnection(Guid connectionId, CancellationToken ct)
        => (await _mediator.Send(new SetDefaultMicrosoftConnectionCommand(connectionId), ct)).ToActionResult();

    // Dashboard & monitoring

    [HttpGet("dashboard")]
    [RequirePermission("microsoft.read")]
    public async Task<IActionResult> GetDashboard(CancellationToken ct)
        => (await _mediator.Send(new GetMicrosoftDashboardQuery(), ct)).ToActionResult();

    [HttpGet("health")]
    [RequirePermission("microsoft.read")]
    public async Task<IActionResult> GetProviderHealth(CancellationToken ct)
        => (await _mediator.Send(new GetMicrosoftProviderHealthQuery(), ct)).ToActionResult();

    [HttpPost("health/refresh")]
    [RequirePermission("microsoft.admin")]
    public async Task<IActionResult> RefreshProviderHealth(CancellationToken ct)
        => (await _mediator.Send(new RefreshMicrosoftProviderHealthCommand(), ct)).ToActionResult();

    [HttpGet("api-logs")]
    [RequirePermission("microsoft.admin")]
    public async Task<IActionResult> SearchApiLogs(
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20,
        [FromQuery] MicrosoftProviderKind? provider = null,
        [FromQuery] MicrosoftApiCallStatus? status = null,
        CancellationToken ct = default)
        => (await _mediator.Send(new SearchMicrosoftApiLogsQuery(
            new PaginationRequest(pageNumber, pageSize),
            new MicrosoftApiLogSearchFilter(provider, status)), ct)).ToActionResult();

    [HttpGet("sync-jobs")]
    [RequirePermission("microsoft.admin")]
    public async Task<IActionResult> SearchSyncJobs(
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20,
        [FromQuery] MicrosoftProviderKind? provider = null,
        [FromQuery] MicrosoftSyncStatus? status = null,
        CancellationToken ct = default)
        => (await _mediator.Send(new SearchMicrosoftSyncJobsQuery(
            new PaginationRequest(pageNumber, pageSize),
            new MicrosoftSyncSearchFilter(provider, status)), ct)).ToActionResult();

    [HttpPost("sync")]
    [RequirePermission("microsoft.sync")]
    public async Task<IActionResult> TriggerSync([FromBody] TriggerMicrosoftSyncRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new TriggerMicrosoftSyncCommand(body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    // Teams

    [HttpPost("teams/chat")]
    [RequirePermission("microsoft.manage")]
    public async Task<IActionResult> SendTeamsChat([FromBody] SendTeamsChatMessageRequest body, CancellationToken ct)
        => (await _mediator.Send(new SendTeamsChatMessageCommand(body), ct)).ToActionResult();

    [HttpPost("teams/channel")]
    [RequirePermission("microsoft.manage")]
    public async Task<IActionResult> SendTeamsChannel([FromBody] SendTeamsChannelMessageRequest body, CancellationToken ct)
        => (await _mediator.Send(new SendTeamsChannelMessageCommand(body), ct)).ToActionResult();

    [HttpPost("teams/notify")]
    [RequirePermission("microsoft.manage")]
    public async Task<IActionResult> SendTeamsNotification([FromBody] SendTeamsNotificationRequest body, CancellationToken ct)
        => (await _mediator.Send(new SendTeamsNotificationCommand(body), ct)).ToActionResult();

    // Outlook

    [HttpPost("outlook/meetings/{meetingId:guid}/sync")]
    [RequirePermission("microsoft.sync")]
    public async Task<IActionResult> SyncMeetingToOutlook(Guid meetingId, CancellationToken ct)
    {
        var result = await _mediator.Send(new SyncMeetingToOutlookCommand(new SyncMeetingToOutlookRequest(meetingId)), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    // Exchange

    [HttpPost("exchange/mail")]
    [RequirePermission("microsoft.manage")]
    public async Task<IActionResult> QueueMail([FromBody] QueueExchangeMailRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new QueueExchangeMailCommand(body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpGet("exchange/mail-queue")]
    [RequirePermission("microsoft.admin")]
    public async Task<IActionResult> SearchMailQueue(
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => (await _mediator.Send(new SearchMicrosoftMailQueueQuery(new PaginationRequest(pageNumber, pageSize)), ct)).ToActionResult();

    // SharePoint / OneDrive

    [HttpPost("sharepoint/sync")]
    [RequirePermission("microsoft.sync")]
    public async Task<IActionResult> TriggerSharePointSync([FromBody] SharePointSyncTriggerRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new TriggerSharePointSyncCommand(body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPost("onedrive/sync")]
    [RequirePermission("microsoft.sync")]
    public async Task<IActionResult> TriggerOneDriveSync([FromBody] OneDriveSyncTriggerRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new TriggerOneDriveSyncCommand(body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }
}
