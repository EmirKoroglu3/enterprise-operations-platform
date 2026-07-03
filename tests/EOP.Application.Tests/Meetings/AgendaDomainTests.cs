using EOP.Domain.Meetings.Entities;
using EOP.Domain.Meetings.Enums;
using EOP.SharedKernel.Exceptions;
using FluentAssertions;
using Xunit;

namespace EOP.Application.Tests.Meetings;

public class AgendaDomainTests
{
    private static readonly Guid TenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid MeetingId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid UserId = Guid.Parse("33333333-3333-3333-3333-333333333333");
    private static readonly DateTimeOffset Now = DateTimeOffset.UtcNow;

    [Fact]
    public void AgendaItem_Create_Should_Throw_When_Title_Is_Empty()
    {
        var act = () => AgendaItem.Create(
            TenantId, MeetingId, "  ", 0, UserId, UserId, Now);

        act.Should().Throw<DomainException>().WithMessage("*title*");
    }

    [Fact]
    public void AgendaItem_CanBeViewedBy_Should_Respect_Private_Viewers()
    {
        var viewerId = Guid.NewGuid();
        var item = AgendaItem.Create(
            TenantId, MeetingId, "Budget Review", 0, UserId, UserId, Now, isPrivate: true);

        item.CanBeViewedBy(viewerId, canManageMeeting: false).Should().BeFalse();

        item.GrantPrivateAccess(viewerId, UserId, Now);
        item.CanBeViewedBy(viewerId, canManageMeeting: false).Should().BeTrue();
    }

    [Fact]
    public void AgendaItem_SyncTags_Should_Remove_Unselected_Tags()
    {
        var item = AgendaItem.Create(TenantId, MeetingId, "Topic", 0, UserId, UserId, Now);
        var tagA = Guid.NewGuid();
        var tagB = Guid.NewGuid();

        item.AssignTag(tagA, UserId, Now);
        item.AssignTag(tagB, UserId, Now);
        item.SyncTags([tagA], UserId, Now);

        item.Tags.Select(t => t.TagId).Should().BeEquivalentTo([tagA]);
    }

    [Fact]
    public void MeetingLiveSession_Start_Should_Throw_When_Already_InProgress()
    {
        var session = MeetingLiveSession.Create(TenantId, MeetingId, UserId, Now);
        session.Start(UserId, Now);

        var act = () => session.Start(UserId, Now.AddMinutes(1));

        act.Should().Throw<DomainException>().WithMessage("*started*");
    }

    [Fact]
    public void MeetingLiveSession_Pause_And_Resume_Should_Track_Paused_Seconds()
    {
        var session = MeetingLiveSession.Create(TenantId, MeetingId, UserId, Now);
        var start = Now;
        session.Start(UserId, start);
        session.Pause(UserId, start.AddMinutes(5));
        session.Resume(UserId, start.AddMinutes(10));

        session.TotalPausedSeconds.Should().Be(300);
    }

    [Fact]
    public void MeetingLiveSession_Finish_Should_Calculate_Total_Duration()
    {
        var session = MeetingLiveSession.Create(TenantId, MeetingId, UserId, Now);
        var start = Now;
        session.Start(UserId, start);
        session.Pause(UserId, start.AddMinutes(10));
        session.Resume(UserId, start.AddMinutes(20));
        session.Finish(UserId, start.AddHours(1));

        session.GetTotalDurationSeconds().Should().Be(3000);
    }

    [Fact]
    public void MeetingMinutes_Publish_Should_Block_Further_Edits()
    {
        var minutes = MeetingMinutes.Create(TenantId, MeetingId, UserId, Now);
        minutes.AddSection("Intro", "<p>Welcome</p>", 0, null, UserId, Now);
        minutes.Publish(UserId, Now);

        var act = () => minutes.AddSection("Next", "<p>More</p>", 1, null, UserId, Now);

        act.Should().Throw<DomainException>().WithMessage("*draft*");
    }

    [Fact]
    public void MeetingMinutes_RestoreVersion_Should_Replace_Sections()
    {
        var minutes = MeetingMinutes.Create(TenantId, MeetingId, UserId, Now);
        minutes.AddSection("Original", "<p>A</p>", 0, null, UserId, Now);
        var version = minutes.Publish(UserId, Now);
        minutes.RevertToDraft(UserId, Now);

        var snapshots = minutes.Sections.Select(s => s.CreateSnapshot()).ToList();
        minutes.AddSection("Changed", "<p>B</p>", 1, null, UserId, Now);
        minutes.RestoreVersion(snapshots, UserId, Now);

        minutes.Sections.Should().HaveCount(1);
        minutes.Sections.First().Title.Should().Be("Original");
        version.VersionNumber.Should().Be(1);
    }
}
