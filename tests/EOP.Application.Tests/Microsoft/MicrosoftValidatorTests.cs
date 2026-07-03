using EOP.Application.Microsoft;
using EOP.Application.Microsoft.Models;
using FluentAssertions;
using Xunit;

namespace EOP.Application.Tests.Microsoft;

public class MicrosoftValidatorTests
{
    [Fact]
    public void UpsertMicrosoftTenantConfigCommandValidator_Should_Fail_When_TenantId_Empty()
    {
        var validator = new UpsertMicrosoftTenantConfigCommandValidator();
        var result = validator.Validate(new UpsertMicrosoftTenantConfigCommand(
            new UpsertMicrosoftTenantConfigRequest("", "client", null, "http://localhost", "scope", true, true, true, true, true, true, null, null)));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CompleteMicrosoftConnectionCommandValidator_Should_Fail_When_Code_Empty()
    {
        var validator = new CompleteMicrosoftConnectionCommandValidator();
        var result = validator.Validate(new CompleteMicrosoftConnectionCommand(
            new MicrosoftConnectCallbackRequest("", "state")));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void QueueExchangeMailCommandValidator_Should_Fail_When_Email_Invalid()
    {
        var validator = new QueueExchangeMailCommandValidator();
        var result = validator.Validate(new QueueExchangeMailCommand(
            new QueueExchangeMailRequest("not-an-email", "Subject", "<p>body</p>")));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void SendTeamsChatMessageCommandValidator_Should_Fail_When_Content_Empty()
    {
        var validator = new SendTeamsChatMessageCommandValidator();
        var result = validator.Validate(new SendTeamsChatMessageCommand(
            new SendTeamsChatMessageRequest("chat-id", "")));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void SyncMeetingToOutlookCommandValidator_Should_Fail_When_MeetingId_Empty()
    {
        var validator = new SyncMeetingToOutlookCommandValidator();
        var result = validator.Validate(new SyncMeetingToOutlookCommand(
            new SyncMeetingToOutlookRequest(Guid.Empty)));
        result.IsValid.Should().BeFalse();
    }
}
