using EOP.Domain.Organization.Enums;

namespace EOP.Application.Administration.Organization.Models;

public sealed record BusinessUnitListItemDto(Guid Id, string Name, string Code, OrganizationEntityStatus Status);

public sealed record BusinessUnitDetailDto(
    Guid Id, string Name, string Code, OrganizationEntityStatus Status, Guid? ParentBusinessUnitId);

public sealed record CreateBusinessUnitRequest(string Name, string Code, Guid? ParentBusinessUnitId = null);

public sealed record UpdateBusinessUnitRequest(string Name);

public sealed record CompanyListItemDto(Guid Id, string Name, string Code, OrganizationEntityStatus Status, Guid? BusinessUnitId);

public sealed record CompanyDetailDto(
    Guid Id, string Name, string Code, OrganizationEntityStatus Status, Guid? BusinessUnitId);

public sealed record CreateCompanyRequest(string Name, string Code, Guid? BusinessUnitId = null);

public sealed record UpdateCompanyRequest(string Name);

public sealed record BranchListItemDto(
    Guid Id, Guid CompanyId, string Name, string Code, OrganizationEntityStatus Status);

public sealed record BranchDetailDto(
    Guid Id, Guid CompanyId, string Name, string Code, string? Address, OrganizationEntityStatus Status);

public sealed record CreateBranchRequest(Guid CompanyId, string Name, string Code, string? Address = null);

public sealed record UpdateBranchRequest(string Name, string? Address);

public sealed record DepartmentListItemDto(
    Guid Id, Guid BranchId, Guid? ParentDepartmentId, string Name, string Code, string Path, int Depth);

public sealed record DepartmentDetailDto(
    Guid Id, Guid BranchId, Guid? ParentDepartmentId, string Name, string Code, string Path, int Depth);

public sealed record CreateDepartmentRequest(
    Guid BranchId, string Name, string Code, Guid? ParentDepartmentId = null);

public sealed record UpdateDepartmentRequest(string Name);

public sealed record TeamListItemDto(Guid Id, Guid DepartmentId, string Name, string Code, OrganizationEntityStatus Status);

public sealed record TeamDetailDto(
    Guid Id, Guid DepartmentId, string Name, string Code, OrganizationEntityStatus Status);

public sealed record CreateTeamRequest(Guid DepartmentId, string Name, string Code);

public sealed record UpdateTeamRequest(string Name);

public sealed record PositionListItemDto(Guid Id, string Title, string Code, OrganizationEntityStatus Status, Guid? DepartmentId);

public sealed record PositionDetailDto(
    Guid Id, string Title, string Code, OrganizationEntityStatus Status, Guid? DepartmentId);

public sealed record CreatePositionRequest(string Title, string Code, Guid? DepartmentId = null);

public sealed record UpdatePositionRequest(string Title);

public sealed record OrganizationTreeNodeDto(
    Guid Id,
    string Type,
    string Name,
    string Code,
    IReadOnlyList<OrganizationTreeNodeDto> Children);

public sealed record OrganizationTreeDto(IReadOnlyList<OrganizationTreeNodeDto> Roots);

public sealed record MoveUserOrganizationRequest(
    Guid UserId,
    Guid? BusinessUnitId,
    Guid? CompanyId,
    Guid? BranchId,
    Guid? DepartmentId,
    Guid? TeamId,
    Guid? PositionId);
