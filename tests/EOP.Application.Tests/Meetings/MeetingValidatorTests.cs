using EOP.Application.Meetings.Commands;
using EOP.Application.Meetings.Queries;
using EOP.Application.Meetings.Catalog;
using EOP.Application.Meetings.Catalog.Commands;
using EOP.Application.Meetings.Participants;
using EOP.Application.Meetings.Documents;
using EOP.Domain.Meetings.Enums;
using FluentAssertions;
using Xunit;

namespace EOP.Application.Tests.Meetings;

public class MeetingValidatorTests
{
    [Fact]
    public void GetMeetingsQueryValidator_Should_Fail_When_PageNumber_Is_Zero()
    {
        var validator = new GetMeetingsQueryValidator();
        var result = validator.Validate(new GetMeetingsQuery(0, 20, null));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CreateMeetingCommandValidator_Should_Fail_When_Title_Is_Empty()
    {
        var validator = new CreateMeetingCommandValidator();
        var result = validator.Validate(new CreateMeetingCommand(
            string.Empty,
            DateTimeOffset.UtcNow,
            DateTimeOffset.UtcNow.AddHours(1)));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void RescheduleMeetingCommandValidator_Should_Fail_When_End_Before_Start()
    {
        var validator = new RescheduleMeetingCommandValidator();
        var start = DateTimeOffset.UtcNow;
        var result = validator.Validate(new RescheduleMeetingCommand(Guid.NewGuid(), start, start.AddHours(-1)));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CreateMeetingRoomCommandValidator_Should_Fail_When_Capacity_Is_Zero()
    {
        var validator = new CreateMeetingRoomCommandValidator();
        var result = validator.Validate(new CreateMeetingRoomCommand("Room A", "RA", 0));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void AddExternalParticipantCommandValidator_Should_Fail_When_Email_Is_Invalid()
    {
        var validator = new AddExternalParticipantCommandValidator();
        var result = validator.Validate(new AddExternalParticipantCommand(Guid.NewGuid(), "not-an-email", null));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void GetCalendarQueryValidator_Should_Pass_With_Valid_ReferenceDate()
    {
        var validator = new GetCalendarQueryValidator();
        var result = validator.Validate(new GetCalendarQuery(CalendarScope.Personal, CalendarView.Month, DateTimeOffset.UtcNow));
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void GetMeetingsQueryValidator_Should_Fail_When_StartTo_Before_StartFrom()
    {
        var validator = new GetMeetingsQueryValidator();
        var start = DateTimeOffset.UtcNow;
        var result = validator.Validate(new GetMeetingsQuery(1, 20, null, null, start, start.AddHours(-1)));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CancelMeetingCommandValidator_Should_Fail_When_Reason_Too_Long()
    {
        var validator = new CancelMeetingCommandValidator();
        var result = validator.Validate(new CancelMeetingCommand(Guid.NewGuid(), new string('x', 1001)));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void UpdateMeetingCommandValidator_Should_Fail_When_Title_Is_Empty()
    {
        var validator = new UpdateMeetingCommandValidator();
        var result = validator.Validate(new UpdateMeetingCommand(
            Guid.NewGuid(),
            string.Empty,
            DateTimeOffset.UtcNow,
            DateTimeOffset.UtcNow.AddHours(1),
            null,
            "UTC",
            MeetingFormat.Online,
            MeetingScope.Internal,
            MeetingPriority.Medium,
            null,
            null,
            null,
            null,
            null,
            null,
            null));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void AddDocumentCommandValidator_Should_Fail_When_File_Too_Large()
    {
        var validator = new AddDocumentCommandValidator();
        var result = validator.Validate(new AddDocumentCommand(
            Guid.NewGuid(),
            MeetingDocumentType.Attachment,
            "file.pdf",
            "application/pdf",
            60_000_000,
            "storage/key"));
        result.IsValid.Should().BeFalse();
    }
}
