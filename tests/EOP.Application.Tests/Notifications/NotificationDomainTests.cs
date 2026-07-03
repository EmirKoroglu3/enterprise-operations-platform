using EOP.Domain.Notifications.Entities;
using EOP.Domain.Notifications.Enums;
using EOP.SharedKernel.Exceptions;
using FluentAssertions;
using Xunit;

namespace EOP.Application.Tests.Notifications;

public class NotificationDomainTests
{
    private static readonly Guid TenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid UserId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly DateTimeOffset Now = DateTimeOffset.UtcNow;

    [Fact]
    public void CreateType_Should_Throw_When_Code_Empty()
    {
        var act = () => NotificationTypeDefinition.Create(TenantId, " ", "Name", UserId, Now);
        act.Should().Throw<DomainException>().WithMessage("*code*");
    }

    [Fact]
    public void CreateNotification_Should_Set_Scheduled_Status_When_ScheduledAt_Provided()
    {
        var scheduled = Now.AddHours(1);
        var notification = NotificationMessage.Create(
            TenantId,
            "Title",
            "Body",
            NotificationPriority.High,
            NotificationSourceModule.Tasks,
            NotificationTriggerEventType.Assigned,
            UserId,
            Now,
            scheduledAt: scheduled);

        notification.Status.Should().Be(NotificationStatus.Scheduled);
        notification.ScheduledAt.Should().Be(scheduled);
    }

    [Fact]
    public void InboxItem_Snooze_Should_Set_State_And_Until()
    {
        var notificationId = Guid.NewGuid();
        var item = NotificationInboxItem.Create(TenantId, notificationId, UserId, UserId, Now);
        var snoozeUntil = Now.AddHours(2);

        item.Snooze(snoozeUntil, UserId);

        item.InboxState.Should().Be(NotificationInboxState.Snoozed);
        item.SnoozedUntil.Should().Be(snoozeUntil);
    }

    [Fact]
    public void Delivery_CanRetry_Should_Be_False_When_MaxAttempts_Reached()
    {
        var delivery = NotificationDelivery.Create(
            TenantId,
            Guid.NewGuid(),
            UserId,
            NotificationChannelType.InApp,
            UserId,
            Now,
            maxAttempts: 1);

        delivery.MarkSending(UserId, Now);
        delivery.MarkFailed("error", Now, UserId, null, willRetry: false);

        delivery.CanRetry().Should().BeFalse();
    }

    [Fact]
    public void UserPreference_CreateDefault_Should_Enable_InApp_And_SignalR()
    {
        var pref = NotificationUserPreference.CreateDefault(TenantId, UserId, UserId, Now);

        pref.EnabledChannelsJson.Should().Contain("0");
        pref.EnabledChannelsJson.Should().Contain("2");
        pref.DeliveryMode.Should().Be(NotificationDeliveryMode.Instant);
    }
}
