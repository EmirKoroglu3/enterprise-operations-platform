using EOP.Domain.BackgroundJobs.Entities;
using EOP.Domain.BackgroundJobs.Enums;
using EOP.SharedKernel.Exceptions;
using FluentAssertions;
using Xunit;

namespace EOP.Application.Tests.BackgroundJobs;

public class BackgroundJobDomainTests
{
    private static readonly Guid TenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid UserId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly DateTimeOffset Now = DateTimeOffset.UtcNow;

    [Fact]
    public void CreateDefinition_Should_Throw_When_Name_Empty()
    {
        var act = () => BackgroundJobDefinition.Create(
            TenantId, " ", "job-1", "handler", UserId, Now);

        act.Should().Throw<DomainException>().WithMessage("*name*");
    }

    [Fact]
    public void CreateDefinition_Should_Throw_When_HandlerKey_Empty()
    {
        var act = () => BackgroundJobDefinition.Create(
            TenantId, "Job", "job-1", " ", UserId, Now);

        act.Should().Throw<DomainException>().WithMessage("*handler*");
    }

    [Fact]
    public void RetryPolicy_CalculateRetryDelay_Should_Use_Exponential_Backoff()
    {
        var policy = BackgroundJobRetryPolicy.Create(
            TenantId,
            "Default",
            UserId,
            Now,
            maxAttempts: 5,
            backoffType: BackgroundJobRetryBackoffType.Exponential,
            initialDelaySeconds: 10,
            maxDelaySeconds: 100,
            backoffMultiplier: 2.0);

        policy.CalculateRetryDelay(3).TotalSeconds.Should().Be(40);
    }

    [Fact]
    public void Execution_CanRetry_Should_Be_False_When_MaxAttempts_Reached()
    {
        var execution = BackgroundJobExecution.Create(
            TenantId,
            "handler",
            BackgroundJobScheduleType.OneTime,
            BackgroundJobSourceType.Manual,
            UserId,
            Now,
            maxAttempts: 2);

        execution.BeginAttempt(Now, UserId);
        execution.MarkFailed("error", null, Now, UserId, null, willRetry: false);
        execution.BeginAttempt(Now, UserId);
        execution.MarkFailed("error", null, Now, UserId, null, willRetry: false);

        execution.CanRetry().Should().BeFalse();
    }

    [Fact]
    public void DeadLetterItem_Should_Store_Error_Details()
    {
        var executionId = Guid.NewGuid();
        var item = BackgroundJobDeadLetterItem.Create(
            TenantId,
            executionId,
            "handler",
            "{}",
            "corr-1",
            "failed",
            null,
            3,
            Now,
            Now.AddMinutes(-5),
            UserId);

        item.ExecutionId.Should().Be(executionId);
        item.ErrorMessage.Should().Be("failed");
        item.AttemptCount.Should().Be(3);
    }
}
