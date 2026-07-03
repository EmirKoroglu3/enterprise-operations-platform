# Meeting Platform — Sequence Diagrams

## Create & Publish Meeting

```mermaid
sequenceDiagram
    participant Client
    participant API as MeetingsController
    participant MediatR
    participant Service as MeetingService
    participant Domain as Meeting Aggregate
    participant DB as PostgreSQL

    Client->>API: POST /api/meetings
    API->>MediatR: CreateMeetingCommand
    MediatR->>Service: CreateMeetingAsync
    Service->>Service: Verify meetings.create permission
    Service->>Domain: CreateDraft(...)
    Domain-->>Service: Meeting (Draft)
    Service->>DB: SaveChanges
    Service-->>Client: 201 Created (meetingId)

    Client->>API: POST /api/meetings/{id}/publish
    API->>Service: PublishMeetingAsync
    Service->>Service: CanManageMeeting + meetings.publish
    Service->>Domain: Publish()
    Service->>DB: SaveChanges + Audit
    Service-->>Client: 204 No Content
```

## Attendance Check-in (Hardened)

```mermaid
sequenceDiagram
    participant User
    participant API as ParticipantsController
    participant Service as MeetingService
    participant Auth as MeetingAuthorizationHelper
    participant DB as PostgreSQL

    User->>API: POST /participants/{participantId}/check-in
    API->>Service: CheckInAsync
    Service->>DB: Load participant + meeting
    Service->>Auth: CanReadMeetingAsync
    Service->>Auth: CanActOnParticipantAsync
    alt Not authorized
        Service-->>User: 403 problem+json
    else Authorized
        Service->>DB: Upsert attendance record
        Service-->>User: 200 OK
    end
```

## Calendar Query

```mermaid
sequenceDiagram
    participant Client
    participant API as CalendarController
    participant Service as MeetingService
    participant DB as PostgreSQL

    Client->>API: GET /api/meetings/calendar?scope=Department&view=Month
    API->>Service: GetCalendarAsync
    Service->>Service: Apply visible status filter (Published/Completed)
    Service->>Service: Apply scope filter + read access
    Service->>DB: Query meetings in date range (max 500)
    Service-->>Client: 200 CalendarEventDto[]
```

## Live Meeting Session

```mermaid
sequenceDiagram
    participant Client
    participant API as SessionController
    participant MediatR
    participant Service as AgendaMinutesService
    participant Session as MeetingLiveSession
    participant Timeline as MeetingTimelineEvent
    participant DB as PostgreSQL

    Client->>API: POST /api/meetings/{id}/session/start
    API->>MediatR: StartSessionCommand
    MediatR->>Service: StartSessionAsync
    Service->>Session: Start(userId, now)
    Service->>Timeline: Record(MeetingStarted)
    Service->>DB: SaveChanges
    Service-->>Client: 200 sessionId

    Client->>API: POST /session/pause
    Service->>Session: Pause()
    Service->>Timeline: Record(MeetingPaused)

    Client->>API: POST /session/resume
    Service->>Session: Resume()
    Service->>Timeline: Record(MeetingResumed)

    Client->>API: POST /session/finish
    Service->>Session: Finish()
    Service->>Timeline: Record(MeetingFinished)
```

## Agenda Item Lifecycle

```mermaid
sequenceDiagram
    participant Client
    participant API as AgendaController
    participant Service as AgendaMinutesService
    participant Item as AgendaItem
    participant DB as PostgreSQL

    Client->>API: POST /agenda (create)
    Service->>Item: Create(...)
    Service->>DB: SaveChanges

    Client->>API: POST /agenda/reorder
    Service->>Item: SetOrder(...)
    Service->>DB: SaveChanges

    Client->>API: POST /agenda/{itemId}/start
    Service->>Item: Start()
    Service->>Timeline: Record(AgendaStarted)

    Client->>API: POST /agenda/{itemId}/finish
    Service->>Item: Finish(actualDuration)
    Service->>Timeline: Record(AgendaFinished)
```

## Minutes Editor (Auto-save & Publish)

```mermaid
sequenceDiagram
    participant Client
    participant API as MinutesController
    participant Service as AgendaMinutesService
    participant Minutes as MeetingMinutes
    participant DB as PostgreSQL

    Client->>API: POST /minutes (ensure)
    Service->>Minutes: Create(...)
    Service->>DB: SaveChanges

    Client->>API: PUT /minutes/sections/{id}
    Service->>Minutes: UpdateSection(...)
    Service->>Timeline: Record(MinutesUpdated)

    Client->>API: POST /minutes/auto-save
    Service->>Minutes: AutoSave()

    Client->>API: POST /minutes/publish
    Service->>Minutes: Publish()
    Note over Minutes: Creates MinutesVersion snapshot
    Service->>DB: SaveChanges

    Client->>API: POST /minutes/versions/{id}/restore
    Service->>Minutes: RestoreVersion(snapshots)
```

## Pending Decision / Action Item (Foundation)

```mermaid
sequenceDiagram
    participant Client
    participant API as MinutesController
    participant Service as AgendaMinutesService
    participant Pending as PendingDecision / PendingActionItem
    participant DB as PostgreSQL

    Client->>API: POST /minutes/pending-decisions
    Service->>Pending: Create (status=Pending)
    Note over Pending: Becomes Decision entity in Phase 7

    Client->>API: POST /minutes/pending-action-items
    Service->>Pending: Create (status=Pending)
    Note over Pending: Becomes Task entity in Phase 8
```
