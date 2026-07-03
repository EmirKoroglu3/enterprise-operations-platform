using EOP.Domain.Meetings.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Meetings.Entities;

public class MeetingParticipant : TenantEntity
{
    private MeetingParticipant()
    {
    }

    public Guid MeetingId { get; private set; }

    public ParticipantRole Role { get; private set; }

    public ParticipantSource Source { get; private set; }

    public AttendanceRequirement AttendanceRequirement { get; private set; }

    public InvitationStatus InvitationStatus { get; private set; } = InvitationStatus.Pending;

    public Guid? UserId { get; private set; }

    public Guid? DepartmentId { get; private set; }

    public Guid? AuthorizationRoleId { get; private set; }

    public string? ExternalEmail { get; private set; }

    public string? ExternalName { get; private set; }

    public DateTimeOffset? RespondedAt { get; private set; }

    public static MeetingParticipant CreateUser(
        Guid meetingId,
        Guid tenantId,
        Guid userId,
        ParticipantRole role,
        AttendanceRequirement attendanceRequirement,
        Guid createdById,
        DateTimeOffset createdAt)
    {
        var participant = new MeetingParticipant
        {
            Id = Guid.NewGuid(),
            MeetingId = meetingId,
            Role = role,
            Source = ParticipantSource.User,
            UserId = userId,
            AttendanceRequirement = attendanceRequirement
        };

        participant.AssignTenant(tenantId);
        participant.MarkAsCreated(createdById, createdAt);

        return participant;
    }

    public static MeetingParticipant CreateDepartment(
        Guid meetingId,
        Guid tenantId,
        Guid departmentId,
        ParticipantRole role,
        AttendanceRequirement attendanceRequirement,
        Guid createdById,
        DateTimeOffset createdAt)
    {
        var participant = new MeetingParticipant
        {
            Id = Guid.NewGuid(),
            MeetingId = meetingId,
            Role = role,
            Source = ParticipantSource.Department,
            DepartmentId = departmentId,
            AttendanceRequirement = attendanceRequirement
        };

        participant.AssignTenant(tenantId);
        participant.MarkAsCreated(createdById, createdAt);

        return participant;
    }

    public static MeetingParticipant CreateRole(
        Guid meetingId,
        Guid tenantId,
        Guid roleId,
        ParticipantRole participantRole,
        AttendanceRequirement attendanceRequirement,
        Guid createdById,
        DateTimeOffset createdAt)
    {
        var participant = new MeetingParticipant
        {
            Id = Guid.NewGuid(),
            MeetingId = meetingId,
            Role = participantRole,
            Source = ParticipantSource.Role,
            AuthorizationRoleId = roleId,
            AttendanceRequirement = attendanceRequirement
        };

        participant.AssignTenant(tenantId);
        participant.MarkAsCreated(createdById, createdAt);

        return participant;
    }

    public static MeetingParticipant CreateExternal(
        Guid meetingId,
        Guid tenantId,
        string email,
        string? name,
        ParticipantRole role,
        AttendanceRequirement attendanceRequirement,
        Guid createdById,
        DateTimeOffset createdAt)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new DomainException("External participant email is required.");
        }

        var participant = new MeetingParticipant
        {
            Id = Guid.NewGuid(),
            MeetingId = meetingId,
            Role = role,
            Source = ParticipantSource.External,
            ExternalEmail = email.Trim().ToLowerInvariant(),
            ExternalName = name?.Trim(),
            AttendanceRequirement = attendanceRequirement
        };

        participant.AssignTenant(tenantId);
        participant.MarkAsCreated(createdById, createdAt);

        return participant;
    }

    public void Respond(InvitationStatus status, DateTimeOffset timestamp)
    {
        InvitationStatus = status;
        RespondedAt = timestamp;
    }

    public bool IsSameTarget(MeetingParticipant other)
    {
        return Source switch
        {
            ParticipantSource.User => other.Source == ParticipantSource.User && other.UserId == UserId,
            ParticipantSource.Department => other.Source == ParticipantSource.Department && other.DepartmentId == DepartmentId,
            ParticipantSource.Role => other.Source == ParticipantSource.Role && other.AuthorizationRoleId == AuthorizationRoleId,
            ParticipantSource.External => other.Source == ParticipantSource.External &&
                string.Equals(other.ExternalEmail, ExternalEmail, StringComparison.OrdinalIgnoreCase),
            _ => false
        };
    }

    public bool CanBeActedOnBy(Guid userId, IReadOnlyCollection<Guid> departmentIds, IReadOnlyCollection<Guid> roleIds)
    {
        return Source switch
        {
            ParticipantSource.User => UserId == userId,
            ParticipantSource.Department => DepartmentId.HasValue && departmentIds.Contains(DepartmentId.Value),
            ParticipantSource.Role => AuthorizationRoleId.HasValue && roleIds.Contains(AuthorizationRoleId.Value),
            _ => false
        };
    }

    public MeetingParticipant CloneFor(Guid meetingId, Guid createdById, DateTimeOffset createdAt)
    {
        var clone = new MeetingParticipant
        {
            Id = Guid.NewGuid(),
            MeetingId = meetingId,
            Role = Role,
            Source = Source,
            AttendanceRequirement = AttendanceRequirement,
            InvitationStatus = InvitationStatus.Pending,
            UserId = UserId,
            DepartmentId = DepartmentId,
            AuthorizationRoleId = AuthorizationRoleId,
            ExternalEmail = ExternalEmail,
            ExternalName = ExternalName
        };

        clone.AssignTenant(TenantId);
        clone.MarkAsCreated(createdById, createdAt);

        return clone;
    }
}

