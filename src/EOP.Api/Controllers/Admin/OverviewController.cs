using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Application.Administration.Overview.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Admin;

[ApiController]
[Authorize]
[Route("api/admin/overview")]
public sealed class OverviewController : ControllerBase
{
    private readonly IMediator _mediator;
    public OverviewController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [RequirePermission("identity.users.read")]
    public async Task<IActionResult> GetOverview(CancellationToken cancellationToken)
        => (await _mediator.Send(new GetAdminOverviewQuery(), cancellationToken)).ToActionResult();
}
