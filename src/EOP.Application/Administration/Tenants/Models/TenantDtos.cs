using EOP.Domain.Platform.Enums;

namespace EOP.Application.Administration.Tenants.Models;

public sealed record TenantListItemDto(Guid Id, string Name, string Slug, TenantStatus Status, TenantPlanType PlanType);
public sealed record TenantDetailDto(Guid Id, string Name, string Slug, TenantStatus Status, TenantPlanType PlanType, Guid? ParentTenantId, IReadOnlyDictionary<string, string> Configuration);
public sealed record CreateTenantRequest(string Name, string Slug, TenantPlanType PlanType, Guid? ParentTenantId = null);
public sealed record UpdateTenantRequest(string Name, IReadOnlyDictionary<string, string>? Configuration);
public sealed record BusinessCalendarListItemDto(Guid Id, string Name, string TimeZone, bool IsDefault);
public sealed record BusinessCalendarDetailDto(Guid Id, string Name, string TimeZone, string WorkingDays, TimeOnly WorkDayStart, TimeOnly WorkDayEnd, bool IsDefault);
public sealed record CreateBusinessCalendarRequest(string Name, string TimeZone, bool IsDefault = false);
public sealed record UpdateBusinessCalendarRequest(string TimeZone, string WorkingDays, TimeOnly WorkDayStart, TimeOnly WorkDayEnd);
