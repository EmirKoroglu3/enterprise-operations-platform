using EOP.Domain.Meetings.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Meetings.Entities;

public class MeetingLiveSession : TenantEntity
{
    private MeetingLiveSession()
    {
    }

    public Guid MeetingId { get; private set; }
    public MeetingSessionStatus Status { get; private set; } = MeetingSessionStatus.NotStarted;
    public DateTimeOffset? ActualStartAt { get; private set; }
    public DateTimeOffset? ActualEndAt { get; private set; }
    public int TotalPausedSeconds { get; private set; }
    public DateTimeOffset? PausedAt { get; private set; }
    public Guid? CurrentAgendaItemId { get; private set; }

    public static MeetingLiveSession Create(Guid tenantId, Guid meetingId, Guid createdById, DateTimeOffset createdAt)
    {
        var session = new MeetingLiveSession
        {
            Id = Guid.NewGuid(),
            MeetingId = meetingId
        };
        session.AssignTenant(tenantId);
        session.MarkAsCreated(createdById, createdAt);
        return session;
    }

    public void Start(Guid userId, DateTimeOffset timestamp)
    {
        if (Status is MeetingSessionStatus.InProgress or MeetingSessionStatus.Finished)
        {
            throw new DomainException("Meeting session cannot be started in its current state.");
        }

        Status = MeetingSessionStatus.InProgress;
        ActualStartAt = timestamp;
        MarkAsUpdated(userId, timestamp);
    }

    public void Pause(Guid userId, DateTimeOffset timestamp)
    {
        if (Status != MeetingSessionStatus.InProgress)
        {
            throw new DomainException("Only an in-progress session can be paused.");
        }

        Status = MeetingSessionStatus.Paused;
        PausedAt = timestamp;
        MarkAsUpdated(userId, timestamp);
    }

    public void Resume(Guid userId, DateTimeOffset timestamp)
    {
        if (Status != MeetingSessionStatus.Paused || PausedAt is null)
        {
            throw new DomainException("Only a paused session can be resumed.");
        }

        TotalPausedSeconds += (int)(timestamp - PausedAt.Value).TotalSeconds;
        PausedAt = null;
        Status = MeetingSessionStatus.InProgress;
        MarkAsUpdated(userId, timestamp);
    }

    public void Finish(Guid userId, DateTimeOffset timestamp)
    {
        if (Status is MeetingSessionStatus.NotStarted)
        {
            throw new DomainException("Meeting session has not been started.");
        }

        if (Status == MeetingSessionStatus.Paused && PausedAt.HasValue)
        {
            TotalPausedSeconds += (int)(timestamp - PausedAt.Value).TotalSeconds;
            PausedAt = null;
        }

        Status = MeetingSessionStatus.Finished;
        ActualEndAt = timestamp;
        MarkAsUpdated(userId, timestamp);
    }

    public void SetCurrentAgendaItem(Guid? agendaItemId, Guid userId, DateTimeOffset timestamp)
    {
        CurrentAgendaItemId = agendaItemId;
        MarkAsUpdated(userId, timestamp);
    }

    public int GetTotalDurationSeconds()
    {
        if (ActualStartAt is null || ActualEndAt is null)
        {
            return 0;
        }

        var total = (int)(ActualEndAt.Value - ActualStartAt.Value).TotalSeconds;
        return Math.Max(0, total - TotalPausedSeconds);
    }
}
