using System.Text.Json;
using EOP.Application.Administration.Audit;
using EOP.Application.Administration.Audit.Models;
using EOP.Application.Administration.Common;
using EOP.Application.Analytics;
using EOP.Application.Analytics.Models;
using EOP.Application.BackgroundJobs;
using EOP.BuildingBlocks.BackgroundJobs;
using EOP.Application.Common.Models;
using EOP.Application.Decisions;
using EOP.Application.Decisions.Models;
using EOP.Application.Documents;
using EOP.Application.Documents.Models;
using EOP.Application.Meetings;
using EOP.Application.Meetings.Models;
using EOP.Application.Microsoft;
using EOP.Application.Notifications;
using EOP.Application.Notifications.Models;
using EOP.Application.Tasks;
using EOP.Application.Tasks.Models;
using EOP.Application.Workflows;
using EOP.Application.Workflows.Models;
using EOP.BuildingBlocks.Context;
using EOP.BuildingBlocks.Persistence;
using EOP.BuildingBlocks.Time;
using EOP.Domain.Administration.Entities;
using EOP.Domain.Analytics.Enums;
using EOP.Domain.Analytics.Entities;
using EOP.Domain.Decisions.Enums;
using EOP.Domain.Meetings.Enums;
using EOP.Domain.Tasks.Enums;
using EOP.Domain.Workflows.Enums;
using EOP.Infrastructure.Persistence;
using EOP.SharedKernel.Results;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Analytics;

internal sealed class AnalyticsService : IAnalyticsService
{
    private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(3);

    private readonly ApplicationDbContext _db;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAnalyticsCache _cache;
    private readonly IAnalyticsLivePublisher _livePublisher;
    private readonly ITaskService _taskService;
    private readonly IDecisionService _decisionService;
    private readonly INotificationService _notificationService;
    private readonly IDocumentService _documentService;
    private readonly IWorkflowService _workflowService;
    private readonly IBackgroundJobService _backgroundJobService;
    private readonly IMicrosoft365Service _microsoft365Service;
    private readonly IMeetingService _meetingService;
    private readonly IAuditQueryService _auditQueryService;
    private readonly AnalyticsBackgroundJobDispatcher _reportDispatcher;

    public AnalyticsService(
        ApplicationDbContext db,
        ITenantContext tenantContext,
        ICurrentUserContext currentUserContext,
        IDateTimeProvider dateTimeProvider,
        IUnitOfWork unitOfWork,
        IAnalyticsCache cache,
        IAnalyticsLivePublisher livePublisher,
        ITaskService taskService,
        IDecisionService decisionService,
        INotificationService notificationService,
        IDocumentService documentService,
        IWorkflowService workflowService,
        IBackgroundJobService backgroundJobService,
        IMicrosoft365Service microsoft365Service,
        IMeetingService meetingService,
        IAuditQueryService auditQueryService,
        AnalyticsBackgroundJobDispatcher reportDispatcher)
    {
        _db = db;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
        _dateTimeProvider = dateTimeProvider;
        _unitOfWork = unitOfWork;
        _cache = cache;
        _livePublisher = livePublisher;
        _taskService = taskService;
        _decisionService = decisionService;
        _notificationService = notificationService;
        _documentService = documentService;
        _workflowService = workflowService;
        _backgroundJobService = backgroundJobService;
        _microsoft365Service = microsoft365Service;
        _meetingService = meetingService;
        _auditQueryService = auditQueryService;
        _reportDispatcher = reportDispatcher;
    }

