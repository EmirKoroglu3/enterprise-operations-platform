# Workflow Designer Sequence

```mermaid
sequenceDiagram
    participant UI as React Flow Designer
    participant API as WorkflowDesignerController
    participant DS as WorkflowDesignerService
    participant Val as GraphValidator
    participant DB as PostgreSQL
    participant Eng as WorkflowService (unchanged)

    UI->>API: PUT /canvas/{versionId}
    API->>DS: SaveCanvasAsync
    DS->>DB: update node layout + snapshot
    DS-->>UI: WorkflowDesignerCanvasDto

    UI->>API: POST /canvas/{id}/validate
    API->>DS: ValidateCanvasAsync
    DS->>Val: Validate(nodes, edges)
    Val-->>UI: issues list

    Note over Eng: Real execution still via POST /api/workflows/instances
    UI->>API: POST /simulation
    API->>DS: StartSimulationAsync (dry-run timeline only)
```
