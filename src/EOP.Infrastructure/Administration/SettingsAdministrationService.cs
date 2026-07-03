using EOP.Application.Administration.Common;
using EOP.Application.Administration.Settings;
using EOP.Application.Administration.Settings.Models;
using EOP.Application.Common.Models;
using EOP.BuildingBlocks.Context;
using EOP.BuildingBlocks.Persistence;
using EOP.BuildingBlocks.Time;
using EOP.Domain.Administration.Entities;
using EOP.Domain.Administration.Enums;
using EOP.Infrastructure.Persistence;
using EOP.SharedKernel.Results;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Administration;

internal sealed class SettingsAdministrationService : ISettingsAdministrationService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public SettingsAdministrationService(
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

    public async Task<Result<PaginatedList<SettingListItemDto>>> GetSettingsAsync(
        PaginationRequest pagination, SettingCategory? category, CancellationToken cancellationToken = default)
    {
        if (!TryGetTenant(out _))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<SettingListItemDto>>();
        }

        var query = _dbContext.TenantSettings.AsQueryable();
        if (category.HasValue)
        {
            query = query.Where(setting => setting.Category == category.Value);
        }

        var projected = query
            .OrderBy(setting => setting.Category)
            .ThenBy(setting => setting.Key)
            .Select(setting => new SettingListItemDto(setting.Id, setting.Category, setting.Key, setting.Value));

        return Result.Success(await projected.ToPaginatedListAsync(pagination, cancellationToken));
    }

    public async Task<Result<SettingDetailDto>> GetSettingByKeyAsync(
        SettingCategory category, string key, CancellationToken cancellationToken = default)
    {
        if (!TryGetTenant(out _))
        {
            return AdministrationQueryExtensions.TenantFailure<SettingDetailDto>();
        }

        var normalizedKey = key.Trim().ToLowerInvariant();
        var setting = await _dbContext.TenantSettings
            .FirstOrDefaultAsync(s => s.Category == category && s.Key == normalizedKey, cancellationToken);

        if (setting is null)
        {
            return Result.Failure<SettingDetailDto>(Error.NotFound("Admin.Settings.NotFound", "Setting was not found."));
        }

        return Result.Success(new SettingDetailDto(setting.Id, setting.Category, setting.Key, setting.Value));
    }

    public async Task<Result<Guid>> CreateSettingAsync(CreateSettingRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out var tenantId, out var userId, out var error))
        {
            return Result.Failure<Guid>(error);
        }

        var normalizedKey = request.Key.Trim().ToLowerInvariant();
        if (await _dbContext.TenantSettings.AnyAsync(
                setting => setting.Category == request.Category && setting.Key == normalizedKey,
                cancellationToken))
        {
            return Result.Failure<Guid>(Error.Conflict("Admin.Settings.Conflict", "Setting key already exists."));
        }

        var setting = TenantSetting.Create(
            tenantId, request.Category, request.Key, request.Value, userId, _dateTimeProvider.UtcNow);
        await _dbContext.TenantSettings.AddAsync(setting, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(setting.Id);
    }

    public async Task<Result> UpdateSettingAsync(Guid settingId, UpdateSettingRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out _, out var userId, out var error))
        {
            return Result.Failure(error);
        }

        var setting = await _dbContext.TenantSettings.FirstOrDefaultAsync(s => s.Id == settingId, cancellationToken);
        if (setting is null)
        {
            return Result.Failure(Error.NotFound("Admin.Settings.NotFound", "Setting was not found."));
        }

        setting.UpdateValue(request.Value, userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> DeleteSettingAsync(Guid settingId, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out _, out var userId, out var error))
        {
            return Result.Failure(error);
        }

        var setting = await _dbContext.TenantSettings.FirstOrDefaultAsync(s => s.Id == settingId, cancellationToken);
        if (setting is null)
        {
            return Result.Failure(Error.NotFound("Admin.Settings.NotFound", "Setting was not found."));
        }

        setting.SoftDelete(userId, _dateTimeProvider.UtcNow);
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
