using EOP.Application.Analytics.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Analytics;

public sealed record SaveAnalyticsWidgetLayoutCommand(SaveAnalyticsLayoutRequest Request) : IRequest<Result>;

public sealed class SaveAnalyticsWidgetLayoutCommandValidator : AbstractValidator<SaveAnalyticsWidgetLayoutCommand>
{
    public SaveAnalyticsWidgetLayoutCommandValidator()
    {
        RuleFor(x => x.Request.DashboardId).NotEmpty();
        RuleFor(x => x.Request.LayoutJson).NotNull();
    }
}

public sealed class SaveAnalyticsWidgetLayoutCommandHandler : IRequestHandler<SaveAnalyticsWidgetLayoutCommand, Result>
{
    private readonly IAnalyticsService _service;
    public SaveAnalyticsWidgetLayoutCommandHandler(IAnalyticsService service) => _service = service;
    public Task<Result> Handle(SaveAnalyticsWidgetLayoutCommand request, CancellationToken ct) =>
        _service.SaveUserWidgetLayoutAsync(request.Request, ct);
}

public sealed record ExportAnalyticsReportCommand(AnalyticsExportRequest Request) : IRequest<Result<AnalyticsExportResultDto>>;

public sealed class ExportAnalyticsReportCommandValidator : AbstractValidator<ExportAnalyticsReportCommand>
{
    public ExportAnalyticsReportCommandValidator() => RuleFor(x => x.Request.ReportType).IsInEnum();
}

public sealed class ExportAnalyticsReportCommandHandler : IRequestHandler<ExportAnalyticsReportCommand, Result<AnalyticsExportResultDto>>
{
    private readonly IAnalyticsService _service;
    public ExportAnalyticsReportCommandHandler(IAnalyticsService service) => _service = service;
    public Task<Result<AnalyticsExportResultDto>> Handle(ExportAnalyticsReportCommand request, CancellationToken ct) =>
        _service.ExportReportAsync(request.Request, ct);
}

public sealed record CreateScheduledAnalyticsReportCommand(CreateScheduledReportRequest Request) : IRequest<Result<Guid>>;

public sealed class CreateScheduledAnalyticsReportCommandValidator : AbstractValidator<CreateScheduledAnalyticsReportCommand>
{
    public CreateScheduledAnalyticsReportCommandValidator()
    {
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.ReportType).IsInEnum();
        RuleFor(x => x.Request.Format).IsInEnum();
        RuleFor(x => x.Request.Frequency).IsInEnum();
    }
}

public sealed class CreateScheduledAnalyticsReportCommandHandler : IRequestHandler<CreateScheduledAnalyticsReportCommand, Result<Guid>>
{
    private readonly IAnalyticsService _service;
    public CreateScheduledAnalyticsReportCommandHandler(IAnalyticsService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateScheduledAnalyticsReportCommand request, CancellationToken ct) =>
        _service.CreateScheduledReportAsync(request.Request, ct);
}

public sealed record InvalidateAnalyticsCacheCommand() : IRequest<Result>;

public sealed class InvalidateAnalyticsCacheCommandHandler : IRequestHandler<InvalidateAnalyticsCacheCommand, Result>
{
    private readonly IAnalyticsService _service;
    private readonly EOP.BuildingBlocks.Context.ITenantContext _tenantContext;

    public InvalidateAnalyticsCacheCommandHandler(IAnalyticsService service, EOP.BuildingBlocks.Context.ITenantContext tenantContext)
    {
        _service = service;
        _tenantContext = tenantContext;
    }

    public async Task<Result> Handle(InvalidateAnalyticsCacheCommand request, CancellationToken ct)
    {
        if (!_tenantContext.HasTenant || !_tenantContext.TenantId.HasValue)
        {
            return Result.Failure(Error.Forbidden("Analytics.TenantRequired", "Tenant context is required."));
        }

        await _service.InvalidateCacheAsync(_tenantContext.TenantId.Value, ct);
        return Result.Success();
    }
}
