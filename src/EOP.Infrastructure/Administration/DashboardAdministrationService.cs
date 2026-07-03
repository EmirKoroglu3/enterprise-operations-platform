using EOP.Application.Administration.Dashboards;
using EOP.Application.Administration.Dashboards.Models;
using EOP.BuildingBlocks.Context;
using EOP.BuildingBlocks.Persistence;
using EOP.BuildingBlocks.Time;
using EOP.Domain.Administration.Entities;
using EOP.Infrastructure.Persistence;
using EOP.SharedKernel.Results;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Administration;

internal sealed class DashboardAdministrationService : IDashboardAdministrationService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public DashboardAdministrationService(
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

    public async Task<Result<IReadOnlyList<DashboardListItemDto>>> GetDashboardsAsync(
        Guid? userId, CancellationToken cancellationToken = default)
    {
        if (!TryGetTenant(out _))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<DashboardListItemDto>>();
        }

        var query = _dbContext.UserDashboards.AsQueryable();
        if (userId.HasValue)
        {
            query = query.Where(dashboard => dashboard.UserId == userId.Value);
        }

        var items = await query
            .OrderByDescending(dashboard => dashboard.IsDefault)
            .ThenBy(dashboard => dashboard.Name)
            .Select(dashboard => new DashboardListItemDto(dashboard.Id, dashboard.UserId, dashboard.Name, dashboard.IsDefault))
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<DashboardListItemDto>>(items);
    }

    public async Task<Result<DashboardDetailDto>> GetDashboardByIdAsync(Guid dashboardId, CancellationToken cancellationToken = default)
    {
        var dashboard = await _dbContext.UserDashboards
            .Include(d => d.Widgets)
            .FirstOrDefaultAsync(d => d.Id == dashboardId, cancellationToken);

        if (dashboard is null)
        {
            return Result.Failure<DashboardDetailDto>(Error.NotFound("Admin.Dashboards.NotFound", "Dashboard was not found."));
        }

        var widgets = dashboard.Widgets
            .OrderBy(widget => widget.DisplayOrder)
            .Select(widget => new WidgetDto(widget.Id, widget.WidgetType, widget.Title, widget.ConfigurationJson, widget.DisplayOrder))
            .ToList();

        return Result.Success(new DashboardDetailDto(
            dashboard.Id, dashboard.UserId, dashboard.Name, dashboard.IsDefault, dashboard.LayoutJson, widgets));
    }

    public async Task<Result<Guid>> CreateDashboardAsync(CreateDashboardRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out var tenantId, out var userId, out var error))
        {
            return Result.Failure<Guid>(error);
        }

        var dashboard = UserDashboard.Create(
            tenantId, request.UserId, request.Name, userId, _dateTimeProvider.UtcNow, request.IsDefault, request.LayoutJson);
        await _dbContext.UserDashboards.AddAsync(dashboard, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(dashboard.Id);
    }

    public async Task<Result> UpdateDashboardAsync(Guid dashboardId, UpdateDashboardRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out _, out var userId, out var error))
        {
            return Result.Failure(error);
        }

        var dashboard = await _dbContext.UserDashboards.FirstOrDefaultAsync(d => d.Id == dashboardId, cancellationToken);
        if (dashboard is null)
        {
            return Result.Failure(Error.NotFound("Admin.Dashboards.NotFound", "Dashboard was not found."));
        }

        dashboard.UpdateLayout(request.LayoutJson, userId, _dateTimeProvider.UtcNow);
        _dbContext.Entry(dashboard).Property(nameof(UserDashboard.Name)).CurrentValue = request.Name.Trim();
        _dbContext.Entry(dashboard).Property(nameof(UserDashboard.IsDefault)).CurrentValue = request.IsDefault;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> DeleteDashboardAsync(Guid dashboardId, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out _, out var userId, out var error))
        {
            return Result.Failure(error);
        }

        var dashboard = await _dbContext.UserDashboards.FirstOrDefaultAsync(d => d.Id == dashboardId, cancellationToken);
        if (dashboard is null)
        {
            return Result.Failure(Error.NotFound("Admin.Dashboards.NotFound", "Dashboard was not found."));
        }

        dashboard.SoftDelete(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result<Guid>> AddWidgetAsync(Guid dashboardId, AddWidgetRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out _, out var userId, out var error))
        {
            return Result.Failure<Guid>(error);
        }

        var dashboard = await _dbContext.UserDashboards
            .Include(d => d.Widgets)
            .FirstOrDefaultAsync(d => d.Id == dashboardId, cancellationToken);

        if (dashboard is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Admin.Dashboards.NotFound", "Dashboard was not found."));
        }

        var widget = dashboard.AddWidget(
            request.WidgetType, request.Title, request.ConfigurationJson, request.DisplayOrder,
            userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(widget.Id);
    }

    public async Task<Result> UpdateWidgetAsync(
        Guid dashboardId, Guid widgetId, UpdateWidgetRequest request, CancellationToken cancellationToken = default)
    {
        var dashboard = await _dbContext.UserDashboards
            .Include(d => d.Widgets)
            .FirstOrDefaultAsync(d => d.Id == dashboardId, cancellationToken);

        if (dashboard is null)
        {
            return Result.Failure(Error.NotFound("Admin.Dashboards.NotFound", "Dashboard was not found."));
        }

        var widget = dashboard.Widgets.FirstOrDefault(w => w.Id == widgetId);
        if (widget is null)
        {
            return Result.Failure(Error.NotFound("Admin.Dashboards.WidgetNotFound", "Widget was not found."));
        }

        widget.Update(request.Title, request.ConfigurationJson, request.DisplayOrder);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RemoveWidgetAsync(Guid dashboardId, Guid widgetId, CancellationToken cancellationToken = default)
    {
        var widget = await _dbContext.Set<DashboardWidget>().FirstOrDefaultAsync(w => w.Id == widgetId && w.DashboardId == dashboardId, cancellationToken);
        if (widget is null)
        {
            return Result.Failure(Error.NotFound("Admin.Dashboards.WidgetNotFound", "Widget was not found."));
        }

        _dbContext.Set<DashboardWidget>().Remove(widget);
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
