using EOP.Domain.Administration.Enums;

namespace EOP.Application.Administration.Settings.Models;

public sealed record SettingListItemDto(Guid Id, SettingCategory Category, string Key, string Value);
public sealed record SettingDetailDto(Guid Id, SettingCategory Category, string Key, string Value);
public sealed record CreateSettingRequest(SettingCategory Category, string Key, string Value);
public sealed record UpdateSettingRequest(string Value);
