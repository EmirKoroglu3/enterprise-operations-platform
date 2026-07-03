using EOP.Application.Analytics;
using EOP.Application.Analytics.Models;
using FluentAssertions;
using Xunit;

namespace EOP.Application.Tests.Analytics;

public class AnalyticsValidatorTests
{
    [Fact]
    public void SearchAnalyticsQueryValidator_Should_Fail_When_Keywords_Too_Short()
    {
        var validator = new SearchAnalyticsQueryValidator();
        var result = validator.Validate(new SearchAnalyticsQuery("a"));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void ExportAnalyticsReportCommandValidator_Should_Fail_When_Invalid_ReportType()
    {
        var validator = new ExportAnalyticsReportCommandValidator();
        var result = validator.Validate(new ExportAnalyticsReportCommand(
            new AnalyticsExportRequest((Domain.Analytics.Enums.AnalyticsReportType)999, Domain.Analytics.Enums.AnalyticsExportFormat.Csv)));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CreateScheduledAnalyticsReportCommandValidator_Should_Fail_When_Name_Empty()
    {
        var validator = new CreateScheduledAnalyticsReportCommandValidator();
        var result = validator.Validate(new CreateScheduledAnalyticsReportCommand(
            new CreateScheduledReportRequest("", Domain.Analytics.Enums.AnalyticsReportType.Task,
                Domain.Analytics.Enums.AnalyticsExportFormat.Csv, Domain.Analytics.Enums.AnalyticsScheduleFrequency.Daily)));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void SaveAnalyticsWidgetLayoutCommandValidator_Should_Fail_When_DashboardId_Empty()
    {
        var validator = new SaveAnalyticsWidgetLayoutCommandValidator();
        var result = validator.Validate(new SaveAnalyticsWidgetLayoutCommand(
            new SaveAnalyticsLayoutRequest(Guid.Empty, "[]", [])));
        result.IsValid.Should().BeFalse();
    }
}
