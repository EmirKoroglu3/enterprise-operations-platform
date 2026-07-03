# Workflow Engine — Sequence Diagrams

## Start Workflow Instance (Generic Attachment)

```mermaid
sequenceDiagram
    actor User
    participant API as WorkflowsController
    participant Med as MediatR
    participant Svc as WorkflowService
    participant DB as ApplicationDbContext

    User->>API: POST /api/workflows/instances
    API->>Med: StartWorkflowInstanceCommand
    Med->>Svc: StartInstanceAsync
    Svc->>DB: Load Definition + Published Version (or explicit version)
    Svc->>DB: Create WorkflowInstance + LinkedObject(s)
    Svc->>Svc: Resolve Start node, compute next
    Svc->>DB: Persist StepExecution + Events
    Svc-->>API: Result<Guid> instanceId
    API-->>User: 200 OK { instanceId }
```

## Approval Node Execution

```mermaid
sequenceDiagram
    participant Svc as WorkflowService
    participant DB as ApplicationDbContext
    actor Approver
    participant API as WorkflowsController

    Svc->>DB: Create WorkflowApprovalRequest (+ assignees)
    Svc->>DB: Append WorkflowExecutionEvent(Assigned)

    Approver->>API: POST /api/workflows/instances/{id}/approvals/{approvalId}/approve
    API->>Svc: ApproveAsync
    Svc->>DB: Insert WorkflowApprovalRecord
    Svc->>Svc: Evaluate mode (single/sequential/parallel/majority/unanimous/role/department)
    Svc->>DB: Append WorkflowExecutionEvent(Approved)
    Svc->>Svc: Advance to next node (edge traversal)
```

## Condition Evaluation (NCalc)

```mermaid
sequenceDiagram
    actor User
    participant API as WorkflowsController
    participant Svc as WorkflowService
    participant Adapters as VariableAdapters
    participant DB as ApplicationDbContext

    User->>API: POST /api/workflows/conditions/evaluate
    API->>Svc: EvaluateConditionAsync(expression, contextObject)
    Svc->>Adapters: Resolve variables from attached object
    Adapters->>DB: Load Task/Decision/Meeting (when needed)
    Svc->>Svc: Evaluate with NCalc
    Svc-->>API: IsMatch + details
```

## Engine Boundary (No Visual Designer)

```mermaid
flowchart LR
    Definition --> Version
    Version --> Nodes
    Version --> Edges
    Version -->|Publish| Published
    Published --> Instance
    Instance --> Steps
    Instance --> Events
    Instance --> Approvals
    DesignerUI -.->|Phase 10+| Nodes
```

