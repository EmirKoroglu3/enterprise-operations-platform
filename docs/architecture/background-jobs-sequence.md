# Background Execution Platform — Sequence Diagrams

## 1. Job Scheduling (Delayed / One-Time)

```mermaid
sequenceDiagram
    participant API as API / Service
    participant App as BackgroundJobService
    participant DB as PostgreSQL
    participant HF as Hangfire
    participant Exec as BackgroundJobExecutor
    participant Proc as IBackgroundJobProcessor

    API->>App: ScheduleDelayedAsync(handler, delay, payload)
    App->>DB: Create BackgroundJobExecution (Pending)
    App->>HF: Schedule(Execute, executionId, delay)
    App->>DB: Set ExternalJobId (Queued)
    HF-->>Exec: Fire at scheduled time
    Exec->>DB: BeginAttempt (Running)
    Exec->>Proc: ProcessAsync(handlerKey, payload)
    alt Success
        Proc-->>Exec: OK
        Exec->>DB: MarkSucceeded
    else Failure
        Proc-->>Exec: Exception
        Exec->>DB: MarkFailed / schedule retry or DLQ
    end
```

## 2. Recurring / Cron Job Registration

```mermaid
sequenceDiagram
    participant App as BackgroundJobService
    participant DB as PostgreSQL
    participant HF as Hangfire
    participant Sched as IBackgroundJobScheduler

    App->>DB: Create Definition + Schedule
    App->>Sched: AddOrUpdateRecurring(recurringJobId, cron, handler)
    Sched->>HF: RecurringJob.AddOrUpdate
    App->>DB: Set ExternalRecurringJobId
    loop Each cron tick
        HF->>App: Trigger execution creation
    end
```

## 3. Retry with Exponential Backoff

```mermaid
sequenceDiagram
    participant Exec as BackgroundJobExecutor
    participant DB as PostgreSQL
    participant HF as Hangfire
    participant Policy as BackgroundJobRetryPolicy

    Exec->>DB: MarkFailed (willRetry=true)
    Exec->>Policy: CalculateRetryDelay(attemptNumber)
    Policy-->>Exec: delay (exponential, capped)
    Exec->>DB: Set NextRetryAt, State=Retrying
    Exec->>HF: Schedule retry after delay
    HF-->>Exec: Retry attempt
    alt Max attempts exceeded
        Exec->>DB: MarkDeadLettered
        Exec->>DB: Create DeadLetterItem
    end
```

## 4. Workflow Background Processing

```mermaid
sequenceDiagram
    participant WF as Workflow Engine
    participant Jobs as BackgroundJobService
    participant Proc as WorkflowBackgroundJobProcessor
    participant WFsvc as Workflow Services

    WF->>Jobs: ScheduleWorkflowTimeoutAsync(instance, timeoutAt)
    Jobs->>Jobs: ScheduleDelayed (workflow.timeout handler)
    Note over Jobs: Same pattern for reminder, escalation, delay transition
    Jobs-->>Proc: Execute at due time
    Proc->>WFsvc: Apply timeout / escalate / auto-approve / transition
```

## 5. SLA Monitoring Job

```mermaid
sequenceDiagram
    participant SLA as SLA Scheduler
    participant Jobs as BackgroundJobService
    participant Proc as SlaBackgroundJobProcessor
    participant Task as Task/Workflow Module

    SLA->>Jobs: Schedule delayed SLA check
    Jobs-->>Proc: sla.overdue / sla.reminder / sla.escalation
    Proc->>Task: Detect violation, emit reminder, apply escalation rule
    Proc->>Jobs: Dashboard aggregates SLA violations widget
```

## 6. Notification Scheduling (Stub)

```mermaid
sequenceDiagram
    participant Caller as Business Module
    participant Jobs as BackgroundJobService
    participant Proc as NotificationBackgroundJobProcessor

    Caller->>Jobs: Schedule notification job
    Jobs-->>Proc: notification.email / teams / signalr / sms / webhook
    Proc->>Proc: Log + no-op (provider integration deferred)
```

## 7. Dashboard & Monitoring Query

```mermaid
sequenceDiagram
    participant UI as Next.js /jobs
    participant API as BackgroundJobsController
    participant App as BackgroundJobService
    participant DB as PostgreSQL

    UI->>API: GET /dashboard
    API->>App: GetDashboardAsync
    App->>DB: Aggregate counts by state/schedule/source
    App->>DB: Recent active/failed/pending executions
    App->>DB: Workflow delays + SLA violations
    App-->>API: BackgroundJobDashboardDto
    API-->>UI: JSON (mapped in API client)
```
