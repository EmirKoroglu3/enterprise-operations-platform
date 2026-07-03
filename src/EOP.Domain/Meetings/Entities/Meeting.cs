using EOP.Domain.Meetings.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Meetings.Entities;

public class Meeting : TenantEntity
{
    private readonly List<MeetingParticipant> _participants = [];
    private readonly List<MeetingDocument> _documents = [];
    private readonly List<MeetingLabelAssignment> _labels = [];

    private Meeting()
    {
    }

    public string Title { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public Guid OrganizerUserId { get; private set; }

    public Guid? DepartmentId { get; private set; }

    public Guid? CompanyId { get; private set; }

    public Guid? MeetingTypeId { get; private set; }

    public Guid? CategoryId { get; private set; }

    public Guid? TemplateId { get; private set; }

    public Guid? MeetingRoomId { get; private set; }

    public MeetingStatus Status { get; private set; } = MeetingStatus.Draft;

    public MeetingPriority Priority { get; private set; } = MeetingPriority.Medium;

    public MeetingFormat Format { get; private set; } = MeetingFormat.Online;

    public MeetingScope Scope { get; private set; } = MeetingScope.Internal;

    public string TimeZone { get; private set; } = "UTC";

    public DateTimeOffset StartAt { get; private set; }

    public DateTimeOffset EndAt { get; private set; }

    public string? OnlineMeetingUrl { get; private set; }

    public int? Capacity { get; private set; }

    public RecurrenceFrequency RecurrenceFrequency { get; private set; } = RecurrenceFrequency.None;

    public int RecurrenceInterval { get; private set; } = 1;

    public DateTimeOffset? RecurrenceEndDate { get; private set; }

    public string? RecurrenceDaysOfWeek { get; private set; }

    public Guid? RescheduledFromMeetingId { get; private set; }

    public string? CancellationReason { get; private set; }

    public DateTimeOffset? PublishedAt { get; private set; }

    public DateTimeOffset? CancelledAt { get; private set; }

    public IReadOnlyCollection<MeetingParticipant> Participants => _participants.AsReadOnly();

    public IReadOnlyCollection<MeetingDocument> Documents => _documents.AsReadOnly();

    public IReadOnlyCollection<MeetingLabelAssignment> Labels => _labels.AsReadOnly();

    public static Meeting CreateDraft(
        Guid tenantId,
        string title,
        Guid organizerUserId,
        DateTimeOffset startAt,
        DateTimeOffset endAt,
        Guid createdById,
        DateTimeOffset createdAt,
        string timeZone = "UTC",
        string? description = null,
        Guid? departmentId = null,
        Guid? companyId = null,
        Guid? meetingTypeId = null,
        Guid? categoryId = null,
        Guid? templateId = null,
        MeetingFormat format = MeetingFormat.Online,
        MeetingScope scope = MeetingScope.Internal,
        MeetingPriority priority = MeetingPriority.Medium,
        Guid? meetingRoomId = null,
        int? capacity = null,
        string? onlineMeetingUrl = null)
    {
        ValidateSchedule(startAt, endAt);

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Meeting title is required.");
        }

        var meeting = new Meeting
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Description = description?.Trim(),
            OrganizerUserId = organizerUserId,
            DepartmentId = departmentId,
            CompanyId = companyId,
            MeetingTypeId = meetingTypeId,
            CategoryId = categoryId,
            TemplateId = templateId,
            MeetingRoomId = meetingRoomId,
            Format = format,
            Scope = scope,
            Priority = priority,
            TimeZone = string.IsNullOrWhiteSpace(timeZone) ? "UTC" : timeZone.Trim(),
            StartAt = startAt,
            EndAt = endAt,
            OnlineMeetingUrl = onlineMeetingUrl?.Trim(),
            Capacity = capacity,
            Status = MeetingStatus.Draft
        };

        meeting.AssignTenant(tenantId);
        meeting.MarkAsCreated(createdById, createdAt);
        meeting.AddParticipantInternal(
            MeetingParticipant.CreateUser(
                meeting.Id,
                tenantId,
                organizerUserId,
                ParticipantRole.Organizer,
                AttendanceRequirement.Required,
                createdById,
                createdAt));

