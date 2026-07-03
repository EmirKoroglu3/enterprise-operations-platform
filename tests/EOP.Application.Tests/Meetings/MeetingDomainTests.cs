using EOP.Domain.Meetings.Entities;
using EOP.Domain.Meetings.Enums;
using EOP.SharedKernel.Exceptions;
using FluentAssertions;
using Xunit;

namespace EOP.Application.Tests.Meetings;

public class MeetingDomainTests
{
    private static readonly Guid TenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid OrganizerId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly DateTimeOffset Now = DateTimeOffset.UtcNow;

    [Fact]
    public void CreateDraft_Should_Throw_When_Title_Is_Empty()
    {
        var act = () => Meeting.CreateDraft(
            TenantId,
            "  ",
            OrganizerId,
            Now,
            Now.AddHours(1),
            OrganizerId,
            Now);

        act.Should().Throw<DomainException>().WithMessage("*title*");
    }

    [Fact]
    public void UpdateDetails_Should_Throw_When_Title_Is_Empty()
    {
        var meeting = CreateSampleMeeting();

        var act = () => meeting.UpdateDetails(
            string.Empty,
            null,
            Now.AddDays(1),
            Now.AddDays(1).AddHours(1),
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
            null,
            OrganizerId,
            Now);

        act.Should().Throw<DomainException>().WithMessage("*title*");
    }

    [Fact]
    public void SyncLabels_Should_Remove_Unselected_Labels()
    {
        var meeting = CreateSampleMeeting();
        var labelA = Guid.NewGuid();
        var labelB = Guid.NewGuid();

        meeting.AssignLabel(labelA, OrganizerId, Now);
        meeting.AssignLabel(labelB, OrganizerId, Now);

        meeting.SyncLabels([labelA], OrganizerId, Now);

        meeting.Labels.Select(l => l.LabelId).Should().BeEquivalentTo([labelA]);
    }

    [Fact]
    public void Reschedule_Should_Copy_NonOrganizer_Participants_And_Labels()
    {
        var meeting = CreateSampleMeeting();
        var labelId = Guid.NewGuid();
        meeting.AssignLabel(labelId, OrganizerId, Now);

        var guest = MeetingParticipant.CreateUser(
            meeting.Id,
            TenantId,
            Guid.NewGuid(),
            ParticipantRole.Participant,
            AttendanceRequirement.Optional,
            OrganizerId,
            Now);

        meeting.AddParticipant(guest, OrganizerId, Now);

        var rescheduled = meeting.Reschedule(Now.AddDays(2), Now.AddDays(2).AddHours(1), OrganizerId, Now);

        rescheduled.Labels.Select(l => l.LabelId).Should().Contain(labelId);
        rescheduled.Participants.Should().HaveCount(2);
        rescheduled.Participants.Should().Contain(p => p.Role == ParticipantRole.Organizer);
        rescheduled.Participants.Should().Contain(p => p.Role == ParticipantRole.Participant);
    }

    [Fact]
    public void AddParticipant_Should_Prevent_Second_Organizer()
    {
        var meeting = CreateSampleMeeting();
        var secondOrganizer = MeetingParticipant.CreateUser(
            meeting.Id,
            TenantId,
            Guid.NewGuid(),
            ParticipantRole.Organizer,
            AttendanceRequirement.Required,
            OrganizerId,
            Now);

        var act = () => meeting.AddParticipant(secondOrganizer, OrganizerId, Now);

        act.Should().Throw<DomainException>().WithMessage("*organizer*");
    }

    [Fact]
    public void Participant_CanBeActedOnBy_Should_Match_User_Department_And_Role()
    {
        var userId = Guid.NewGuid();
        var departmentId = Guid.NewGuid();
        var roleId = Guid.NewGuid();

        var userParticipant = MeetingParticipant.CreateUser(
            Guid.NewGuid(), TenantId, userId, ParticipantRole.Participant, AttendanceRequirement.Optional, userId, Now);
        var departmentParticipant = MeetingParticipant.CreateDepartment(
            Guid.NewGuid(), TenantId, departmentId, ParticipantRole.Participant, AttendanceRequirement.Optional, userId, Now);
        var roleParticipant = MeetingParticipant.CreateRole(
            Guid.NewGuid(), TenantId, roleId, ParticipantRole.Participant, AttendanceRequirement.Optional, userId, Now);

        userParticipant.CanBeActedOnBy(userId, [], []).Should().BeTrue();
        departmentParticipant.CanBeActedOnBy(userId, [departmentId], []).Should().BeTrue();
        roleParticipant.CanBeActedOnBy(userId, [], [roleId]).Should().BeTrue();
        userParticipant.CanBeActedOnBy(Guid.NewGuid(), [], []).Should().BeFalse();
    }

    [Fact]
    public void RemoveDocument_Should_Respect_Editable_Status()
    {
        var meeting = CreateSampleMeeting();
        var document = MeetingDocument.Create(
            TenantId,
            meeting.Id,
            MeetingDocumentType.Attachment,
            "file.pdf",
            "application/pdf",
            1024,
            "storage/key",
            OrganizerId,
            Now);

        meeting.AddDocument(document, OrganizerId, Now);
        meeting.Cancel("Cancelled for test", OrganizerId, Now);

        var act = () => meeting.RemoveDocument(document.Id, OrganizerId, Now);

        act.Should().Throw<DomainException>();
    }

    private static Meeting CreateSampleMeeting() =>
        Meeting.CreateDraft(
            TenantId,
            "Weekly Sync",
            OrganizerId,
            Now.AddHours(1),
            Now.AddHours(2),
            OrganizerId,
            Now);
}
