# Background Execution Platform Module

## Overview

The **Background Execution Platform** is a generic, reusable asynchronous job engine for the Enterprise Operations Platform. It powers workflow delays, SLA monitoring, notification scheduling, and all future background business operations.

**Hangfire** is the execution engine (PostgreSQL storage). Job definitions, schedules, retry policies, execution history, and dead-letter queue are persisted in the application database.

This phase **does not include** the Visual Workflow Designer.

## Core Concepts

| Concept | Description |
|---------|-------------|
| **BackgroundJobDefinition** | Named job template (handler key, default payload, schedule type) |
| **BackgroundJobSchedule** | One-time, delayed, recurring, or cron schedule linked to a definition |
| **BackgroundJobRetryPolicy** | Max attempts, backoff type (fixed/linear/exponential), delay bounds |
| **BackgroundJobExecution** | Runtime job instance with state, attempts, correlation id |
| **BackgroundJobDeadLetterItem** | Exhausted retries — manual review / re-queue |
| **Handler Key** | String dispatch key resolved by `BackgroundJobExecutor` to a processor |

## Job Types

- **One-Time** — fire immediately
- **Delayed** — run after `TimeSpan` delay
- **Recurring** — interval-based (mapped to Hangfire cron)
- **Cron** — cron expression + optional timezone

## Processors (Phase 9.1)

| Processor | Handler keys | Purpose |
|-----------|--------------|---------|
| `WorkflowBackgroundJobProcessor` | workflow.* | Timeout, reminder, escalation, auto-approve/reject, delayed transitions |
| `SlaBackgroundJobProcessor` | sla.* | SLA timers, overdue detection, escalation, reminders |
| `NotificationBackgroundJobProcessor` | notification.* | Email, Teams, SignalR, SMS, webhooks (stub — no external providers) |

## Permissions

| Code | Purpose |
|------|---------|
| `jobs.read` | Search executions, read details and history |
| `jobs.manage` | Schedule, retry, cancel, dead-letter management |
| `jobs.monitor` | Dashboard, scheduler view, monitoring endpoints |

## API (Swagger tag: Background Jobs)

```
GET    /api/background-jobs
GET    /api/background-jobs/{executionId}
GET    /api/background-jobs/{executionId}/history
GET    /api/background-jobs/dashboard
GET    /api/background-jobs/scheduler
GET    /api/background-jobs/monitoring/failed
GET    /api/background-jobs/monitoring/retry-queue
GET    /api/background-jobs/monitoring/running
POST   /api/background-jobs/{executionId}/retry
POST   /api/background-jobs/{executionId}/cancel
DELETE /api/background-jobs/dead-letter/{deadLetterItemId}
```

Additional CQRS commands/queries exist for definitions, retry policies, and workflow scheduling helpers (internal/service use).

## Frontend Routes

| Route | Purpose |
|-------|---------|
| `/jobs` | Job dashboard (widgets, breakdowns, recent runs) |
| `/jobs/scheduler` | Scheduler dashboard (recurring/cron/delayed) |
| `/jobs/failed` | Failed jobs with retry action |
| `/jobs/retry-queue` | Pending retries with manual trigger |

## Hangfire Dashboard

- Development: `/hangfire` (built-in Hangfire UI)
- Production monitoring: application dashboards via API + Next.js UI

## Retry Engine

1. Processor throws → execution marked failed
2. If `AttemptCount < MaxAttempts` → exponential/linear/fixed backoff → re-queue
3. If exhausted → dead-letter queue entry

## Related Documentation

- [Sequence diagrams](../architecture/background-jobs-sequence.md)
- [Phase 9.1 engineering report](../reviews/phase-9-1-background-execution.md)
