# Decision Platform — Sequence Diagrams

## Convert PendingDecision to Decision

```mermaid
sequenceDiagram
    participant Client
    participant API as DecisionsController
    participant MediatR
    participant Service as DecisionService
    participant Pending as PendingDecision
    participant Decision as Decision Aggregate
    participant DB as PostgreSQL

    Client->>API: POST /api/decisions/from-pending/{pendingId}
    API->>MediatR: ConvertPendingDecisionCommand
    MediatR->>Service: ConvertPendingDecisionAsync
    Service->>DB: Load PendingDecision
    Service->>Decision: CreateDraft(...)
    Service->>Pending: MarkConverted(decisionId)
    Service->>DB: SaveChanges
    Service-->>Client: 200 decisionId
```

## Decision Approval (Internal Rules)

```mermaid
sequenceDiagram
    participant Client
    participant API as DecisionsController
    participant Service as DecisionService
    participant Decision as Decision Aggregate
    participant DB as PostgreSQL

    Client->>API: POST /api/decisions/{id}/lifecycle/propose
    Service->>Decision: Propose()
    Service->>DB: SaveChanges

    Client->>API: POST /api/decisions/{id}/lifecycle/approve
    Service->>Decision: Approve(approverUserId)
    alt Single approval
        Decision->>Decision: Transition Proposed->Approved
    else Multi-level
        Decision->>Decision: Record approval step
        Decision-->>Decision: Approve only when all required steps approved
    end
    Service->>DB: SaveChanges
```

## Decision Creates PendingActionItem (Foundation Only)

```mermaid
sequenceDiagram
    participant Client
    participant API as DecisionsController
    participant Service as DecisionService
    participant Decision as Decision Aggregate
    participant Pending as PendingActionItem
    participant DB as PostgreSQL

    Client->>API: POST /api/decisions/{id}/pending-action-items
    Service->>DB: Load Decision
    Service->>Pending: Create(... decisionId)
    Note over Pending: Becomes Task entity in Phase 8
    Service->>DB: SaveChanges
```

