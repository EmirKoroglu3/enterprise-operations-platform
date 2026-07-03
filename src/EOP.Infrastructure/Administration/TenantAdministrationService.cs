using EOP.Application.Administration.Common;
using EOP.Application.Administration.Tenants;
using EOP.Application.Administration.Tenants.Models;
using EOP.Application.Common.Models;
using EOP.BuildingBlocks.Context;
using EOP.BuildingBlocks.Persistence;
using EOP.BuildingBlocks.Time;
using EOP.Domain.Administration.Entities;
using EOP.Domain.Platform.Entities;
using EOP.Domain.Platform.Enums;
using EOP.Domain.Platform.Repositories;
using EOP.Infrastructure.Persistence;
using EOP.SharedKernel.Results;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Administration;

internal sealed class TenantAdministrationService : ITenantAdministrationService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ITenantRepository _tenantRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public TenantAdministrationService(
        ApplicationDbContext dbContext,
        ITenantRepository tenantRepository,
        ITenantContext tenantContext,
        ICurrentUserContext currentUserContext,
        IDateTimeProvider dateTimeProvider,
        IUnitOfWork unitOfWork)
    {
        _dbContext = dbContext;
        _tenantRepository = tenantRepository;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
        _dateTimeProvider = dateTimeProvider;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<PaginatedList<TenantListItemDto>>> GetTenantsAsync(
        PaginationRequest pagination, string? search, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Tenants.IgnoreQueryFilters().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(tenant => tenant.Name.ToLower().Contains(term) || tenant.Slug.Contains(term));
        }

        var projected = query
            .OrderBy(tenant => tenant.Name)
            .Select(tenant => new TenantListItemDto(tenant.Id, tenant.Name, tenant.Slug, tenant.Status, tenant.PlanType));

        return Result.Success(await projected.ToPaginatedListAsync(pagination, cancellationToken));
    }

    public async Task<Result<TenantDetailDto>> GetTenantByIdAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        var tenant = await _dbContext.Tenants
            .IgnoreQueryFilters()
            .Include(t => t.ConfigurationEntries)
            .FirstOrDefaultAsync(t => t.Id == tenantId, cancellationToken);

        if (tenant is null)
        {
            return Result.Failure<TenantDetailDto>(Error.NotFound("Admin.Tenants.NotFound", "Tenant was not found."));
        }

        var configuration = tenant.ConfigurationEntries.ToDictionary(entry => entry.Key, entry => entry.Value);
        return Result.Success(new TenantDetailDto(
            tenant.Id, tenant.Name, tenant.Slug, tenant.Status, tenant.PlanType, tenant.ParentTenantId, configuration));
    }

    public async Task<Result<Guid>> CreateTenantAsync(CreateTenantRequest request, CancellationToken cancellationToken = default)
    {
        if (!_currentUserContext.UserId.HasValue)
        {
            return Result.Failure<Guid>(Error.Forbidden("Admin.Forbidden", "Authenticated user is required."));
        }

        if (await _tenantRepository.SlugExistsAsync(request.Slug, cancellationToken))
        {
            return Result.Failure<Guid>(Error.Conflict("Admin.Tenants.Conflict", "Tenant slug already exists."));
        }

        var tenant = Tenant.Create(
            request.Name,
            request.Slug,
            request.PlanType,
            _currentUserContext.UserId.Value,
            _dateTimeProvider.UtcNow,
            request.ParentTenantId);

        tenant.Activate(_currentUserContext.UserId.Value, _dateTimeProvider.UtcNow);
        await _tenantRepository.AddAsync(tenant, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(tenant.Id);
    }

    public async Task<Result> UpdateTenantAsync(Guid tenantId, UpdateTenantRequest request, CancellationToken cancellationToken = default)
    {
        if (!_currentUserContext.UserId.HasValue)
        {
            return Result.Failure(Error.Forbidden("Admin.Forbidden", "Authenticated user is required."));
        }

        var tenant = await _tenantRepository.GetByIdAsync(tenantId, cancellationToken);
        if (tenant is null)
        {
            return Result.Failure(Error.NotFound("Admin.Tenants.NotFound", "Tenant was not found."));
        }

        tenant.Rename(request.Name, _currentUserContext.UserId.Value, _dateTimeProvider.UtcNow);

        if (request.Configuration is not null)
        {
            foreach (var (key, value) in request.Configuration)
            {
                tenant.SetConfiguration(key, value, _currentUserContext.UserId.Value, _dateTimeProvider.UtcNow);
            }
        }

        _tenantRepository.Update(tenant);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> DeleteTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        if (!_currentUserContext.UserId.HasValue)
        {
            return Result.Failure(Error.Forbidden("Admin.Forbidden", "Authenticated user is required."));
        }

        var tenant = await _tenantRepository.GetByIdAsync(tenantId, cancellationToken);
        if (tenant is null)
        {
            return Result.Failure(Error.NotFound("Admin.Tenants.NotFound", "Tenant was not found."));
        }

        tenant.Deactivate(_currentUserContext.UserId.Value, _dateTimeProvider.UtcNow);
        _tenantRepository.Update(tenant);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> SuspendTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        if (!_currentUserContext.UserId.HasValue)
        {
            return Result.Failure(Error.Forbidden("Admin.Forbidden", "Authenticated user is required."));
        }

        var tenant = await _tenantRepository.GetByIdAsync(tenantId, cancellationToken);
        if (tenant is null)
        {
            return Result.Failure(Error.NotFound("Admin.Tenants.NotFound", "Tenant was not found."));
        }

        tenant.Suspend(_currentUserContext.UserId.Value, _dateTimeProvider.UtcNow);
        _tenantRepository.Update(tenant);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> ActivateTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        if (!_currentUserContext.UserId.HasValue)
        {
            return Result.Failure(Error.Forbidden("Admin.Forbidden", "Authenticated user is required."));
        }

        var tenant = await _tenantRepository.GetByIdAsync(tenantId, cancellationToken);
        if (tenant is null)
        {
            return Result.Failure(Error.NotFound("Admin.Tenants.NotFound", "Tenant was not found."));
        }

        tenant.Activate(_currentUserContext.UserId.Value, _dateTimeProvider.UtcNow);
        _tenantRepository.Update(tenant);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result<PaginatedList<BusinessCalendarListItemDto>>> GetBusinessCalendarsAsync(
        PaginationRequest pagination, CancellationToken cancellationToken = default)
    {
        if (!TryGetTenant(out _))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<BusinessCalendarListItemDto>>();
        }

        var projected = _dbContext.BusinessCalendars
            .OrderBy(calendar => calendar.Name)
            .Select(calendar => new BusinessCalendarListItemDto(calendar.Id, calendar.Name, calendar.TimeZone, calendar.IsDefault));

        return Result.Success(await projected.ToPaginatedListAsync(pagination, cancellationToken));
    }

    public async Task<Result<BusinessCalendarDetailDto>> GetBusinessCalendarByIdAsync(Guid calendarId, CancellationToken cancellationToken = default)
    {
        var calendar = await _dbContext.BusinessCalendars.FirstOrDefaultAsync(c => c.Id == calendarId, cancellationToken);
        if (calendar is null)
        {
            return Result.Failure<BusinessCalendarDetailDto>(Error.NotFound("Admin.Calendars.NotFound", "Business calendar was not found."));
        }

        return Result.Success(new BusinessCalendarDetailDto(
            calendar.Id, calendar.Name, calendar.TimeZone, calendar.WorkingDays,
            calendar.WorkDayStart, calendar.WorkDayEnd, calendar.IsDefault));
    }

    public async Task<Result<Guid>> CreateBusinessCalendarAsync(CreateBusinessCalendarRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out var tenantId, out var userId, out var error))
        {
            return Result.Failure<Guid>(error);
        }

        var calendar = BusinessCalendar.Create(
            tenantId, request.Name, request.TimeZone, userId, _dateTimeProvider.UtcNow, request.IsDefault);
        await _dbContext.BusinessCalendars.AddAsync(calendar, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(calendar.Id);
    }

    public async Task<Result> UpdateBusinessCalendarAsync(Guid calendarId, UpdateBusinessCalendarRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out _, out var userId, out var error))
        {
            return Result.Failure(error);
        }

        var calendar = await _dbContext.BusinessCalendars.FirstOrDefaultAsync(c => c.Id == calendarId, cancellationToken);
        if (calendar is null)
        {
            return Result.Failure(Error.NotFound("Admin.Calendars.NotFound", "Business calendar was not found."));
        }

        calendar.UpdateSchedule(
            request.TimeZone, request.WorkingDays, request.WorkDayStart, request.WorkDayEnd,
            userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> DeleteBusinessCalendarAsync(Guid calendarId, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out _, out var userId, out var error))
        {
            return Result.Failure(error);
        }

        var calendar = await _dbContext.BusinessCalendars.FirstOrDefaultAsync(c => c.Id == calendarId, cancellationToken);
        if (calendar is null)
        {
            return Result.Failure(Error.NotFound("Admin.Calendars.NotFound", "Business calendar was not found."));
        }

        calendar.SoftDelete(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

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
}
