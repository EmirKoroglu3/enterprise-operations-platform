# Meeting Management Module

## Overview

The Meeting Management bounded context handles scheduling, participants, attendance, documents, and calendar views for enterprise meetings. It is tenant-isolated and permission-gated.

## Aggregate: `Meeting`

The `Meeting` aggregate root owns:

- Schedule and metadata (title, format, scope, priority, timezone)
- Participants (`MeetingParticipant`)
- Documents (`MeetingDocument`)
- Label assignments (`MeetingLabelAssignment`)

Catalog entities (`MeetingType`, `MeetingCategory`, `MeetingLabel`, `MeetingTemplate`, `MeetingRoom`) are separate aggregates referenced by ID.

## Permissions

| Code | Purpose |
|------|---------|
| `meetings.read` | Read meetings and calendar |
| `meetings.create` | Create draft meetings |
| `meetings.update` | Update owned meetings |
| `meetings.delete` | Delete meetings |
| `meetings.publish` | Publish draft meetings |
| `meetings.manage` | Manage catalog and all meetings |

## Authorization Model

Read access is granted when the caller is:

1. Holder of `meetings.manage`
2. Meeting organizer
3. Direct user participant
4. Member of the meeting department
5. Department participant target
6. Role participant target
7. Holder of `meetings.read` **and** meeting status is `Published`

Attendance actions (respond, check-in, join, leave) require the caller to act on their own participation (user, department, or role), unless they can manage the meeting.

## API Groups (Swagger)

- **Meetings** — CRUD, publish, cancel, reschedule, documents
- **Meetings - Participants** — participant and attendance endpoints
- **Meetings - Calendar** — calendar views
- **Meetings - Catalog** — types, categories, labels, templates, rooms
- **Meetings - Agenda** — agenda items, templates, categories, tags, reorder
- **Meetings - Live Session** — start, pause, resume, finish
- **Meetings - Minutes** — sections, auto-save, publish, versions, speaker notes, comments
- **Meetings - Discussions** — discussion tracking
- **Meetings - Timeline** — automatic meeting event log

## Agenda & Minutes Platform (Phase 6)

### Domain Entities

| Entity | Purpose |
|--------|---------|
| `AgendaItem` | Gündem maddesi (parent/child, private, tags, attachments) |
| `AgendaCategory`, `AgendaTag`, `AgendaTemplate` | Katalog |
| `MeetingLiveSession` | Canlı oturum (start/pause/resume/finish) |
| `MeetingMinutes` | Tutanak (sections, versions, draft/published) |
| `DiscussionItem` | Tartışma takibi |
| `PendingDecision` | Karar modülü için hazırlık (Faz 7) |
| `PendingActionItem` | Görev modülü için hazırlık (Faz 8) |
| `MeetingTimelineEvent` | Otomatik zaman çizelgesi |

### Permissions

| Code | Purpose |
|------|---------|
| `meetings.agenda.read` | Read agenda, session, discussions, timeline |
| `meetings.agenda.manage` | CRUD agenda, discussions |
| `meetings.minutes.read` | Read minutes, versions, pending records |
| `meetings.minutes.manage` | Edit minutes, create pending decisions/actions |
| `meetings.session.manage` | Control live meeting session |

### Key Endpoints

```
GET    /api/meetings/{id}/agenda
POST   /api/meetings/{id}/agenda
POST   /api/meetings/{id}/agenda/reorder
GET    /api/meetings/{id}/session
POST   /api/meetings/{id}/session/start|pause|resume|finish
GET    /api/meetings/{id}/minutes
POST   /api/meetings/{id}/minutes/sections
POST   /api/meetings/{id}/minutes/publish
GET    /api/meetings/{id}/minutes/versions
GET    /api/meetings/{id}/discussions
GET    /api/meetings/{id}/timeline
POST   /api/meetings/{id}/minutes/pending-decisions
POST   /api/meetings/{id}/minutes/pending-action-items
```

## Out of Scope (Future Phases)

- Standalone Task module (Phase 8) — `PendingActionItem` foundation only
- Workflow
- Outlook / Teams sync
