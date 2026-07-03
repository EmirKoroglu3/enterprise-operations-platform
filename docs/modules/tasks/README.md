# Task & Action Center Module

## Overview

Enterprise Task & Action Center turns meeting minutes, decisions, and manual input into first-class `WorkTask` business entities with assignment, planning, hierarchy, collaboration, SLA tracking, Kanban, calendar views, and dashboards.

This phase **does not implement** the Workflow Engine. Integration points are prepared via `WorkTaskWorkflowIntegrationPoint` for Phase 9+.

## Task Origins

| Source | Mechanism |
|--------|-----------|
| Meeting Minutes | `PendingActionItem` → `POST /api/tasks/from-pending/{id}` |
| Decisions | Linked via `RelatedDecisionId` or pending action items |
| Manual | `POST /api/tasks` or template-based creation |

## Aggregate: `WorkTask`

The `WorkTask` aggregate owns:

- Status, priority, source, planning fields (dates, hours, progress)
- Assignment (single/multiple assignees, responsible user/dept/team, watchers, followers)
- Hierarchy (parent task, subtasks, checklist, dependencies, related tasks)
- Collaboration (comments with @mentions, attachments, activity feed, change history)
- SLA (policy, overdue detection, escalation flags, reminder dates)
- Kanban position (column + order index)
- Links to meetings, agenda, minutes, discussions, decisions, documents

## Permissions

| Code | Purpose |
|------|---------|
| `tasks.read` | Read tasks, views, board, calendar, dashboard |
| `tasks.manage` | CRUD tasks, checklist, dependencies, catalog |
| `tasks.assign` | Assign users, assignment requests |

## API Groups (Swagger)

- **Tasks** — CRUD, convert pending, views, board, calendar, dashboard, collaboration, catalog, workflow integration points

## Key Endpoints

```
GET    /api/tasks
POST   /api/tasks
GET    /api/tasks/{id}
PUT    /api/tasks/{id}
DELETE /api/tasks/{id}

POST   /api/tasks/from-pending/{pendingActionItemId}
POST   /api/tasks/from-template/{templateId}

GET    /api/tasks/views/my
GET    /api/tasks/views/department/{departmentId}
GET    /api/tasks/views/team/{teamId}
GET    /api/tasks/views/company
GET    /api/tasks/views/overdue
GET    /api/tasks/views/upcoming

GET    /api/tasks/board
GET    /api/tasks/calendar
GET    /api/tasks/dashboard

GET    /api/tasks/catalog/types|categories|tags|templates|sla-policies|kanban-columns
POST   /api/tasks/{id}/workflow-integration
```

## Frontend Routes

| Route | Purpose |
|-------|---------|
| `/tasks` | Task list |
| `/tasks/my` | My tasks |
| `/tasks/department` | Department tasks |
| `/tasks/board` | Kanban board |
| `/tasks/calendar` | Calendar (day/week/month) |
| `/tasks/dashboard` | Dashboard widgets |
| `/tasks/new` | Manual creation |
| `/tasks/[id]` | Task details |

## Workflow Integration (Prepared)

`WorkTaskWorkflowIntegrationPoint` stores integration keys and JSON payloads. No workflow execution occurs in this phase.