        return meeting;
    }

    public void UpdateDetails(
        string title,
        string? description,
        DateTimeOffset startAt,
        DateTimeOffset endAt,
        string timeZone,
        MeetingFormat format,
        MeetingScope scope,
        MeetingPriority priority,
        Guid? meetingTypeId,
        Guid? categoryId,
        Guid? meetingRoomId,
        int? capacity,
        string? onlineMeetingUrl,
        Guid? departmentId,
        Guid? companyId,
        Guid userId,
        DateTimeOffset timestamp)
    {
        EnsureEditable();
        ValidateSchedule(startAt, endAt);

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Meeting title is required.");
        }

        Title = title.Trim();
        Description = description?.Trim();
        StartAt = startAt;
        EndAt = endAt;
        TimeZone = timeZone.Trim();
        Format = format;
        Scope = scope;
        Priority = priority;
        MeetingTypeId = meetingTypeId;
        CategoryId = categoryId;
        MeetingRoomId = meetingRoomId;
        Capacity = capacity;
        OnlineMeetingUrl = onlineMeetingUrl?.Trim();
        DepartmentId = departmentId;
        CompanyId = companyId;
        MarkAsUpdated(userId, timestamp);
    }

    public void SetRecurrence(
        RecurrenceFrequency frequency,
        int interval,
        DateTimeOffset? endDate,
        string? daysOfWeek,
        Guid userId,
        DateTimeOffset timestamp)
    {
        EnsureEditable();
        RecurrenceFrequency = frequency;
        RecurrenceInterval = interval < 1 ? 1 : interval;
        RecurrenceEndDate = endDate;
        RecurrenceDaysOfWeek = daysOfWeek;
        MarkAsUpdated(userId, timestamp);
    }

    public void Publish(Guid userId, DateTimeOffset timestamp)
    {
        if (Status != MeetingStatus.Draft)
        {
            throw new DomainException("Only draft meetings can be published.");
        }

        Status = MeetingStatus.Published;
        PublishedAt = timestamp;
        MarkAsUpdated(userId, timestamp);
    }

    public void Cancel(string reason, Guid userId, DateTimeOffset timestamp)
    {
        if (Status is MeetingStatus.Cancelled or MeetingStatus.Completed)
        {
            throw new DomainException("Meeting cannot be cancelled in its current status.");
        }

        Status = MeetingStatus.Cancelled;
        CancellationReason = reason?.Trim();
        CancelledAt = timestamp;
        MarkAsUpdated(userId, timestamp);
    }

    public Meeting Reschedule(
        DateTimeOffset newStartAt,
        DateTimeOffset newEndAt,
        Guid userId,
        DateTimeOffset timestamp)
    {
        ValidateSchedule(newStartAt, newEndAt);

        Status = MeetingStatus.Rescheduled;
        MarkAsUpdated(userId, timestamp);

        var rescheduled = CreateDraft(
            TenantId,
            Title,
            OrganizerUserId,
            newStartAt,
            newEndAt,
            userId,
            timestamp,
            TimeZone,
            Description,
            DepartmentId,
            CompanyId,
            MeetingTypeId,
            CategoryId,
            TemplateId,
            Format,
            Scope,
            Priority,
            MeetingRoomId,
            Capacity,
            OnlineMeetingUrl);

        rescheduled.RescheduledFromMeetingId = Id;
        rescheduled.RecurrenceFrequency = RecurrenceFrequency;
        rescheduled.RecurrenceInterval = RecurrenceInterval;
        rescheduled.RecurrenceEndDate = RecurrenceEndDate;
        rescheduled.RecurrenceDaysOfWeek = RecurrenceDaysOfWeek;

        foreach (var label in _labels)
        {
            rescheduled.AssignLabel(label.LabelId, userId, timestamp);
        }

        foreach (var participant in _participants.Where(p => p.Role != ParticipantRole.Organizer))
        {
            rescheduled.AddParticipantInternal(participant.CloneFor(rescheduled.Id, userId, timestamp));
        }

        return rescheduled;
    }

    public MeetingParticipant AddParticipant(
        MeetingParticipant participant,
        Guid userId,
        DateTimeOffset timestamp)
    {
        EnsureEditable();

        if (participant.Role == ParticipantRole.Organizer)
        {
            throw new DomainException("Organizer is assigned automatically and cannot be added again.");
        }

        if (_participants.Any(existing => existing.IsSameTarget(participant)))
        {
            throw new DomainException("Participant already exists for this meeting.");
        }

        _participants.Add(participant);
        MarkAsUpdated(userId, timestamp);

        return participant;
    }

    public void RemoveParticipant(Guid participantId, Guid userId, DateTimeOffset timestamp)
    {
        EnsureEditable();

        var participant = _participants.FirstOrDefault(item => item.Id == participantId)
            ?? throw new DomainException("Participant not found.");

        if (participant.Role == ParticipantRole.Organizer)
        {
            throw new DomainException("Organizer cannot be removed.");
        }

        _participants.Remove(participant);
        MarkAsUpdated(userId, timestamp);
    }

    public MeetingDocument AddDocument(MeetingDocument document, Guid userId, DateTimeOffset timestamp)
    {
        EnsureEditable();
        _documents.Add(document);
        MarkAsUpdated(userId, timestamp);

        return document;
    }

    public void AssignLabel(Guid labelId, Guid userId, DateTimeOffset timestamp)
    {
        if (_labels.Any(assignment => assignment.LabelId == labelId))
        {
            return;
        }

        _labels.Add(MeetingLabelAssignment.Create(Id, TenantId, labelId));
        MarkAsUpdated(userId, timestamp);
    }

    public void SyncLabels(IReadOnlyCollection<Guid> labelIds, Guid userId, DateTimeOffset timestamp)
    {
        EnsureEditable();

        var desired = labelIds.Distinct().ToHashSet();
        var removable = _labels.Where(assignment => !desired.Contains(assignment.LabelId)).ToList();

        foreach (var assignment in removable)
        {
            _labels.Remove(assignment);
        }

        foreach (var labelId in desired)
        {
            AssignLabel(labelId, userId, timestamp);
        }

        if (removable.Count > 0)
        {
            MarkAsUpdated(userId, timestamp);
        }
    }

    public void RemoveDocument(Guid documentId, Guid userId, DateTimeOffset timestamp)
    {
        EnsureEditable();

        var document = _documents.FirstOrDefault(item => item.Id == documentId)
            ?? throw new DomainException("Document not found.");

        document.SoftDelete(userId, timestamp);
        MarkAsUpdated(userId, timestamp);
    }

    private void AddParticipantInternal(MeetingParticipant participant) => _participants.Add(participant);

    private void EnsureEditable()
    {
        if (Status is MeetingStatus.Cancelled or MeetingStatus.Completed or MeetingStatus.Rescheduled)
        {
            throw new DomainException("Meeting cannot be modified in its current status.");
        }
    }

    private static void ValidateSchedule(DateTimeOffset startAt, DateTimeOffset endAt)
    {
        if (endAt <= startAt)
        {
            throw new DomainException("Meeting end time must be after start time.");
        }
    }
}
