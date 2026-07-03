using EOP.Api.Authorization;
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

    [HttpGet("business-units/{id:guid}")]
    [RequirePermission("organization.structure.read")]
    public async Task<IActionResult> GetBusinessUnit(Guid id, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetBusinessUnitByIdQuery(id), cancellationToken)).ToActionResult();

    [HttpPost("business-units")]
    [RequirePermission("organization.structure.manage")]
    public async Task<IActionResult> CreateBusinessUnit([FromBody] CreateBusinessUnitCommand command, CancellationToken cancellationToken)
        => (await _mediator.Send(command, cancellationToken)).ToActionResult();

    [HttpPut("business-units/{id:guid}")]
    [RequirePermission("organization.structure.manage")]
    public async Task<IActionResult> UpdateBusinessUnit(Guid id, [FromBody] UpdateBusinessUnitBody body, CancellationToken cancellationToken)
        => (await _mediator.Send(new UpdateBusinessUnitCommand(id, body.Name), cancellationToken)).ToActionResult();

    [HttpDelete("business-units/{id:guid}")]
    [RequirePermission("organization.structure.manage")]
    public async Task<IActionResult> DeleteBusinessUnit(Guid id, CancellationToken cancellationToken)
        => (await _mediator.Send(new DeleteBusinessUnitCommand(id), cancellationToken)).ToActionResult();

    [HttpGet("companies")]
    [RequirePermission("organization.structure.read")]
    public async Task<IActionResult> GetCompanies([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetCompaniesQuery(pageNumber, pageSize, search), cancellationToken)).ToActionResult();

    [HttpGet("companies/{id:guid}")]
    [RequirePermission("organization.structure.read")]
    public async Task<IActionResult> GetCompany(Guid id, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetCompanyByIdQuery(id), cancellationToken)).ToActionResult();

    [HttpPost("companies")]
    [RequirePermission("organization.structure.manage")]
    public async Task<IActionResult> CreateCompany([FromBody] CreateCompanyCommand command, CancellationToken cancellationToken)
        => (await _mediator.Send(command, cancellationToken)).ToActionResult();

    [HttpPut("companies/{id:guid}")]
    [RequirePermission("organization.structure.manage")]
    public async Task<IActionResult> UpdateCompany(Guid id, [FromBody] UpdateCompanyBody body, CancellationToken cancellationToken)
        => (await _mediator.Send(new UpdateCompanyCommand(id, body.Name), cancellationToken)).ToActionResult();

    [HttpDelete("companies/{id:guid}")]
    [RequirePermission("organization.structure.manage")]
    public async Task<IActionResult> DeleteCompany(Guid id, CancellationToken cancellationToken)
        => (await _mediator.Send(new DeleteCompanyCommand(id), cancellationToken)).ToActionResult();

    [HttpGet("branches")]
    [RequirePermission("organization.structure.read")]
    public async Task<IActionResult> GetBranches([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] Guid? companyId = null, [FromQuery] string? search = null, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetBranchesQuery(pageNumber, pageSize, companyId, search), cancellationToken)).ToActionResult();

    [HttpGet("branches/{id:guid}")]
    [RequirePermission("organization.structure.read")]
    public async Task<IActionResult> GetBranch(Guid id, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetBranchByIdQuery(id), cancellationToken)).ToActionResult();

    [HttpPost("branches")]
    [RequirePermission("organization.structure.manage")]
    public async Task<IActionResult> CreateBranch([FromBody] CreateBranchCommand command, CancellationToken cancellationToken)
        => (await _mediator.Send(command, cancellationToken)).ToActionResult();

    [HttpPut("branches/{id:guid}")]
    [RequirePermission("organization.structure.manage")]
    public async Task<IActionResult> UpdateBranch(Guid id, [FromBody] UpdateBranchBody body, CancellationToken cancellationToken)
        => (await _mediator.Send(new UpdateBranchCommand(id, body.Name, body.Address), cancellationToken)).ToActionResult();

    [HttpDelete("branches/{id:guid}")]
    [RequirePermission("organization.structure.manage")]
    public async Task<IActionResult> DeleteBranch(Guid id, CancellationToken cancellationToken)
        => (await _mediator.Send(new DeleteBranchCommand(id), cancellationToken)).ToActionResult();

    [HttpGet("departments")]
    [RequirePermission("organization.structure.read")]
    public async Task<IActionResult> GetDepartments([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] Guid? branchId = null, [FromQuery] string? search = null, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetDepartmentsQuery(pageNumber, pageSize, branchId, search), cancellationToken)).ToActionResult();

    [HttpGet("departments/{id:guid}")]
    [RequirePermission("organization.structure.read")]
    public async Task<IActionResult> GetDepartment(Guid id, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetDepartmentByIdQuery(id), cancellationToken)).ToActionResult();

    [HttpPost("departments")]
    [RequirePermission("organization.structure.manage")]
    public async Task<IActionResult> CreateDepartment([FromBody] CreateDepartmentCommand command, CancellationToken cancellationToken)
        => (await _mediator.Send(command, cancellationToken)).ToActionResult();

    [HttpPut("departments/{id:guid}")]
    [RequirePermission("organization.structure.manage")]
    public async Task<IActionResult> UpdateDepartment(Guid id, [FromBody] UpdateDepartmentBody body, CancellationToken cancellationToken)
        => (await _mediator.Send(new UpdateDepartmentCommand(id, body.Name), cancellationToken)).ToActionResult();

    [HttpDelete("departments/{id:guid}")]
    [RequirePermission("organization.structure.manage")]
    public async Task<IActionResult> DeleteDepartment(Guid id, CancellationToken cancellationToken)
        => (await _mediator.Send(new DeleteDepartmentCommand(id), cancellationToken)).ToActionResult();

    [HttpGet("teams")]
    [RequirePermission("organization.structure.read")]
    public async Task<IActionResult> GetTeams([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] Guid? departmentId = null, [FromQuery] string? search = null, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetTeamsQuery(pageNumber, pageSize, departmentId, search), cancellationToken)).ToActionResult();

    [HttpGet("teams/{id:guid}")]
    [RequirePermission("organization.structure.read")]
    public async Task<IActionResult> GetTeam(Guid id, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetTeamByIdQuery(id), cancellationToken)).ToActionResult();

    [HttpPost("teams")]
    [RequirePermission("organization.structure.manage")]
    public async Task<IActionResult> CreateTeam([FromBody] CreateTeamCommand command, CancellationToken cancellationToken)
        => (await _mediator.Send(command, cancellationToken)).ToActionResult();

    [HttpPut("teams/{id:guid}")]
    [RequirePermission("organization.structure.manage")]
    public async Task<IActionResult> UpdateTeam(Guid id, [FromBody] UpdateTeamBody body, CancellationToken cancellationToken)
        => (await _mediator.Send(new UpdateTeamCommand(id, body.Name), cancellationToken)).ToActionResult();

    [HttpDelete("teams/{id:guid}")]
    [RequirePermission("organization.structure.manage")]
    public async Task<IActionResult> DeleteTeam(Guid id, CancellationToken cancellationToken)
        => (await _mediator.Send(new DeleteTeamCommand(id), cancellationToken)).ToActionResult();

    [HttpGet("positions")]
    [RequirePermission("organization.structure.read")]
    public async Task<IActionResult> GetPositions([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetPositionsQuery(pageNumber, pageSize, search), cancellationToken)).ToActionResult();

    [HttpGet("positions/{id:guid}")]
    [RequirePermission("organization.structure.read")]
    public async Task<IActionResult> GetPosition(Guid id, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetPositionByIdQuery(id), cancellationToken)).ToActionResult();

    [HttpPost("positions")]
    [RequirePermission("organization.structure.manage")]
    public async Task<IActionResult> CreatePosition([FromBody] CreatePositionCommand command, CancellationToken cancellationToken)
        => (await _mediator.Send(command, cancellationToken)).ToActionResult();

    [HttpPut("positions/{id:guid}")]
    [RequirePermission("organization.structure.manage")]
    public async Task<IActionResult> UpdatePosition(Guid id, [FromBody] UpdatePositionBody body, CancellationToken cancellationToken)
        => (await _mediator.Send(new UpdatePositionCommand(id, body.Title), cancellationToken)).ToActionResult();

    [HttpDelete("positions/{id:guid}")]
    [RequirePermission("organization.structure.manage")]
    public async Task<IActionResult> DeletePosition(Guid id, CancellationToken cancellationToken)
        => (await _mediator.Send(new DeletePositionCommand(id), cancellationToken)).ToActionResult();

    [HttpPost("users/move")]
    [RequirePermission("organization.structure.manage")]
    public async Task<IActionResult> MoveUser([FromBody] MoveUserOrganizationCommand command, CancellationToken cancellationToken)
        => (await _mediator.Send(command, cancellationToken)).ToActionResult();

    public sealed record UpdateBusinessUnitBody(string Name);
    public sealed record UpdateCompanyBody(string Name);
    public sealed record UpdateBranchBody(string Name, string? Address);
    public sealed record UpdateDepartmentBody(string Name);
    public sealed record UpdateTeamBody(string Name);
    public sealed record UpdatePositionBody(string Title);
}
