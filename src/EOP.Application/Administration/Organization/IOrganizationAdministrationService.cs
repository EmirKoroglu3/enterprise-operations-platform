using EOP.Application.Administration.Common;
using EOP.Application.Administration.Organization.Models;
using EOP.Application.Common.Models;
using EOP.Domain.Organization.Enums;
using EOP.SharedKernel.Results;

namespace EOP.Application.Administration.Organization;

public interface IOrganizationAdministrationService
{
    Task<Result<PaginatedList<BusinessUnitListItemDto>>> GetBusinessUnitsAsync(
        PaginationRequest pagination, string? search, CancellationToken cancellationToken = default);

    Task<Result<BusinessUnitDetailDto>> GetBusinessUnitByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateBusinessUnitAsync(CreateBusinessUnitRequest request, CancellationToken cancellationToken = default);

    Task<Result> UpdateBusinessUnitAsync(Guid id, UpdateBusinessUnitRequest request, CancellationToken cancellationToken = default);

    Task<Result> DeleteBusinessUnitAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Result<PaginatedList<CompanyListItemDto>>> GetCompaniesAsync(
        PaginationRequest pagination, string? search, CancellationToken cancellationToken = default);

    Task<Result<CompanyDetailDto>> GetCompanyByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateCompanyAsync(CreateCompanyRequest request, CancellationToken cancellationToken = default);

    Task<Result> UpdateCompanyAsync(Guid id, UpdateCompanyRequest request, CancellationToken cancellationToken = default);

    Task<Result> DeleteCompanyAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Result<PaginatedList<BranchListItemDto>>> GetBranchesAsync(
        PaginationRequest pagination, Guid? companyId, string? search, CancellationToken cancellationToken = default);

    Task<Result<BranchDetailDto>> GetBranchByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateBranchAsync(CreateBranchRequest request, CancellationToken cancellationToken = default);

    Task<Result> UpdateBranchAsync(Guid id, UpdateBranchRequest request, CancellationToken cancellationToken = default);

    Task<Result> DeleteBranchAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Result<PaginatedList<DepartmentListItemDto>>> GetDepartmentsAsync(
        PaginationRequest pagination, Guid? branchId, string? search, CancellationToken cancellationToken = default);

    Task<Result<DepartmentDetailDto>> GetDepartmentByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateDepartmentAsync(CreateDepartmentRequest request, CancellationToken cancellationToken = default);

    Task<Result> UpdateDepartmentAsync(Guid id, UpdateDepartmentRequest request, CancellationToken cancellationToken = default);

    Task<Result> DeleteDepartmentAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Result<PaginatedList<TeamListItemDto>>> GetTeamsAsync(
        PaginationRequest pagination, Guid? departmentId, string? search, CancellationToken cancellationToken = default);

    Task<Result<TeamDetailDto>> GetTeamByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateTeamAsync(CreateTeamRequest request, CancellationToken cancellationToken = default);

    Task<Result> UpdateTeamAsync(Guid id, UpdateTeamRequest request, CancellationToken cancellationToken = default);

    Task<Result> DeleteTeamAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Result<PaginatedList<PositionListItemDto>>> GetPositionsAsync(
        PaginationRequest pagination, string? search, CancellationToken cancellationToken = default);

    Task<Result<PositionDetailDto>> GetPositionByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreatePositionAsync(CreatePositionRequest request, CancellationToken cancellationToken = default);

    Task<Result> UpdatePositionAsync(Guid id, UpdatePositionRequest request, CancellationToken cancellationToken = default);

    Task<Result> DeletePositionAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Result<OrganizationTreeDto>> GetOrganizationTreeAsync(CancellationToken cancellationToken = default);

    Task<Result> MoveUserOrganizationAsync(MoveUserOrganizationRequest request, CancellationToken cancellationToken = default);
}