    public async Task<Result<ExecutiveDashboardDto>> GetExecutiveDashboardAsync(AnalyticsGlobalFilter? filter = null, CancellationToken ct = default)
    {
        if (!TryGetTenant(out var tenantId, out var error))
        {
            return Result.Failure<ExecutiveDashboardDto>(error);
        }

        var cacheKey = AnalyticsCacheService.ExecutiveKey(tenantId);
        var cached = await _cache.GetAsync<ExecutiveDashboardDto>(cacheKey, ct);
        if (cached is not null && filter is null)
        {
            return Result.Success(cached);
        }

        // Scoped DbContext is not thread-safe; aggregate service calls sequentially.
        var tasksResult = await _taskService.GetDashboardAsync(ct);
        if (!tasksResult.IsSuccess) return Result.Failure<ExecutiveDashboardDto>(tasksResult.Error);

        var decisionsResult = await _decisionService.GetDashboardAsync(ct);
        if (!decisionsResult.IsSuccess) return Result.Failure<ExecutiveDashboardDto>(decisionsResult.Error);

        var notificationsResult = await _notificationService.GetDashboardAsync(ct);
        if (!notificationsResult.IsSuccess) return Result.Failure<ExecutiveDashboardDto>(notificationsResult.Error);

        var documentsResult = await _documentService.GetDashboardAsync(ct);
        if (!documentsResult.IsSuccess) return Result.Failure<ExecutiveDashboardDto>(documentsResult.Error);

        var workflowsResult = await _workflowService.GetDashboardAsync(ct);
        if (!workflowsResult.IsSuccess) return Result.Failure<ExecutiveDashboardDto>(workflowsResult.Error);

        var jobsResult = await _backgroundJobService.GetDashboardAsync(ct);
        if (!jobsResult.IsSuccess) return Result.Failure<ExecutiveDashboardDto>(jobsResult.Error);

        var microsoftResult = await _microsoft365Service.GetDashboardAsync(ct);
        if (!microsoftResult.IsSuccess) return Result.Failure<ExecutiveDashboardDto>(microsoftResult.Error);

        var meetingData = await GetMeetingAnalyticsAsync(tenantId, filter, ct);
        var identityData = await GetIdentityAnalyticsAsync(tenantId, ct);
        var kpis = BuildExecutiveKpis(tasksResult.Value!, decisionsResult.Value!, workflowsResult.Value!, notificationsResult.Value!, meetingData);
        var charts = BuildExecutiveCharts(meetingData, tasksResult.Value!, decisionsResult.Value!);
        var generatedAt = _dateTimeProvider.UtcNow;

        var dto = new ExecutiveDashboardDto(
            meetingData,
            decisionsResult.Value!,
            tasksResult.Value!,
            workflowsResult.Value!,
            notificationsResult.Value!,
            documentsResult.Value!,
            jobsResult.Value!,
            microsoftResult.Value!,
            identityData,
            kpis,
            charts,
            generatedAt);

        await LogAccessAsync(tenantId, AnalyticsDashboardType.Executive, null, ct);
        await _cache.SetAsync(cacheKey, dto, CacheTtl, ct);
        await PublishLiveCountersAsync(tenantId, dto, ct);

        return Result.Success(dto);
    }

    public async Task<Result<PersonalDashboardDto>> GetPersonalDashboardAsync(AnalyticsGlobalFilter? filter = null, CancellationToken ct = default)
    {
        if (!TryGetActor(out var tenantId, out var userId, out var error))
        {
            return Result.Failure<PersonalDashboardDto>(error);
        }

        var cacheKey = AnalyticsCacheService.PersonalKey(tenantId, userId);
        var cached = await _cache.GetAsync<PersonalDashboardDto>(cacheKey, ct);
        if (cached is not null && filter is null)
        {
            return Result.Success(cached);
        }

        var pagination = new PaginationRequest(1, 10);
        var myTasksResult = await _taskService.GetMyTasksAsync(pagination, new TaskSearchFilter(), ct);
        if (!myTasksResult.IsSuccess) return Result.Failure<PersonalDashboardDto>(myTasksResult.Error);

        var myDecisionsResult = await _decisionService.SearchAsync(
            pagination, new DecisionSearchFilter(OwnerUserId: userId), ct);
        if (!myDecisionsResult.IsSuccess) return Result.Failure<PersonalDashboardDto>(myDecisionsResult.Error);

        var unreadResult = await _notificationService.GetUnreadCountAsync(ct);
        if (!unreadResult.IsSuccess) return Result.Failure<PersonalDashboardDto>(unreadResult.Error);

        var recentDocsResult = await _documentService.GetRecentDocumentsAsync(new PaginationRequest(1, 5), ct);
        if (!recentDocsResult.IsSuccess) return Result.Failure<PersonalDashboardDto>(recentDocsResult.Error);

        var taskDashboardResult = await _taskService.GetDashboardAsync(ct);
        if (!taskDashboardResult.IsSuccess) return Result.Failure<PersonalDashboardDto>(taskDashboardResult.Error);

        var calendarResult = await _meetingService.GetCalendarAsync(
            new CalendarQueryRequest(CalendarScope.Personal, CalendarView.Month, _dateTimeProvider.UtcNow), ct);
        if (!calendarResult.IsSuccess) return Result.Failure<PersonalDashboardDto>(calendarResult.Error);

        var approvalsResult = await _workflowService.GetApprovalQueueAsync(userId, ct);
        if (!approvalsResult.IsSuccess) return Result.Failure<PersonalDashboardDto>(approvalsResult.Error);

        var now = _dateTimeProvider.UtcNow;
        var events = calendarResult.Value!;
        var myMeetings = events
            .OrderByDescending(e => e.StartAt)
            .Take(10)
            .Select(e => new PersonalMeetingItemDto(e.Id, e.Title, e.StartAt, e.EndAt, e.Status.ToString()))
            .ToList();
        var upcoming = events
            .Where(e => e.StartAt >= now)
            .OrderBy(e => e.StartAt)
            .Take(10)
            .Select(e => new PersonalMeetingItemDto(e.Id, e.Title, e.StartAt, e.EndAt, e.Status.ToString()))
            .ToList();

        var dto = new PersonalDashboardDto(
            myMeetings,
            myTasksResult.Value!.Items.ToList(),
            myDecisionsResult.Value!.Items.ToList(),
            approvalsResult.Value!.Count,
            unreadResult.Value,
            recentDocsResult.Value!.Items.ToList(),
            upcoming,
            taskDashboardResult.Value!.PersonalWorkload,
            now);

        await LogAccessAsync(tenantId, AnalyticsDashboardType.Personal, null, ct);
        await _cache.SetAsync(cacheKey, dto, CacheTtl, ct);
        await _livePublisher.PublishToUserAsync(
            userId,
            new AnalyticsLiveUpdateDto("personal", "unreadNotifications", unreadResult.Value, now),
            ct);

        return Result.Success(dto);
    }

