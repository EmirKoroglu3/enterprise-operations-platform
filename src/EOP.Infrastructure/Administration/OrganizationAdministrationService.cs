using EOP.Application.Administration.Common;
using EOP.Application.Administration.Organization;
using EOP.Application.Administration.Organization.Models;
using EOP.Application.Common.Models;
using EOP.BuildingBlocks.Context;
using EOP.BuildingBlocks.Persistence;
using EOP.BuildingBlocks.Time;
using EOP.Domain.Administration.Entities;
using EOP.Domain.Organization.Entities;
using EOP.Domain.Organization.Enums;
using EOP.Infrastructure.Persistence;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Results;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Administration;

internal sealed class OrganizationAdministrationService : IOrganizationAdministrationService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public OrganizationAdministrationService(
        ApplicationDbContext dbContext,
        ITenantContext tenantContext,
        ICurrentUserContext currentUserContext,
        IDateTimeProvider dateTimeProvider,
        IUnitOfWork unitOfWork)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
        _dateTimeProvider = dateTimeProvider;
        _unitOfWork = unitOfWork;
    }

    public Task<Result<PaginatedList<BusinessUnitListItemDto>>> GetBusinessUnitsAsync(
        PaginationRequest pagination, string? search, CancellationToken cancellationToken = default) =>
        GetPagedAsync(
            _dbContext.BusinessUnits,
            search,
            entity => entity.Name,
            entity => new BusinessUnitListItemDto(entity.Id, entity.Name, entity.Code, entity.Status),
            pagination,
            cancellationToken);

    public async Task<Result<BusinessUnitDetailDto>> GetBusinessUnitByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await FindAsync(_dbContext.BusinessUnits, id, cancellationToken);
        return entity is null
            ? NotFound<BusinessUnitDetailDto>()
            : Result.Success(new BusinessUnitDetailDto(entity.Id, entity.Name, entity.Code, entity.Status, entity.ParentBusinessUnitId));
    }

    public async Task<Result<Guid>> CreateBusinessUnitAsync(CreateBusinessUnitRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out var tenantId, out var userId, out var error))
        {
            return Result.Failure<Guid>(error);
        }

        var entity = BusinessUnit.Create(
            tenantId, request.Name, request.Code, userId, _dateTimeProvider.UtcNow, request.ParentBusinessUnitId);
        await _dbContext.BusinessUnits.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(entity.Id);
    }

    public async Task<Result> UpdateBusinessUnitAsync(Guid id, UpdateBusinessUnitRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out _, out var userId, out var error))
        {
            return Result.Failure(error);
        }

        var entity = await FindAsync(_dbContext.BusinessUnits, id, cancellationToken);
        if (entity is null)
        {
            return NotFound();
        }

        entity.Rename(request.Name, userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> DeleteBusinessUnitAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out _, out var userId, out var error))
        {
            return Result.Failure(error);
        }

        var entity = await FindAsync(_dbContext.BusinessUnits, id, cancellationToken);
        if (entity is null)
        {
            return NotFound();
        }

        entity.Deactivate(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public Task<Result<PaginatedList<CompanyListItemDto>>> GetCompaniesAsync(
        PaginationRequest pagination, string? search, CancellationToken cancellationToken = default) =>
        GetPagedAsync(
            _dbContext.Companies,
            search,
            entity => entity.Name,
            entity => new CompanyListItemDto(entity.Id, entity.Name, entity.Code, entity.Status, entity.BusinessUnitId),
            pagination,
            cancellationToken);

    public async Task<Result<CompanyDetailDto>> GetCompanyByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await FindAsync(_dbContext.Companies, id, cancellationToken);
        return entity is null
            ? NotFound<CompanyDetailDto>()
            : Result.Success(new CompanyDetailDto(entity.Id, entity.Name, entity.Code, entity.Status, entity.BusinessUnitId));
    }

    public async Task<Result<Guid>> CreateCompanyAsync(CreateCompanyRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out var tenantId, out var userId, out var error))
        {
            return Result.Failure<Guid>(error);
        }

        var entity = Company.Create(
            tenantId, request.Name, request.Code, userId, _dateTimeProvider.UtcNow, request.BusinessUnitId);
        await _dbContext.Companies.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(entity.Id);
    }

    public async Task<Result> UpdateCompanyAsync(Guid id, UpdateCompanyRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out _, out var userId, out var error))
        {
            return Result.Failure(error);
        }

        var entity = await FindAsync(_dbContext.Companies, id, cancellationToken);
        if (entity is null)
        {
            return NotFound();
        }

        entity.Rename(request.Name, userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> DeleteCompanyAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out _, out var userId, out var error))
        {
            return Result.Failure(error);
        }

        var entity = await FindAsync(_dbContext.Companies, id, cancellationToken);
        if (entity is null)
        {
            return NotFound();
        }

        entity.Deactivate(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result<PaginatedList<BranchListItemDto>>> GetBranchesAsync(
        PaginationRequest pagination, Guid? companyId, string? search, CancellationToken cancellationToken = default)
    {
        if (!TryGetTenant(out _))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<BranchListItemDto>>();
        }

        var query = _dbContext.Branches.AsQueryable();
        if (companyId.HasValue)
        {
            query = query.Where(branch => branch.CompanyId == companyId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(branch => branch.Name.ToLower().Contains(term) || branch.Code.ToLower().Contains(term));
        }

        var projected = query.OrderBy(branch => branch.Name)
            .Select(branch => new BranchListItemDto(branch.Id, branch.CompanyId, branch.Name, branch.Code, branch.Status));
        return Result.Success(await projected.ToPaginatedListAsync(pagination, cancellationToken));
    }

    public async Task<Result<BranchDetailDto>> GetBranchByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await FindAsync(_dbContext.Branches, id, cancellationToken);
        return entity is null
            ? NotFound<BranchDetailDto>()
            : Result.Success(new BranchDetailDto(entity.Id, entity.CompanyId, entity.Name, entity.Code, entity.Address, entity.Status));
    }

    public async Task<Result<Guid>> CreateBranchAsync(CreateBranchRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out var tenantId, out var userId, out var error))
        {
            return Result.Failure<Guid>(error);
        }

        var entity = Branch.Create(
            tenantId, request.CompanyId, request.Name, request.Code, userId, _dateTimeProvider.UtcNow, request.Address);
        await _dbContext.Branches.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(entity.Id);
    }

    public async Task<Result> UpdateBranchAsync(Guid id, UpdateBranchRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out _, out var userId, out var error))
        {
            return Result.Failure(error);
        }

        var entity = await FindAsync(_dbContext.Branches, id, cancellationToken);
        if (entity is null)
        {
            return NotFound();
        }

        entity.UpdateDetails(request.Name, request.Address, userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> DeleteBranchAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out _, out var userId, out var error))
        {
            return Result.Failure(error);
        }

        var entity = await FindAsync(_dbContext.Branches, id, cancellationToken);
        if (entity is null)
        {
            return NotFound();
        }

        entity.Deactivate(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result<PaginatedList<DepartmentListItemDto>>> GetDepartmentsAsync(
        PaginationRequest pagination, Guid? branchId, string? search, CancellationToken cancellationToken = default)
    {
        if (!TryGetTenant(out _))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<DepartmentListItemDto>>();
        }

        var query = _dbContext.Departments.AsQueryable();
        if (branchId.HasValue)
        {
            query = query.Where(department => department.BranchId == branchId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(department => department.Name.ToLower().Contains(term) || department.Code.ToLower().Contains(term));
        }

        var projected = query.OrderBy(department => department.Path)
            .Select(department => new DepartmentListItemDto(
                department.Id, department.BranchId, department.ParentDepartmentId,
                department.Name, department.Code, department.Path, department.Depth));
        return Result.Success(await projected.ToPaginatedListAsync(pagination, cancellationToken));
    }

    public async Task<Result<DepartmentDetailDto>> GetDepartmentByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await FindAsync(_dbContext.Departments, id, cancellationToken);
        return entity is null
            ? NotFound<DepartmentDetailDto>()
            : Result.Success(new DepartmentDetailDto(
                entity.Id, entity.BranchId, entity.ParentDepartmentId,
                entity.Name, entity.Code, entity.Path, entity.Depth));
    }

    public async Task<Result<Guid>> CreateDepartmentAsync(CreateDepartmentRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out var tenantId, out var userId, out var error))
        {
            return Result.Failure<Guid>(error);
        }

        string? parentPath = null;
        var parentDepth = 0;
        if (request.ParentDepartmentId.HasValue)
        {
            var parent = await FindAsync(_dbContext.Departments, request.ParentDepartmentId.Value, cancellationToken);
            if (parent is null)
            {
                return Result.Failure<Guid>(Error.NotFound("Admin.Organization.NotFound", "Parent department was not found."));
            }

            parentPath = parent.Path;
            parentDepth = parent.Depth;
        }

        var entity = Department.Create(
            tenantId, request.BranchId, request.Name, request.Code, userId, _dateTimeProvider.UtcNow,
            request.ParentDepartmentId, parentPath, parentDepth);
        await _dbContext.Departments.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(entity.Id);
    }

    public async Task<Result> UpdateDepartmentAsync(Guid id, UpdateDepartmentRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out _, out var userId, out var error))
        {
            return Result.Failure(error);
        }

        var entity = await FindAsync(_dbContext.Departments, id, cancellationToken);
        if (entity is null)
        {
            return NotFound();
        }

        entity.Rename(request.Name, userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> DeleteDepartmentAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out _, out var userId, out var error))
        {
            return Result.Failure(error);
        }

        var entity = await FindAsync(_dbContext.Departments, id, cancellationToken);
        if (entity is null)
        {
            return NotFound();
        }

        entity.Deactivate(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result<PaginatedList<TeamListItemDto>>> GetTeamsAsync(
        PaginationRequest pagination, Guid? departmentId, string? search, CancellationToken cancellationToken = default)
    {
        if (!TryGetTenant(out _))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<TeamListItemDto>>();
        }

        var query = _dbContext.Teams.AsQueryable();
        if (departmentId.HasValue)
        {
            query = query.Where(team => team.DepartmentId == departmentId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(team => team.Name.ToLower().Contains(term) || team.Code.ToLower().Contains(term));
        }

        var projected = query.OrderBy(team => team.Name)
            .Select(team => new TeamListItemDto(team.Id, team.DepartmentId, team.Name, team.Code, team.Status));
        return Result.Success(await projected.ToPaginatedListAsync(pagination, cancellationToken));
    }

    public async Task<Result<TeamDetailDto>> GetTeamByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await FindAsync(_dbContext.Teams, id, cancellationToken);
        return entity is null
            ? NotFound<TeamDetailDto>()
            : Result.Success(new TeamDetailDto(entity.Id, entity.DepartmentId, entity.Name, entity.Code, entity.Status));
    }

    public async Task<Result<Guid>> CreateTeamAsync(CreateTeamRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out var tenantId, out var userId, out var error))
        {
            return Result.Failure<Guid>(error);
        }

        var entity = Team.Create(tenantId, request.DepartmentId, request.Name, request.Code, userId, _dateTimeProvider.UtcNow);
        await _dbContext.Teams.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(entity.Id);
    }

    public async Task<Result> UpdateTeamAsync(Guid id, UpdateTeamRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out _, out var userId, out var error))
        {
            return Result.Failure(error);
        }

        var entity = await FindAsync(_dbContext.Teams, id, cancellationToken);
        if (entity is null)
        {
            return NotFound();
        }

        entity.Rename(request.Name, userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> DeleteTeamAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out _, out var userId, out var error))
        {
            return Result.Failure(error);
        }

        var entity = await FindAsync(_dbContext.Teams, id, cancellationToken);
        if (entity is null)
        {
            return NotFound();
        }

        entity.Deactivate(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public Task<Result<PaginatedList<PositionListItemDto>>> GetPositionsAsync(
        PaginationRequest pagination, string? search, CancellationToken cancellationToken = default) =>
        GetPagedAsync(
            _dbContext.Positions,
            search,
            entity => entity.Title,
            entity => new PositionListItemDto(entity.Id, entity.Title, entity.Code, entity.Status, entity.DepartmentId),
            pagination,
            cancellationToken);

    public async Task<Result<PositionDetailDto>> GetPositionByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await FindAsync(_dbContext.Positions, id, cancellationToken);
        return entity is null
            ? NotFound<PositionDetailDto>()
            : Result.Success(new PositionDetailDto(entity.Id, entity.Title, entity.Code, entity.Status, entity.DepartmentId));
    }

    public async Task<Result<Guid>> CreatePositionAsync(CreatePositionRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out var tenantId, out var userId, out var error))
        {
            return Result.Failure<Guid>(error);
        }

        var entity = Position.Create(
            tenantId, request.Title, request.Code, 0, userId, _dateTimeProvider.UtcNow, request.DepartmentId);
        await _dbContext.Positions.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(entity.Id);
    }

    public async Task<Result> UpdatePositionAsync(Guid id, UpdatePositionRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out _, out var userId, out var error))
        {
            return Result.Failure(error);
        }

        var entity = await FindAsync(_dbContext.Positions, id, cancellationToken);
        if (entity is null)
        {
            return NotFound();
        }

        entity.UpdateDetails(request.Title, entity.Level, entity.DepartmentId, userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> DeletePositionAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out _, out var userId, out var error))
        {
            return Result.Failure(error);
        }

        var entity = await FindAsync(_dbContext.Positions, id, cancellationToken);
        if (entity is null)
        {
            return NotFound();
        }

        entity.Deactivate(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result<OrganizationTreeDto>> GetOrganizationTreeAsync(CancellationToken cancellationToken = default)
    {
        if (!TryGetTenant(out _))
        {
            return AdministrationQueryExtensions.TenantFailure<OrganizationTreeDto>();
        }

        var companies = await _dbContext.Companies
            .OrderBy(company => company.Name)
            .Select(company => new { company.Id, company.Name, company.Code })
            .ToListAsync(cancellationToken);

        var branches = await _dbContext.Branches
            .OrderBy(branch => branch.Name)
            .Select(branch => new { branch.Id, branch.CompanyId, branch.Name, branch.Code })
            .ToListAsync(cancellationToken);

        var departments = await _dbContext.Departments
            .OrderBy(department => department.Path)
            .Select(department => new DepartmentTreeNode(
                department.Id,
                department.BranchId,
                department.ParentDepartmentId,
                department.Name,
                department.Code))
            .ToListAsync(cancellationToken);

        var roots = companies.Select(company =>
        {
            var companyBranches = branches.Where(branch => branch.CompanyId == company.Id).Select(branch =>
            {
                var branchDepartments = BuildDepartmentTree(
                    departments.Where(department => department.BranchId == branch.Id).ToList(),
                    null);
                return new OrganizationTreeNodeDto(branch.Id, "branch", branch.Name, branch.Code, branchDepartments);
            }).ToList();

            return new OrganizationTreeNodeDto(company.Id, "company", company.Name, company.Code, companyBranches);
        }).ToList();

        return Result.Success(new OrganizationTreeDto(roots));
    }

    private sealed record DepartmentTreeNode(
        Guid Id,
        Guid BranchId,
        Guid? ParentDepartmentId,
        string Name,
        string Code);

    public async Task<Result> MoveUserOrganizationAsync(MoveUserOrganizationRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out var tenantId, out var userId, out var error))
        {
            return Result.Failure(error);
        }

        var assignment = await _dbContext.UserOrganizationAssignments
            .FirstOrDefaultAsync(a => a.UserId == request.UserId && a.IsPrimary, cancellationToken);

        if (assignment is null)
        {
            assignment = UserOrganizationAssignment.Create(
                tenantId, request.UserId, userId, _dateTimeProvider.UtcNow,
                request.BusinessUnitId, request.CompanyId, request.BranchId,
                request.DepartmentId, request.TeamId, request.PositionId);
            await _dbContext.UserOrganizationAssignments.AddAsync(assignment, cancellationToken);
        }
        else
        {
            assignment.Transfer(
                request.BusinessUnitId, request.CompanyId, request.BranchId,
                request.DepartmentId, request.TeamId, request.PositionId,
                userId, _dateTimeProvider.UtcNow);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    private static IReadOnlyList<OrganizationTreeNodeDto> BuildDepartmentTree(
        IReadOnlyList<DepartmentTreeNode> source,
        Guid? parentId)
    {
        return source
            .Where(department => department.ParentDepartmentId == parentId)
            .Select(department =>
            {
                var children = BuildDepartmentTree(source, department.Id);
                return new OrganizationTreeNodeDto(department.Id, "department", department.Name, department.Code, children);
            })
            .ToList();
    }

    private async Task<Result<PaginatedList<TDto>>> GetPagedAsync<TEntity, TDto>(
        DbSet<TEntity> set,
        string? search,
        Func<TEntity, string> nameSelector,
        Func<TEntity, TDto> projector,
        PaginationRequest pagination,
        CancellationToken cancellationToken)
        where TEntity : TenantEntity
    {
        if (!TryGetTenant(out _))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<TDto>>();
        }

        var entities = await set.ToListAsync(cancellationToken);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            entities = entities.Where(entity => nameSelector(entity).ToLowerInvariant().Contains(term)).ToList();
        }

        var items = entities.OrderBy(nameSelector).Select(projector).ToList();
        var pageNumber = pagination.NormalizedPageNumber;
        var pageSize = pagination.NormalizedPageSize;
        var pageItems = items.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
        return Result.Success(new PaginatedList<TDto>(pageItems, items.Count, pageNumber, pageSize));
    }

    private async Task<TEntity?> FindAsync<TEntity>(DbSet<TEntity> set, Guid id, CancellationToken cancellationToken)
        where TEntity : TenantEntity =>
        await set.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    private bool TryGetTenant(out Guid tenantId)
    {
        if (_tenantContext.HasTenant && _tenantContext.TenantId.HasValue)
        {
            tenantId = _tenantContext.TenantId.Value;
            return true;
        }

        tenantId = Guid.Empty;
        return false;
    }

    private bool TryGetActor(out Guid tenantId, out Guid userId, out Error error)
    {
        if (!_tenantContext.HasTenant || !_tenantContext.TenantId.HasValue)
        {
            tenantId = Guid.Empty;
            userId = Guid.Empty;
            error = Error.Validation("Admin.TenantRequired", "Tenant context is required.");
            return false;
        }

        if (!_currentUserContext.UserId.HasValue)
        {
            tenantId = Guid.Empty;
            userId = Guid.Empty;
            error = Error.Forbidden("Admin.Forbidden", "Authenticated user is required.");
            return false;
        }

        tenantId = _tenantContext.TenantId.Value;
        userId = _currentUserContext.UserId.Value;
        error = Error.None;
        return true;
    }

    private static Result NotFound() => Result.Failure(Error.NotFound("Admin.Organization.NotFound", "Organization entity was not found."));

    private static Result<T> NotFound<T>() =>
        Result.Failure<T>(Error.NotFound("Admin.Organization.NotFound", "Organization entity was not found."));
}
