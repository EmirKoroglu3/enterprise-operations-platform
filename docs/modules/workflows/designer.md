# Enterprise Visual Workflow Designer

Phase 15 visual layer on top of the existing workflow engine (no engine behavior changes).

## Architecture

- **WorkflowDesignerService** — canvas, validation, templates, simulation, versioning
- **WorkflowDesignerGraphValidator** — loop/dead-end/orphan/path validation (Application layer)
- **Engine** — unchanged `WorkflowService` / `RunEngineAsync`
- **Layout** — `WorkflowNode.PositionX/Y/Width/Height` persisted for React Flow

## API (`/api/workflows/designer`)

| Endpoint | Permission |
|----------|------------|
| GET/PUT `/canvas/{versionId}` | designer.read / designer.edit |
| POST `/canvas/{versionId}/validate` | designer.read |
| GET `/canvas/{versionId}/snapshots` | designer.read |
| GET `/versions/compare` | designer.read |
| POST `/versions/{id}/archive` | designer.admin |
| POST `/{definitionId}/rollback` | designer.admin |
| GET/POST `/templates`, `/library` | designer.read / edit |
| POST `/simulation` | designer.simulate |

## Frontend

`/workflows/designer`, `/templates`, `/simulator`, `/versions`, `/library` — React Flow, Zustand undo/redo, auto-save.

## Permissions

`workflows.designer.read`, `.edit`, `.simulate`, `.admin`
