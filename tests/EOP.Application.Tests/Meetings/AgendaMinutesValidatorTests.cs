using EOP.Application.Meetings.AgendaMinutes;
using EOP.Application.Meetings.AgendaMinutes.Models;
using EOP.Domain.Meetings.Enums;
using FluentAssertions;
using Xunit;

namespace EOP.Application.Tests.Meetings;

public class AgendaMinutesValidatorTests
{
    private static readonly Guid MeetingId = Guid.NewGuid();
    private static readonly Guid UserId = Guid.NewGuid();

    [Fact]
    public void CreateAgendaItemCommandValidator_Should_Fail_When_Title_Is_Empty()
    {
        var validator = new CreateAgendaItemCommandValidator();
        var result = validator.Validate(new CreateAgendaItemCommand(
            MeetingId, string.Empty, 0));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void ReorderAgendaItemsCommandValidator_Should_Fail_When_Items_Empty()
    {
        var validator = new ReorderAgendaItemsCommandValidator();
        var result = validator.Validate(new ReorderAgendaItemsCommand(MeetingId, []));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void AddMinutesSectionCommandValidator_Should_Fail_When_Title_Is_Empty()
    {
        var validator = new AddMinutesSectionCommandValidator();
        var result = validator.Validate(new AddMinutesSectionCommand(
            MeetingId, string.Empty, "<p></p>", 0));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void StartSessionCommandValidator_Should_Pass_With_Valid_MeetingId()
    {
        var validator = new StartSessionCommandValidator();
        var result = validator.Validate(new StartSessionCommand(MeetingId));
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void CreateDiscussionCommandValidator_Should_Fail_When_Title_Is_Empty()
    {
        var validator = new CreateDiscussionCommandValidator();
        var result = validator.Validate(new CreateDiscussionCommand(
            MeetingId, string.Empty, null, null, null));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CreatePendingDecisionCommandValidator_Should_Fail_When_Title_Is_Empty()
    {
        var validator = new CreatePendingDecisionCommandValidator();
        var result = validator.Validate(new CreatePendingDecisionCommand(
            MeetingId, string.Empty, null, null, null));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CreatePendingActionItemCommandValidator_Should_Fail_When_Title_Is_Empty()
    {
        var validator = new CreatePendingActionItemCommandValidator();
        var result = validator.Validate(new CreatePendingActionItemCommand(
            MeetingId, string.Empty, null, null, null, MeetingPriority.Medium, null));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void AddSpeakerNoteCommandValidator_Should_Fail_When_Note_Is_Empty()
    {
        var validator = new AddSpeakerNoteCommandValidator();
        var result = validator.Validate(new AddSpeakerNoteCommand(
            MeetingId, Guid.NewGuid(), UserId, string.Empty, DateTimeOffset.UtcNow));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void RestoreMinutesVersionCommandValidator_Should_Fail_When_VersionId_Empty()
    {
        var validator = new RestoreMinutesVersionCommandValidator();
        var result = validator.Validate(new RestoreMinutesVersionCommand(MeetingId, Guid.Empty));
        result.IsValid.Should().BeFalse();
    }
}
