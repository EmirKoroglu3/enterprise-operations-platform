using EOP.Application.Administration.Common;
using EOP.Application.Analytics.Models;
using EOP.Application.Common.Models;
using EOP.Domain.Analytics.Enums;
using EOP.SharedKernel.Results;

namespace EOP.Application.Analytics;

public interface IAnalyticsService
{
    Task<Result<ExecutiveDashboardDto>> GetExecutiveDashboardAsync(AnalyticsGlobalFilter? filter = null, CancellationToken ct = default);
    Task<Result<PersonalDashboardDto>> GetPersonalDashboardAsync(AnalyticsGlobalFilter? filter = null, CancellationToken ct = default);
    Task<Result<DepartmentDashboardDto>> GetDepartmentDashboardAsync(Guid? departmentId, AnalyticsGlobalFilter? filter = null, CancellationToken ct = default);

    Task<Result<IReadOnlyList<AnalyticsWidgetCatalogItemDto>>> GetWidgetCatalogAsync(CancellationToken ct = default);
    Task<Result<IReadOnlyList<AnalyticsWidgetLayoutDto>>> GetUserWidgetLayoutAsync(Guid? dashboardId = null, CancellationToken ct = default);
    Task<Result> SaveUserWidgetLayoutAsync(SaveAnalyticsLayoutRequest request, CancellationToken ct = default);

    Task<Result<IReadOnlyList<AnalyticsKpiDto>>> GetKpisAsync(AnalyticsGlobalFilter? filter = null, CancellationToken ct = default);

    Task<Result<AnalyticsExportResultDto>> ExportReportAsync(AnalyticsExportRequest request, CancellationToken ct = default);
    Task<Result<Guid>> CreateScheduledReportAsync(CreateScheduledReportRequest request, CancellationToken ct = default);
    Task<Result<PaginatedList<ScheduledReportDto>>> SearchScheduledReportsAsync(PaginationRequest pagination, CancellationToken ct = default);
    Task<Result> ProcessScheduledReportAsync(Guid scheduledReportId, CancellationToken ct = default);

    Task<Result<AnalyticsSearchResultDto>> SearchAsync(string keywords, CancellationToken ct = default);

    Task InvalidateCacheAsync(Guid tenantId, CancellationToken ct = default);
}
