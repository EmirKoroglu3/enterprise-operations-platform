using EOP.Application.Administration.Common;
using EOP.Application.Notifications;
using EOP.Application.Notifications.Models;
using EOP.Domain.Notifications.Enums;
using FluentAssertions;
using Xunit;

namespace EOP.Application.Tests.Notifications;

public class NotificationValidatorTests
{
    [Fact]
    public void SearchNotificationsQueryValidator_Should_Fail_When_Page_Is_Zero()
    {
        var validator = new SearchNotificationsQueryValidator();
        var result = validator.Validate(new SearchNotificationsQuery(
            new PaginationRequest(0, 20),
            new NotificationSearchFilter()));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CreateNotificationTypeCommandValidator_Should_Fail_When_Name_Empty()
    {
        var validator = new CreateNotificationTypeCommandValidator();
        var result = validator.Validate(new CreateNotificationTypeCommand(
            new CreateNotificationTypeRequest("code", "")));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void DispatchNotificationCommandValidator_Should_Fail_When_No_Recipients()
    {
        var validator = new DispatchNotificationCommandValidator();
        var result = validator.Validate(new DispatchNotificationCommand(
            new DispatchNotificationRequest(
                "Title",
                "Body",
                NotificationPriority.Normal,
                NotificationSourceModule.System,
                NotificationTriggerEventType.Created,
                [])));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void UpdateNotificationUserPreferenceCommandValidator_Should_Fail_When_No_Channels()
    {
        var validator = new UpdateNotificationUserPreferenceCommandValidator();
        var result = validator.Validate(new UpdateNotificationUserPreferenceCommand(
            new UpdateNotificationUserPreferenceRequest(
                [],
                NotificationDeliveryMode.Instant,
                null,
                null,
                62,
                NotificationPriority.Normal,
                null,
                true)));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void SnoozeInboxItemCommandValidator_Should_Fail_When_Id_Empty()
    {
        var validator = new SnoozeInboxItemCommandValidator();
        var result = validator.Validate(new SnoozeInboxItemCommand(
            Guid.Empty,
            DateTimeOffset.UtcNow.AddHours(1)));

        result.IsValid.Should().BeFalse();
    }
}