    public async Task<Result<DepartmentDashboardDto>> GetDepartmentDashboardAsync(
        Guid? departmentId, AnalyticsGlobalFilter? filter = null, CancellationToken ct = default)
    {
        if (!TryGetTenant(out var tenantId, out var error))
        {
            return Result.Failure<DepartmentDashboardDto>(error);
        }

        var effectiveDeptId = departmentId ?? filter?.DepartmentId;
        if (!effectiveDeptId.HasValue)
        {
            return Result.Failure<DepartmentDashboardDto>(Error.Validation("Analytics.Department.Required", "DepartmentId is required."));
        }

        var cacheKey = AnalyticsCacheService.DepartmentKey(tenantId, effectiveDeptId.Value);
        var cached = await _cache.GetAsync<DepartmentDashboardDto>(cacheKey, ct);
        if (cached is not null && filter is null)
        {
            return Result.Success(cached);
        }

        var deptName = await _db.Departments
            .Where(d => d.TenantId == tenantId && d.Id == effectiveDeptId.Value)
            .Select(d => d.Name)
            .FirstOrDefaultAsync(ct);

        var tasksResult = await _taskService.GetDashboardAsync(ct);
        if (!tasksResult.IsSuccess) return Result.Failure<DepartmentDashboardDto>(tasksResult.Error);

        var decisionsResult = await _decisionService.GetDashboardAsync(ct);
        if (!decisionsResult.IsSuccess) return Result.Failure<DepartmentDashboardDto>(decisionsResult.Error);

        var meetingData = await GetMeetingAnalyticsAsync(
            tenantId,
            filter is null ? new AnalyticsGlobalFilter(DepartmentId: effectiveDeptId) : filter with { DepartmentId = effectiveDeptId },
            ct);

        var approvalsResult = await _workflowService.GetApprovalQueueAsync(null, ct);
        if (!approvalsResult.IsSuccess) return Result.Failure<DepartmentDashboardDto>(approvalsResult.Error);

        var taskDto = tasksResult.Value!;
        var decisionDto = decisionsResult.Value!;
        var deptTasks = taskDto.ByDepartment.FirstOrDefault(d => d.DepartmentId == effectiveDeptId)?.Count ?? 0;
        var deptDecisions = decisionDto.ByDepartment.FirstOrDefault(d => d.DepartmentId == effectiveDeptId)?.Count ?? 0;

        var kpis = new List<AnalyticsKpiDto>
        {
            new("dept-open-tasks", "Açık Görevler", deptTasks, null, null, AnalyticsKpiPeriod.Monthly, true),
            new("dept-decisions", "Kararlar", deptDecisions, null, null, AnalyticsKpiPeriod.Monthly, true),
            new("dept-meetings", "Toplantılar", meetingData.TotalMeetings, null, null, AnalyticsKpiPeriod.Monthly, true)
        };

        var generatedAt = _dateTimeProvider.UtcNow;
        var dto = new DepartmentDashboardDto(
            effectiveDeptId,
            deptName,
            taskDto,
            decisionDto,
            meetingData,
            approvalsResult.Value!.Count,
            kpis,
            generatedAt);

        await LogAccessAsync(tenantId, AnalyticsDashboardType.Department, effectiveDeptId.Value.ToString(), ct);
        await _cache.SetAsync(cacheKey, dto, CacheTtl, ct);

        return Result.Success(dto);
    }

