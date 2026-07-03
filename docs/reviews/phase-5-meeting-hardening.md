# EOP Hardening Review — Meeting Platform

**Date:** 2026-06-26  
**Scope:** Phase 5 Meeting Management (no new business features)

## Summary

A full hardening pass was performed across domain, application, API, infrastructure, database, frontend, tests, and documentation. Critical security issues (attendance IDOR, calendar draft leakage) were fixed. Authorization list/detail consistency was improved.

---

## Improvements Made

### Domain
- `UpdateDetails` now validates non-empty title
- `SyncLabels` replaces label set atomically on update
- `RemoveDocument` enforces aggregate `EnsureEditable()` invariant
- `Reschedule` copies non-organizer participants and labels to the new meeting
- `AddParticipant` blocks duplicate organizer assignment
- `MeetingCategory` create/update validates name and code
- `MeetingParticipant.CanBeActedOnBy` centralizes participation ownership rules
- `MeetingParticipant.CloneFor` supports reschedule participant copy

### Security
- **Fixed IDOR:** check-in, join, leave require `CanActOnParticipantAsync`
- **Fixed calendar leak:** department/personal views exclude Draft meetings (Published/Completed only)
- **Aligned list filter** with read model: published meetings visible to `meetings.read` holders
- **Role-based read access** added to `CanReadMeetingAsync` and list filter
- **Respond invitation** uses unified participant authorization
- **Add user participant** validates tenant membership

### API
- RFC 7807 `application/problem+json` for all `Result` failures
- `GET /api/meetings` supports `status`, `startFrom`, `startTo`, `sort` filters
- Swagger tags: Meetings, Meetings - Participants, Calendar, Catalog
- `ProducesResponseType` on list endpoint

### Database
- Composite index `(TenantId, Status, StartAt)`
- Index `(TenantId, MeetingRoomId, StartAt)`
- Participant indexes for authorization queries
- Unique `(TenantId, Name)` on meeting labels

### Tests
- **7** new domain tests (`MeetingDomainTests`)
- **4** new validator tests (total **15** application tests)

### Frontend
- Existing loading/empty/error states retained; API client compatible with problem+json

### Documentation
- `docs/modules/meetings/README.md` — module reference
- `docs/architecture/meetings-sequence.md` — Mermaid sequence diagrams

---

## Issues Fixed

| Severity | Issue | Fix |
|----------|-------|-----|
| Critical | Attendance IDOR via arbitrary `participantId` | `CanActOnParticipantAsync` on all attendance endpoints |
| Critical | Department calendar exposed Draft meetings | `ApplyVisibleCalendarStatusFilter` |
| High | List vs detail authorization mismatch | `ApplyReadAccessFilter` includes published+read path |
| High | Role participants could not read meetings | Role check in `CanReadMeetingAsync` |
| High | Label sync left stale assignments | `SyncLabels` on update |
| High | Document delete bypassed domain rules | `Meeting.RemoveDocument` |
| Medium | Reschedule lost participants/labels | Domain copy on reschedule |
| Medium | Empty title on update | Domain validation |
| Medium | Non-tenant users addable as participants | Tenant membership check |

---

## Remaining Technical Debt

| Item | Priority | Notes |
|------|----------|-------|
| `MeetingService` god-class (~1400 lines) | Medium | Split into read/write/catalog/attendance services |
| FK constraints on catalog references | Medium | Optional FKs with `SetNull` on soft-delete |
| `MeetingStatus.Completed` never set | Low | Requires lifecycle job or manual transition |
| Recurrence not exposed via API | Low | `SetRecurrence` exists in domain only |
| Full-text search on title | Low | `ToLower().Contains` does not use indexes |
| Integration tests with Testcontainers | Medium | Only unit/validator tests today |
| Frontend filter UI for new query params | Low | API supports; UI uses search only |
| Catalog delete referential checks | Low | Orphan FK IDs possible after catalog soft-delete |
| Concurrency conflict UX | Low | `DbUpdateConcurrencyException` not mapped to 409 |
| External participant self-service | Low | External participants cannot self check-in |

---

## Build Verification

```
dotnet build   → 0 errors, 0 warnings
dotnet test    → 15/15 passed
npm run build  → success (frontend)
```

---

**Status:** Ready for review. Agenda and Meeting Minutes are **not** implemented.
