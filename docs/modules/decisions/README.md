# Decision Management Module

## Overview

Decision Management is an enterprise module that turns meeting-derived `PendingDecision` records into fully managed business decisions with lifecycle control, approvals, auditability, search, and dashboards.

This phase **does not implement** Task Management or Workflow. It only prepares integration points:

- Decisions can create `PendingActionItem` records (to become Tasks in Phase 8)
- Decisions can reference Meetings, Agenda Items, Minutes Sections, and Discussions

## Aggregate: `Decision`

The `Decision` aggregate owns:

- Lifecycle state (`Draft`, `Proposed`, `Approved`, `Rejected`, `Cancelled`, `Archived`)
- Approval mode and approval steps/records
- Stakeholders and review committee members
- Links to related objects and documents
- State transition timeline + audit events

## Permissions

| Code | Purpose |
|------|---------|
| `decisions.read` | Read decisions, dashboard |
| `decisions.manage` | CRUD decisions + configure approvals + links |
| `decisions.approve` | Approve/reject/cancel decisions |

## API Groups (Swagger)

- **Decisions** — search, CRUD, convert pending, lifecycle, approvals, links, dashboard, catalog

## Key Endpoints

```
GET    /api/decisions
POST   /api/decisions
GET    /api/decisions/{id}
PUT    /api/decisions/{id}
DELETE /api/decisions/{id}

POST   /api/decisions/from-pending/{pendingDecisionId}
POST   /api/decisions/{id}/approval/configure

POST   /api/decisions/{id}/lifecycle/propose
POST   /api/decisions/{id}/lifecycle/approve
POST   /api/decisions/{id}/lifecycle/reject
POST   /api/decisions/{id}/lifecycle/cancel
POST   /api/decisions/{id}/lifecycle/archive

GET    /api/decisions/dashboard

GET    /api/decisions/catalog/types
GET    /api/decisions/catalog/categories
```

## Discussion Layer (Architectural Note)

Although `DiscussionItem` currently lives under the Meetings bounded context, the platform now treats it as a **first-class referencable object** across modules. Decisions link to discussions using `RelatedDiscussionItemId`, enabling future AI analysis and traceability (\"which discussion led to this decision?\").

