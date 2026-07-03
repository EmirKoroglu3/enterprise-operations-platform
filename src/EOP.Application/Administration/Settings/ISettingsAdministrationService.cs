using EOP.Application.Administration.Common;
using EOP.Application.Administration.Settings.Models;
using EOP.Application.Common.Models;
using EOP.Domain.Administration.Enums;
using EOP.SharedKernel.Results;

namespace EOP.Application.Administration.Settings;

public interface ISettingsAdministrationService
{
    Task<Result<PaginatedList<SettingListItemDto>>> GetSettingsAsync(PaginationRequest pagination, SettingCategory? category, CancellationToken cancellationToken = default);
    Task<Result<SettingDetailDto>> GetSettingByKeyAsync(SettingCategory category, string key, CancellationToken cancellationToken = default);
    Task<Result<Guid>> CreateSettingAsync(CreateSettingRequest request, CancellationToken cancellationToken = default);
    Task<Result> UpdateSettingAsync(Guid settingId, UpdateSettingRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeleteSettingAsync(Guid settingId, CancellationToken cancellationToken = default);
}