public class MeetingAttendanceRecord : TenantEntity
{
    private MeetingAttendanceRecord()
    {
    }

    public Guid MeetingId { get; private set; }

    public Guid ParticipantId { get; private set; }

    public DateTimeOffset? CheckedInAt { get; private set; }

    public DateTimeOffset? JoinedAt { get; private set; }

    public DateTimeOffset? LeftAt { get; private set; }

    public static MeetingAttendanceRecord Create(
        Guid tenantId,
        Guid meetingId,
        Guid participantId,
        Guid createdById,
        DateTimeOffset createdAt)
    {
        var record = new MeetingAttendanceRecord
        {
            Id = Guid.NewGuid(),
            MeetingId = meetingId,
            ParticipantId = participantId
        };

        record.AssignTenant(tenantId);
        record.MarkAsCreated(createdById, createdAt);

        return record;
    }

    public void CheckIn(DateTimeOffset timestamp) => CheckedInAt = timestamp;

    public void Join(DateTimeOffset timestamp) => JoinedAt = timestamp;

    public void Leave(DateTimeOffset timestamp) => LeftAt = timestamp;
}

public class MeetingDocument : TenantEntity
{
    private MeetingDocument()
    {
    }

    public Guid MeetingId { get; private set; }

    public MeetingDocumentType DocumentType { get; private set; }

    public string FileName { get; private set; } = string.Empty;

    public string ContentType { get; private set; } = string.Empty;

    public long SizeInBytes { get; private set; }

    public string StorageKey { get; private set; } = string.Empty;

    public Guid? StoredFileId { get; private set; }

    public static MeetingDocument Create(
        Guid tenantId,
        Guid meetingId,
        MeetingDocumentType documentType,
        string fileName,
        string contentType,
        long sizeInBytes,
        string storageKey,
        Guid createdById,
        DateTimeOffset createdAt,
        Guid? storedFileId = null)
    {
        var document = new MeetingDocument
        {
            Id = Guid.NewGuid(),
            MeetingId = meetingId,
            DocumentType = documentType,
            FileName = fileName.Trim(),
            ContentType = contentType.Trim(),
            SizeInBytes = sizeInBytes,
            StorageKey = storageKey.Trim(),
            StoredFileId = storedFileId
        };

        document.AssignTenant(tenantId);
        document.MarkAsCreated(createdById, createdAt);

        return document;
    }
}

public class MeetingLabelAssignment : BaseEntity
{
    private MeetingLabelAssignment()
    {
    }

    public Guid MeetingId { get; private set; }

    public Guid TenantId { get; private set; }

    public Guid LabelId { get; private set; }

    public static MeetingLabelAssignment Create(Guid meetingId, Guid tenantId, Guid labelId)
    {
        return new MeetingLabelAssignment
        {
            Id = Guid.NewGuid(),
            MeetingId = meetingId,
            TenantId = tenantId,
            LabelId = labelId
        };
    }
}
