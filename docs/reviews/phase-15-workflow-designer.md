# Phase 15 — Enterprise Visual Workflow Designer

## Summary

Visual designer layer on existing workflow engine. React Flow canvas, validation, templates, simulation, version diff — **no changes to RunEngineAsync**.

## Metrics

| Metric | Count |
|--------|------:|
| New domain entities | 2 |
| Extended entities | 2 (WorkflowNode layout, WorkflowTemplate scope) |
| Designer API endpoints | 16 |
| New permissions | 4 |
| Migrations | 1 (`AddVisualWorkflowDesigner`) |
| Frontend pages | 5 |
| Unit tests added | 3 |
| Total unit tests | 120 |

## Validation

- `dotnet build`: 0 errors, 0 warnings
- `dotnet test`: 120/120
- Migration applied to PostgreSQL
- Docker postgres/redis: healthy

## Security

- Tenant isolation on all designer operations
- Permission-based designer access with workflows.manage fallback
- Simulation does not start real workflow instances

## Technical Debt

- Batch graph sync (add/remove nodes from canvas) still uses engine graph API for structural changes
- Simulation is linear path walk, not full engine branch evaluation
- Template import does not auto-create WorkflowDefinition from graph
