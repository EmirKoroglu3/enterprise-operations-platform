# Workflow & Business Process Engine Module

## Overview

Enterprise Workflow & Business Process Engine is a **generic** workflow engine that can orchestrate business processes across modules without engine changes.

Supported modules now:

- Meetings
- Decisions
- Tasks

Future modules integrate via **generic attachment links** (object type + object id) and **workflow variable adapters**, without modifying the engine core.

This phase **does not include** a visual drag & drop workflow designer. Only the backend model (“designer foundation”) is implemented.

## Core Concepts

- **WorkflowDefinition**: business-facing workflow definition (name, code, category, active flag)
- **WorkflowVersion**: versioned graph (draft/published, active flag)
- **Nodes/Edges**: graph model for start/end, approval, task/decision, notification, delay, condition, parallel/merge nodes
- **WorkflowInstance**: runtime execution attached to a business object
- **ApprovalRequest**: approval engine for nodes that require approval
- **Audit/History**: step executions + event stream for every workflow event

## Generic Business Integration

Workflow instances attach to business entities using a generic link model:

- `ObjectType` (string)
- `ObjectId` (Guid)
- `ExternalReference` (optional)

The engine resolves module-specific variables through adapters (Meetings / Decisions / Tasks now).

## Permissions

| Code | Purpose |
|------|---------|
| `workflows.read` | Read definitions, versions, instances, queue, dashboard |
| `workflows.manage` | CRUD definitions + versions + graph editing + catalog |
| `workflows.execute` | Start/resume/pause/cancel/complete instances |
| `workflows.approve` | Approve/reject workflow approvals |

## API Groups (Swagger)

- **Workflows** — definitions, versions, designer foundation, execution, approvals, dashboard, catalog

## Key Endpoints

```
GET    /api/workflows
POST   /api/workflows
GET    /api/workflows/{id}
PUT    /api/workflows/{id}
DELETE /api/workflows/{id}

POST   /api/workflows/{id}/versions/draft
POST   /api/workflows/{id}/versions/{versionId}/publish
POST   /api/workflows/{id}/unpublish

POST   /api/workflows/versions/{versionId}/nodes
POST   /api/workflows/versions/{versionId}/edges

POST   /api/workflows/instances
GET    /api/workflows/instances/{instanceId}
POST   /api/workflows/instances/{instanceId}/pause
POST   /api/workflows/instances/{instanceId}/resume
POST   /api/workflows/instances/{instanceId}/cancel
POST   /api/workflows/instances/{instanceId}/complete

GET    /api/workflows/approvals/queue
POST   /api/workflows/instances/{instanceId}/approvals/{approvalId}/approve
POST   /api/workflows/instances/{instanceId}/approvals/{approvalId}/reject

GET    /api/workflows/dashboard
GET    /api/workflows/catalog/categories
GET    /api/workflows/catalog/templates
```

## Frontend Routes

| Route | Purpose |
|-------|---------|
| `/workflows` | Workflow list |
| `/workflows/[id]` | Workflow details + versions |
| `/workflows/templates` | Workflow template management |
| `/workflows/approvals` | Approval queue |
| `/workflows/executions/[instanceId]` | Execution view (current/prev/next + history) |