    public Task<Result<IReadOnlyList<AnalyticsWidgetCatalogItemDto>>> GetWidgetCatalogAsync(CancellationToken ct = default)
    {
        IReadOnlyList<AnalyticsWidgetCatalogItemDto> catalog =
        [
            new("meetings-total", "Toplam Toplantılar", "Meetings", "Toplantı sayısı", AnalyticsChartType.Bar, ["analytics.read"]),
            new("tasks-completion", "Görev Tamamlama", "Tasks", "Görev tamamlama oranı", AnalyticsChartType.Donut, ["analytics.read"]),
            new("decisions-approval", "Karar Onay Oranı", "Decisions", "Karar onay istatistikleri", AnalyticsChartType.Pie, ["analytics.read"]),
            new("workflow-success", "İş Akışı Başarı", "Workflows", "İş akışı başarı oranı", AnalyticsChartType.Line, ["analytics.read"]),
            new("notifications-delivery", "Bildirim Teslimat", "Notifications", "Bildirim teslimat oranı", AnalyticsChartType.Area, ["analytics.read"]),
            new("storage-usage", "Depolama", "Documents", "Belge depolama kullanımı", AnalyticsChartType.Bar, ["analytics.read"]),
            new("microsoft-sync", "Microsoft Sync", "Microsoft", "Senkronizasyon durumu", AnalyticsChartType.Timeline, ["microsoft.read"]),
            new("active-users", "Aktif Kullanıcılar", "Identity", "Aktif kullanıcı sayısı", AnalyticsChartType.Line, ["analytics.executive"]),
            new("department-productivity", "Departman Verimliliği", "Organization", "Departman KPI karşılaştırması", AnalyticsChartType.StackedBar, ["analytics.department"]),
            new("pending-approvals", "Bekleyen Onaylar", "Workflows", "Onay kuyruğu", AnalyticsChartType.Bar, ["analytics.read"]),
            new("overdue-tasks", "Geciken Görevler", "Tasks", "SLA ihlali görevler", AnalyticsChartType.HeatMap, ["analytics.read"]),
            new("audit-activity", "Denetim Aktivitesi", "Audit", "Son denetim kayıtları", AnalyticsChartType.Timeline, ["audit.logs.read"])
        ];

        return Task.FromResult(Result.Success(catalog));
    }

    public async Task<Result<IReadOnlyList<AnalyticsWidgetLayoutDto>>> GetUserWidgetLayoutAsync(Guid? dashboardId = null, CancellationToken ct = default)
    {
        if (!TryGetActor(out var tenantId, out var userId, out var error))
        {
            return Result.Failure<IReadOnlyList<AnalyticsWidgetLayoutDto>>(error);
        }

        var query = _db.UserDashboards.Include(d => d.Widgets).Where(d => d.TenantId == tenantId && d.UserId == userId);
        if (dashboardId.HasValue)
        {
            query = query.Where(d => d.Id == dashboardId.Value);
        }
        else
        {
            query = query.Where(d => d.IsDefault);
        }

        var dashboard = await query.FirstOrDefaultAsync(ct);
        if (dashboard is null)
        {
            return Result.Success<IReadOnlyList<AnalyticsWidgetLayoutDto>>(Array.Empty<AnalyticsWidgetLayoutDto>());
        }

        var layouts = dashboard.Widgets
            .OrderBy(w => w.DisplayOrder)
            .Select(w => new AnalyticsWidgetLayoutDto(
                w.Id, w.WidgetType, w.Title, w.ConfigurationJson,
                w.DisplayOrder, w.IsPinned, w.IsHidden, w.Width, w.Height, w.LayoutX, w.LayoutY))
            .ToList();

        return Result.Success<IReadOnlyList<AnalyticsWidgetLayoutDto>>(layouts);
    }

