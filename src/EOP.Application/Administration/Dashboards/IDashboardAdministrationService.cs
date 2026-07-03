using EOP.Application.Administration.Dashboards.Models;
using EOP.SharedKernel.Results;

namespace EOP.Application.Administration.Dashboards;

public interface IDashboardAdministrationService
{
    Task<Result<IReadOnlyList<DashboardListItemDto>>> GetDashboardsAsync(Guid? userId, CancellationToken cancellationToken = default);

    Task<Result<DashboardDetailDto>> GetDashboardByIdAsync(Guid dashboardId, CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateDashboardAsync(CreateDashboardRequest request, CancellationToken cancellationToken = default);

    Task<Result> UpdateDashboardAsync(Guid dashboardId, UpdateDashboardRequest request, CancellationToken cancellationToken = default);

    Task<Result> DeleteDashboardAsync(Guid dashboardId, CancellationToken cancellationToken = default);

    Task<Result<Guid>> AddWidgetAsync(Guid dashboardId, AddWidgetRequest request, CancellationToken cancellationToken = default);

    Task<Result> UpdateWidgetAsync(Guid dashboardId, Guid widgetId, UpdateWidgetRequest request, CancellationToken cancellationToken = default);

    Task<Result> RemoveWidgetAsync(Guid dashboardId, Guid widgetId, CancellationToken cancellationToken = default);
}
