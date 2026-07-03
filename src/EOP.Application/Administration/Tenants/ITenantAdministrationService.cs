using EOP.Application.Administration.Common;
using EOP.Application.Administration.Tenants.Models;
using EOP.Application.Common.Models;
using EOP.Domain.Platform.Enums;
using EOP.SharedKernel.Results;

namespace EOP.Application.Administration.Tenants;

public interface ITenantAdministrationService
{
    Task<Result<PaginatedList<TenantListItemDto>>> GetTenantsAsync(PaginationRequest pagination, string? search, CancellationToken cancellationToken = default);
    Task<Result<TenantDetailDto>> GetTenantByIdAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task<Result<Guid>> CreateTenantAsync(CreateTenantRequest request, CancellationToken cancellationToken = default);
    Task<Result> UpdateTenantAsync(Guid tenantId, UpdateTenantRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeleteTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task<Result> SuspendTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task<Result> ActivateTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task<Result<PaginatedList<BusinessCalendarListItemDto>>> GetBusinessCalendarsAsync(PaginationRequest pagination, CancellationToken cancellationToken = default);
    Task<Result<BusinessCalendarDetailDto>> GetBusinessCalendarByIdAsync(Guid calendarId, CancellationToken cancellationToken = default);
    Task<Result<Guid>> CreateBusinessCalendarAsync(CreateBusinessCalendarRequest request, CancellationToken cancellationToken = default);
    Task<Result> UpdateBusinessCalendarAsync(Guid calendarId, UpdateBusinessCalendarRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeleteBusinessCalendarAsync(Guid calendarId, CancellationToken cancellationToken = default);
}