    public async Task<Result> SaveUserWidgetLayoutAsync(SaveAnalyticsLayoutRequest request, CancellationToken ct = default)
    {
        if (!TryGetActor(out var tenantId, out var userId, out var error))
        {
            return Result.Failure(error);
        }

        var dashboard = await _db.UserDashboards
            .Include(d => d.Widgets)
            .FirstOrDefaultAsync(d => d.Id == request.DashboardId && d.TenantId == tenantId && d.UserId == userId, ct);

        if (dashboard is null)
        {
            return Result.Failure(Error.NotFound("Analytics.Dashboard.NotFound", "Dashboard was not found."));
        }

        var now = _dateTimeProvider.UtcNow;
        dashboard.UpdateLayout(request.LayoutJson, userId, now);

        var existing = dashboard.Widgets.ToDictionary(w => w.Id);
        var retained = new HashSet<Guid>();

        foreach (var item in request.Widgets)
        {
            if (item.WidgetId.HasValue && existing.TryGetValue(item.WidgetId.Value, out var widget))
            {
                widget.UpdateLayout(item.Title, item.ConfigurationJson, item.DisplayOrder,
                    item.IsPinned, item.IsHidden, item.Width, item.Height, item.LayoutX, item.LayoutY);
                retained.Add(widget.Id);
            }
            else
            {
                var created = dashboard.AddWidget(item.WidgetType, item.Title, item.ConfigurationJson, item.DisplayOrder, userId, now);
                created.UpdateLayout(item.Title, item.ConfigurationJson, item.DisplayOrder,
                    item.IsPinned, item.IsHidden, item.Width, item.Height, item.LayoutX, item.LayoutY);
                _db.Set<DashboardWidget>().Add(created);
            }
        }

        var requestIds = request.Widgets.Where(w => w.WidgetId.HasValue).Select(w => w.WidgetId!.Value).ToHashSet();
        var toRemove = dashboard.Widgets.Where(w => !requestIds.Contains(w.Id)).ToList();
        _db.Set<DashboardWidget>().RemoveRange(toRemove);

        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<IReadOnlyList<AnalyticsKpiDto>>> GetKpisAsync(AnalyticsGlobalFilter? filter = null, CancellationToken ct = default)
    {
        var executive = await GetExecutiveDashboardAsync(filter, ct);
        if (!executive.IsSuccess)
        {
            return Result.Failure<IReadOnlyList<AnalyticsKpiDto>>(executive.Error);
        }

        var kpiDefs = await _db.Set<AnalyticsKpiDefinition>()
            .Where(k => k.IsActive)
            .ToListAsync(ct);

        var kpis = executive.Value!.Kpis.ToList();
        foreach (var def in kpiDefs)
        {
            var match = kpis.FirstOrDefault(k => k.Code == def.Code);
            if (match is null)
            {
                kpis.Add(new AnalyticsKpiDto(def.Code, def.Name, 0, def.TargetValue, null, def.Period, false));
            }
            else
            {
                var idx = kpis.IndexOf(match);
                kpis[idx] = match with { TargetValue = def.TargetValue, Name = def.Name };
            }
        }

        return Result.Success<IReadOnlyList<AnalyticsKpiDto>>(kpis);
    }

    public async Task<Result<AnalyticsExportResultDto>> ExportReportAsync(AnalyticsExportRequest request, CancellationToken ct = default)
    {
        var rows = await BuildReportRowsAsync(request.ReportType, request.Filter, ct);
        if (rows is null)
        {
            return Result.Failure<AnalyticsExportResultDto>(Error.Validation("Analytics.Export", "Report could not be generated."));
        }

        var title = $"{request.ReportType} Report";
        var result = AnalyticsExportService.Export(title, rows, request.Format);
        return Result.Success(result);
    }

    public async Task<Result<Guid>> CreateScheduledReportAsync(CreateScheduledReportRequest request, CancellationToken ct = default)
    {
        if (!TryGetActor(out var tenantId, out var userId, out var error))
        {
            return Result.Failure<Guid>(error);
        }

        var now = _dateTimeProvider.UtcNow;
        var entity = AnalyticsScheduledReport.Create(
            tenantId, request.Name, request.ReportType, request.Format, request.Frequency,
            userId, now, request.FilterJson, request.RecipientUserId);

        var cron = request.Frequency switch
        {
            AnalyticsScheduleFrequency.Daily => "0 6 * * *",
            AnalyticsScheduleFrequency.Weekly => "0 6 * * 1",
            AnalyticsScheduleFrequency.Monthly => "0 6 1 * *",
            _ => "0 6 * * *"
        };

        entity.SetCronExpression(cron);
        await _db.Set<AnalyticsScheduledReport>().AddAsync(entity, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _reportDispatcher.ScheduleReport(entity.Id, cron);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success(entity.Id);
    }

    public async Task<Result<PaginatedList<ScheduledReportDto>>> SearchScheduledReportsAsync(PaginationRequest pagination, CancellationToken ct = default)
    {
        if (!TryGetTenant(out var tenantId, out var error))
        {
            return Result.Failure<PaginatedList<ScheduledReportDto>>(error);
        }

        var query = _db.Set<AnalyticsScheduledReport>().Where(r => r.TenantId == tenantId);
        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(r => r.CreatedAt)
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .Select(r => new ScheduledReportDto(
                r.Id, r.Name, r.ReportType, r.Format, r.Frequency, r.IsActive, r.LastRunAt, r.CreatedAt))
            .ToListAsync(ct);

        return Result.Success(new PaginatedList<ScheduledReportDto>(items, total, pagination.PageNumber, pagination.PageSize));
    }

    public async Task<Result> ProcessScheduledReportAsync(Guid scheduledReportId, CancellationToken ct = default)
    {
        var report = await _db.Set<AnalyticsScheduledReport>().FirstOrDefaultAsync(r => r.Id == scheduledReportId, ct);
        if (report is null)
        {
            return Result.Failure(Error.NotFound("Analytics.ScheduledReport.NotFound", "Scheduled report was not found."));
        }

        AnalyticsGlobalFilter? filter = null;
        if (!string.IsNullOrWhiteSpace(report.FilterJson))
        {
            filter = JsonSerializer.Deserialize<AnalyticsGlobalFilter>(report.FilterJson);
        }

        var export = await ExportReportAsync(new AnalyticsExportRequest(report.ReportType, report.Format, filter), ct);
        if (!export.IsSuccess)
        {
            return Result.Failure(export.Error);
        }

        report.RecordRun(_dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);

        // Email-ready provider stub: payload prepared, delivery delegated to notification platform.
        return Result.Success();
    }

    public async Task<Result<AnalyticsSearchResultDto>> SearchAsync(string keywords, CancellationToken ct = default)
    {
        var term = keywords.Trim().ToLowerInvariant();
        var catalog = await GetWidgetCatalogAsync(ct);
        var dashboards = await _db.UserDashboards
            .Where(d => d.Name.ToLower().Contains(term))
            .Take(10)
            .Select(d => new AnalyticsSearchHitDto(d.Id.ToString(), d.Name, "Dashboard", $"/dashboard/settings"))
            .ToListAsync(ct);

        var widgets = catalog.Value!
            .Where(w => w.Title.ToLower().Contains(term) || w.Category.ToLower().Contains(term))
            .Select(w => new AnalyticsSearchHitDto(w.WidgetType, w.Title, w.Category, "/dashboard/widgets"))
            .ToList();

        var reports = Enum.GetValues<AnalyticsReportType>()
            .Where(r => r.ToString().ToLowerInvariant().Contains(term))
            .Select(r => new AnalyticsSearchHitDto(r.ToString(), $"{r} Report", "Report", "/dashboard/reports"))
            .ToList();

        return Result.Success(new AnalyticsSearchResultDto(dashboards, widgets, reports));
    }

    public Task InvalidateCacheAsync(Guid tenantId, CancellationToken ct = default) =>
        _cache.RemoveTenantAsync(tenantId, ct);

    private async Task<MeetingAnalyticsDto> GetMeetingAnalyticsAsync(Guid tenantId, AnalyticsGlobalFilter? filter, CancellationToken ct)
    {
        var query = _db.Meetings.AsNoTracking().Where(m => m.TenantId == tenantId);

        if (filter?.From is not null) query = query.Where(m => m.StartAt >= filter.From.Value);
        if (filter?.To is not null) query = query.Where(m => m.StartAt <= filter.To.Value);
        if (filter?.DepartmentId is not null) query = query.Where(m => m.DepartmentId == filter.DepartmentId);
        if (filter?.CompanyId is not null) query = query.Where(m => m.CompanyId == filter.CompanyId);

        var total = await query.CountAsync(ct);
        var completed = await query.CountAsync(m => m.Status == MeetingStatus.Completed, ct);
        var cancelled = await query.CountAsync(m => m.Status == MeetingStatus.Cancelled, ct);

        var avgDuration = 0.0;
        var completedMeetings = await query
            .Where(m => m.Status == MeetingStatus.Completed)
            .Select(m => new { m.StartAt, m.EndAt })
            .ToListAsync(ct);
        if (completedMeetings.Count > 0)
        {
            avgDuration = completedMeetings.Average(m => (m.EndAt - m.StartAt).TotalMinutes);
        }

        var from = filter?.From ?? _dateTimeProvider.UtcNow.AddDays(-30);
        var trends = await query
            .Where(m => m.StartAt >= from)
            .GroupBy(m => m.StartAt.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .OrderBy(g => g.Date)
            .Take(30)
            .ToListAsync(ct);

        var trendPoints = trends
            .Select(t => new AnalyticsDataPointDto(t.Date.ToString("yyyy-MM-dd"), t.Count, new DateTimeOffset(t.Date, TimeSpan.Zero)))
            .ToList();

        return new MeetingAnalyticsDto(total, completed, cancelled, avgDuration, trendPoints);
    }

    private async Task<IdentityAnalyticsDto> GetIdentityAnalyticsAsync(Guid tenantId, CancellationToken ct)
    {
        var activeUsers = await _db.UserTenantMemberships.CountAsync(m => m.TenantId == tenantId, ct);
        var todayStart = new DateTimeOffset(_dateTimeProvider.UtcNow.UtcDateTime.Date, TimeSpan.Zero);
        var dailyLogins = await _db.UserLoginHistories
            .CountAsync(h => h.TenantId == tenantId && h.Succeeded && h.OccurredAt >= todayStart, ct);

        var loginTrend = await _db.UserLoginHistories
            .Where(h => h.TenantId == tenantId && h.Succeeded && h.OccurredAt >= todayStart.AddDays(-14))
            .GroupBy(h => h.OccurredAt.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .OrderBy(g => g.Date)
            .ToListAsync(ct);

        var points = loginTrend
            .Select(t => new AnalyticsDataPointDto(t.Date.ToString("yyyy-MM-dd"), t.Count, new DateTimeOffset(t.Date, TimeSpan.Zero)))
            .ToList();

        return new IdentityAnalyticsDto(activeUsers, dailyLogins, points);
    }

    private static IReadOnlyList<AnalyticsKpiDto> BuildExecutiveKpis(
        TaskDashboardDto tasks,
        DecisionDashboardDto decisions,
        WorkflowDashboardDto workflows,
        NotificationDashboardDto notifications,
        MeetingAnalyticsDto meetings)
    {
        var totalTasks = tasks.ByStatus.Sum(s => s.Count);
        var completedTasks = tasks.ByStatus.FirstOrDefault(s => s.Status == WorkTaskStatus.Done)?.Count ?? 0;
        var taskRate = totalTasks == 0 ? 0 : (decimal)completedTasks / totalTasks * 100;

        var totalDecisions = decisions.ByStatus.Sum(s => s.Count);
        var approved = decisions.ByStatus.FirstOrDefault(s => s.Status == DecisionStatus.Approved)?.Count ?? 0;
        var decisionRate = totalDecisions == 0 ? 0 : (decimal)approved / totalDecisions * 100;

        var wfTotal = workflows.InstancesByStatus.Sum(s => s.Count);
        var wfCompleted = workflows.InstancesByStatus.FirstOrDefault(s => s.Status == WorkflowRunStatus.Completed)?.Count ?? 0;
        var wfRate = wfTotal == 0 ? 0 : (decimal)wfCompleted / wfTotal * 100;

        var overdue = tasks.OverdueTasks.Count;

        return
        [
            new("meetings-total", "Toplam Toplantılar", meetings.TotalMeetings, null, null, AnalyticsKpiPeriod.Monthly, true),
            new("meetings-completed", "Tamamlanan Toplantılar", meetings.CompletedMeetings, null, null, AnalyticsKpiPeriod.Monthly, true),
            new("task-completion-rate", "Görev Tamamlama Oranı", taskRate, 85, null, AnalyticsKpiPeriod.Monthly, taskRate >= 85),
            new("decision-approval-rate", "Karar Onay Oranı", decisionRate, 90, null, AnalyticsKpiPeriod.Monthly, decisionRate >= 90),
            new("workflow-success-rate", "İş Akışı Başarı", wfRate, 95, null, AnalyticsKpiPeriod.Monthly, wfRate >= 95),
            new("overdue-tasks", "Geciken Görevler", overdue, 0, null, AnalyticsKpiPeriod.Monthly, overdue == 0),
            new("pending-approvals", "Bekleyen Onaylar", workflows.ApprovalQueue.Count, null, null, AnalyticsKpiPeriod.Monthly, true),
            new("notification-delivery-rate", "Bildirim Teslimat", (decimal)notifications.SuccessRate.SuccessRatePercent, 98, null, AnalyticsKpiPeriod.Monthly, notifications.SuccessRate.SuccessRatePercent >= 98),
            new("avg-meeting-duration", "Ort. Toplantı Süresi (dk)", (decimal)meetings.AverageDurationMinutes, null, null, AnalyticsKpiPeriod.Monthly, true)
        ];
    }

    private static IReadOnlyList<AnalyticsChartSeriesDto> BuildExecutiveCharts(
        MeetingAnalyticsDto meetings,
        TaskDashboardDto tasks,
        DecisionDashboardDto decisions)
    {
        return
        [
            new("Meeting Trends", AnalyticsChartType.Line, meetings.MeetingTrends),
            new("Tasks by Status", AnalyticsChartType.Bar, tasks.ByStatus.Select(s => new AnalyticsDataPointDto(s.Status.ToString(), s.Count)).ToList()),
            new("Decisions by Status", AnalyticsChartType.Pie, decisions.ByStatus.Select(s => new AnalyticsDataPointDto(s.Status.ToString(), s.Count)).ToList())
        ];
    }

    private async Task<List<(string Label, string Value)>?> BuildReportRowsAsync(
        AnalyticsReportType reportType, AnalyticsGlobalFilter? filter, CancellationToken ct)
    {
        return reportType switch
        {
            AnalyticsReportType.Meeting => await BuildMeetingReportAsync(filter, ct),
            AnalyticsReportType.Task => await BuildTaskReportAsync(ct),
            AnalyticsReportType.Decision => await BuildDecisionReportAsync(ct),
            AnalyticsReportType.Workflow => await BuildWorkflowReportAsync(ct),
            AnalyticsReportType.Notification => await BuildNotificationReportAsync(ct),
            AnalyticsReportType.Microsoft => await BuildMicrosoftReportAsync(ct),
            AnalyticsReportType.Audit => await BuildAuditReportAsync(filter, ct),
            AnalyticsReportType.Department => await BuildDepartmentReportAsync(filter, ct),
            AnalyticsReportType.User => await BuildUserReportAsync(ct),
            _ => null
        };
    }

    private async Task<List<(string, string)>> BuildMeetingReportAsync(AnalyticsGlobalFilter? filter, CancellationToken ct)
    {
        if (!TryGetTenant(out var tenantId, out _)) return [];
        var m = await GetMeetingAnalyticsAsync(tenantId, filter, ct);
        return
        [
            ("Total", m.TotalMeetings.ToString()),
            ("Completed", m.CompletedMeetings.ToString()),
            ("Cancelled", m.CancelledMeetings.ToString()),
            ("Avg Duration (min)", m.AverageDurationMinutes.ToString("F1"))
        ];
    }

    private async Task<List<(string, string)>> BuildTaskReportAsync(CancellationToken ct)
    {
        var dash = await _taskService.GetDashboardAsync(ct);
        if (!dash.IsSuccess) return [];
        return dash.Value!.ByStatus.Select(s => (s.Status.ToString(), s.Count.ToString())).ToList();
    }

    private async Task<List<(string, string)>> BuildDecisionReportAsync(CancellationToken ct)
    {
        var dash = await _decisionService.GetDashboardAsync(ct);
        if (!dash.IsSuccess) return [];
        return dash.Value!.ByStatus.Select(s => (s.Status.ToString(), s.Count.ToString())).ToList();
    }

    private async Task<List<(string, string)>> BuildWorkflowReportAsync(CancellationToken ct)
    {
        var dash = await _workflowService.GetDashboardAsync(ct);
        if (!dash.IsSuccess) return [];
        return dash.Value!.InstancesByStatus.Select(s => (s.Status.ToString(), s.Count.ToString())).ToList();
    }

    private async Task<List<(string, string)>> BuildNotificationReportAsync(CancellationToken ct)
    {
        var dash = await _notificationService.GetDashboardAsync(ct);
        if (!dash.IsSuccess) return [];
        return [("Delivery Rate %", dash.Value!.SuccessRate.SuccessRatePercent.ToString("F1"))];
    }

    private async Task<List<(string, string)>> BuildMicrosoftReportAsync(CancellationToken ct)
    {
        var dash = await _microsoft365Service.GetDashboardAsync(ct);
        if (!dash.IsSuccess) return [];
        return
        [
            ("Connected", dash.Value!.IsConnected.ToString()),
            ("Failed Sync 24h", dash.Value.FailedSyncJobsLast24h.ToString()),
            ("Mail Queue", dash.Value.MailQueuePending.ToString())
        ];
    }

    private async Task<List<(string, string)>> BuildAuditReportAsync(AnalyticsGlobalFilter? filter, CancellationToken ct)
    {
        var logs = await _auditQueryService.GetAuditLogsAsync(
            new AuditLogFilter(filter?.UserId, null, null, filter?.From, filter?.To, null),
            new PaginationRequest(1, 100), ct);
        if (!logs.IsSuccess) return [];
        return logs.Value!.Items.Select(l => ($"{l.Action} {l.EntityType}", l.Timestamp.ToString("O"))).ToList();
    }

    private async Task<List<(string, string)>> BuildDepartmentReportAsync(AnalyticsGlobalFilter? filter, CancellationToken ct)
    {
        if (filter?.DepartmentId is not Guid deptId) return [("Error", "DepartmentId required")];
        var dash = await GetDepartmentDashboardAsync(deptId, filter, ct);
        if (!dash.IsSuccess) return [];
        return
        [
            ("Department", dash.Value!.DepartmentName ?? dash.Value.DepartmentId.ToString()!),
            ("Meetings", dash.Value.Meetings.TotalMeetings.ToString()),
            ("Pending Approvals", dash.Value.PendingApprovals.ToString())
        ];
    }

    private async Task<List<(string, string)>> BuildUserReportAsync(CancellationToken ct)
    {
        if (!TryGetTenant(out var tenantId, out _)) return [];
        var identity = await GetIdentityAnalyticsAsync(tenantId, ct);
        return
        [
            ("Active Users", identity.ActiveUsers.ToString()),
            ("Daily Logins", identity.DailyLogins.ToString())
        ];
    }

    private async Task LogAccessAsync(Guid tenantId, AnalyticsDashboardType type, string? departmentId, CancellationToken ct)
    {
        if (!_currentUserContext.IsAuthenticated || !_currentUserContext.UserId.HasValue)
        {
            return;
        }

        var log = AnalyticsDashboardAccessLog.Create(
            tenantId, _currentUserContext.UserId.Value, type, _dateTimeProvider.UtcNow, departmentId);
        await _db.Set<AnalyticsDashboardAccessLog>().AddAsync(log, ct);
        await _unitOfWork.SaveChangesAsync(ct);
    }

    private async Task PublishLiveCountersAsync(Guid tenantId, ExecutiveDashboardDto dto, CancellationToken ct)
    {
        var update = new AnalyticsLiveUpdateDto("executive", "meetings-total", dto.Meetings.TotalMeetings, dto.GeneratedAt);
        await _livePublisher.PublishToTenantAsync(tenantId, update, ct);
    }

    private bool TryGetTenant(out Guid tenantId, out Error error)
    {
        if (_tenantContext.HasTenant && _tenantContext.TenantId.HasValue)
        {
            tenantId = _tenantContext.TenantId.Value;
            error = default!;
            return true;
        }

        tenantId = default;
        error = Error.Forbidden("Analytics.TenantRequired", "Tenant context is required.");
        return false;
    }

    private bool TryGetActor(out Guid tenantId, out Guid userId, out Error error)
    {
        if (!TryGetTenant(out tenantId, out error))
        {
            userId = default;
            return false;
        }

        if (_currentUserContext.IsAuthenticated && _currentUserContext.UserId.HasValue)
        {
            userId = _currentUserContext.UserId.Value;
            error = default!;
            return true;
        }

        userId = default;
        error = Error.Forbidden("Analytics.UserRequired", "Authenticated user is required.");
        return false;
    }
}
