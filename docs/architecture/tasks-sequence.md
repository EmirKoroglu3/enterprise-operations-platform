# Task & Action Center — Sequence Diagrams

## Pending Action Item → Task Conversion

```mermaid
sequenceDiagram
    actor User
    participant API as TasksController
    participant Med as MediatR
    participant Svc as TaskService
    participant DB as ApplicationDbContext

    User->>API: POST /api/tasks/from-pending/{pendingActionItemId}
    API->>Med: ConvertPendingActionItemCommand
    Med->>Svc: ConvertPendingActionItemAsync
    Svc->>DB: Load PendingActionItem
    Svc->>Svc: WorkTask.Create(source=PendingActionItem)
    Svc->>DB: Save WorkTask
    Svc->>Svc: pendingItem.MarkConverted(taskId)
    Svc->>DB: SaveChanges
    Svc-->>API: Result<Guid>
    API-->>User: 200 OK { taskId }
```

## Task Lifecycle (Status Change)

```mermaid
sequenceDiagram
    actor User
    participant API as TasksController
    participant Svc as TaskService
    participant Task as WorkTask

    User->>API: POST /api/tasks/{id}/status
    API->>Svc: SetStatusAsync
    Svc->>Task: SetStatus(newStatus)
    Task->>Task: RecordActivity(StatusChanged|Completed|Reopened)
    Svc-->>User: 200 OK
```

## Kanban Move

```mermaid
sequenceDiagram
    actor User
    participant Web as eop-web Board
    participant API as TasksController
    participant Svc as TaskService

    User->>Web: Drag card to column
    Web->>API: POST /api/tasks/{id}/kanban/move
    API->>Svc: MoveKanbanAsync
    Svc->>Svc: SetKanbanPosition(columnId, orderIndex)
    Svc-->>Web: 200 OK
    Web->>Web: Invalidate board query
```

## Meeting → Decision → Task Flow

```mermaid
flowchart LR
    Meeting --> Agenda
    Agenda --> Discussion
    Discussion --> Minutes
    Minutes --> PendingDecision
    Minutes --> PendingActionItem
    PendingDecision --> Decision
    PendingActionItem --> WorkTask
    Decision --> PendingActionItem
    WorkTask -.->|Phase 9+| WorkflowEngine
```
