using EOP.Application.Administration.Common;
using EOP.Application.BackgroundJobs;
using EOP.Application.BackgroundJobs.Models;
using EOP.Domain.BackgroundJobs.Enums;
using FluentAssertions;
using Xunit;

namespace EOP.Application.Tests.BackgroundJobs;

public class BackgroundJobValidatorTests
{
    [Fact]
    public void SearchBackgroundJobExecutionsQueryValidator_Should_Fail_When_Page_Is_Zero()
    {
        var validator = new SearchBackgroundJobExecutionsQueryValidator();
        var result = validator.Validate(new SearchBackgroundJobExecutionsQuery(
            new PaginationRequest(0, 20),
            new BackgroundJobExecutionSearchFilter()));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CreateBackgroundJobDefinitionCommandValidator_Should_Fail_When_Code_Empty()
    {
        var validator = new CreateBackgroundJobDefinitionCommandValidator();
        var result = validator.Validate(new CreateBackgroundJobDefinitionCommand(
            new CreateBackgroundJobDefinitionRequest("Job", "", "handler")));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void ScheduleDelayedBackgroundJobCommandValidator_Should_Fail_When_Delay_Negative()
    {
        var validator = new ScheduleDelayedBackgroundJobCommandValidator();
        var result = validator.Validate(new ScheduleDelayedBackgroundJobCommand(
            new ScheduleDelayedBackgroundJobRequest("handler", TimeSpan.FromSeconds(-1))));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void GetBackgroundJobExecutionAttemptsQueryValidator_Should_Fail_When_Id_Empty()
    {
        var validator = new GetBackgroundJobExecutionAttemptsQueryValidator();
        var result = validator.Validate(new GetBackgroundJobExecutionAttemptsQuery(Guid.Empty));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CancelBackgroundJobExecutionCommandValidator_Should_Fail_When_Reason_Too_Long()
    {
        var validator = new CancelBackgroundJobExecutionCommandValidator();
        var result = validator.Validate(new CancelBackgroundJobExecutionCommand(
            Guid.NewGuid(),
            new string('x', 1001)));

        result.IsValid.Should().BeFalse();
    }
}
