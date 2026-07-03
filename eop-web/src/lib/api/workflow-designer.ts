import { apiClient } from "@/lib/api/client";
import type {
  WorkflowDesignerCanvas,
  WorkflowDesignerLibraryItem,
  WorkflowDesignerSnapshot,
  WorkflowDesignerTemplate,
  WorkflowDesignerValidation,
  WorkflowSimulationSession,
  WorkflowVersionDiff,
} from "@/types/workflow-designer";

const base = "/api/workflows/designer";

export async function getDesignerCanvas(workflowVersionId: string) {
  return apiClient<WorkflowDesignerCanvas>(`${base}/canvas/${workflowVersionId}`);
}

export async function saveDesignerCanvas(
  workflowVersionId: string,
  body: {
    nodes: WorkflowDesignerCanvas["nodes"];
    edges: WorkflowDesignerCanvas["edges"];
    viewport?: WorkflowDesignerCanvas["viewport"];
    isAutoSave?: boolean;
    changeSummary?: string;
  },
) {
  return apiClient<WorkflowDesignerCanvas>(`${base}/canvas/${workflowVersionId}`, {
    method: "PUT",
    body: JSON.stringify(body),
  });
}

export async function validateDesignerCanvas(workflowVersionId: string) {
  return apiClient<WorkflowDesignerValidation>(`${base}/canvas/${workflowVersionId}/validate`, {
    method: "POST",
  });
}

export async function getDesignerSnapshots(workflowVersionId: string) {
  return apiClient<WorkflowDesignerSnapshot[]>(`${base}/canvas/${workflowVersionId}/snapshots`);
}

export async function compareWorkflowVersions(leftVersionId: string, rightVersionId: string) {
  return apiClient<WorkflowVersionDiff>(
    `${base}/versions/compare?leftVersionId=${leftVersionId}&rightVersionId=${rightVersionId}`,
  );
}

export async function getDesignerTemplates(scope?: string) {
  const q = scope ? `?scope=${scope}` : "";
  return apiClient<WorkflowDesignerTemplate[]>(`${base}/templates${q}`);
}

export async function getDesignerLibrary() {
  return apiClient<WorkflowDesignerLibraryItem[]>(`${base}/library`);
}

export async function startWorkflowSimulation(workflowVersionId: string) {
  return apiClient<WorkflowSimulationSession>(`${base}/simulation`, {
    method: "POST",
    body: JSON.stringify({ workflowVersionId }),
  });
}

export async function getWorkflowSimulation(sessionId: string) {
  return apiClient<WorkflowSimulationSession>(`${base}/simulation/${sessionId}`);
}

export async function advanceWorkflowSimulation(sessionId: string) {
  return apiClient<WorkflowSimulationSession>(`${base}/simulation/${sessionId}/advance`, {
    method: "POST",
  });
}

export async function importDesignerTemplate(body: {
  name: string;
  graphJson: string;
  scope: string;
  categoryId?: string;
}) {
  return apiClient<string>(`${base}/templates/import`, {
    method: "POST",
    body: JSON.stringify(body),
  });
}

export async function exportDesignerTemplate(templateId: string) {
  return apiClient<{ templateId: string; name: string; graphJson: string; schemaVersion: string }>(
    `${base}/templates/${templateId}/export`,
  );
}

export async function rollbackWorkflowVersion(
  workflowDefinitionId: string,
  sourceVersionId: string,
  changelog?: string,
) {
  return apiClient<string>(`${base}/${workflowDefinitionId}/rollback`, {
    method: "POST",
    body: JSON.stringify({ sourceVersionId, changelog }),
  });
}
