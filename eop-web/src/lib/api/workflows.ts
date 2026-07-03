import { apiClient } from "@/lib/api/client";
import type {
  PaginatedList,
  WorkflowApprovalQueueItem,
  WorkflowDefinitionDetail,
  WorkflowDefinitionListItem,
  WorkflowInstanceDetail,
  WorkflowLifecycleState,
  WorkflowSearchFilter,
  WorkflowTemplate,
  WorkflowVersionSummary,
} from "@/types/workflows";

function appendFilter(q: URLSearchParams, filter?: WorkflowSearchFilter) {
  if (!filter) return;
  if (filter.categoryId) q.set("categoryId", filter.categoryId);
  if (filter.isActive != null) q.set("isActive", String(filter.isActive));
  if (filter.publishedState != null) q.set("publishedState", String(filter.publishedState));
  if (filter.keywords) q.set("keywords", filter.keywords);
}

export async function searchWorkflows(params: {
  pageNumber?: number;
  pageSize?: number;
  filter?: WorkflowSearchFilter;
}): Promise<PaginatedList<WorkflowDefinitionListItem>> {
  const q = new URLSearchParams();
  if (params.pageNumber) q.set("pageNumber", String(params.pageNumber));
  if (params.pageSize) q.set("pageSize", String(params.pageSize));
  appendFilter(q, params.filter);
  return apiClient(`/api/workflows?${q.toString()}`);
}

export async function getWorkflow(id: string): Promise<WorkflowDefinitionDetail> {
  return apiClient(`/api/workflows/${id}`);
}

export async function createWorkflow(payload: {
  name: string;
  code: string;
  description?: string | null;
  categoryId?: string | null;
}): Promise<string> {
  return apiClient("/api/workflows", {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export async function updateWorkflow(
  id: string,
  payload: {
    name: string;
    code: string;
    description?: string | null;
    categoryId?: string | null;
    isActive: boolean;
  },
): Promise<void> {
  return apiClient(`/api/workflows/${id}`, {
    method: "PUT",
    body: JSON.stringify(payload),
  });
}

export async function deleteWorkflow(id: string): Promise<void> {
  return apiClient(`/api/workflows/${id}`, { method: "DELETE" });
}

export async function activateWorkflow(id: string): Promise<void> {
  return apiClient(`/api/workflows/${id}/activate`, { method: "POST" });
}

export async function deactivateWorkflow(id: string): Promise<void> {
  return apiClient(`/api/workflows/${id}/deactivate`, { method: "POST" });
}

export async function createWorkflowDraftVersion(
  workflowId: string,
  changelog?: string | null,
): Promise<string> {
  return apiClient(`/api/workflows/${workflowId}/versions/draft`, {
    method: "POST",
    body: JSON.stringify({ changelog: changelog ?? null }),
  });
}

export async function publishWorkflowVersion(
  workflowId: string,
  workflowVersionId: string,
): Promise<void> {
  return apiClient(`/api/workflows/${workflowId}/versions/${workflowVersionId}/publish`, {
    method: "POST",
  });
}

export async function unpublishWorkflow(workflowId: string): Promise<void> {
  return apiClient(`/api/workflows/${workflowId}/unpublish`, { method: "POST" });
}

export async function listCatalogTemplates(): Promise<WorkflowTemplate[]> {
  return apiClient("/api/workflows/catalog/templates");
}

export async function createCatalogTemplate(payload: {
  name: string;
  description?: string | null;
  categoryId?: string | null;
  definitionJson?: string | null;
}): Promise<string> {
  return apiClient("/api/workflows/catalog/templates", {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export async function updateCatalogTemplate(
  id: string,
  payload: {
    name: string;
    description?: string | null;
    categoryId?: string | null;
    definitionJson?: string | null;
    isActive: boolean;
  },
): Promise<void> {
  return apiClient(`/api/workflows/catalog/templates/${id}`, {
    method: "PUT",
    body: JSON.stringify(payload),
  });
}

export async function deleteCatalogTemplate(id: string): Promise<void> {
  return apiClient(`/api/workflows/catalog/templates/${id}`, { method: "DELETE" });
}

export async function getWorkflowInstance(instanceId: string): Promise<WorkflowInstanceDetail> {
  return apiClient(`/api/workflows/instances/${instanceId}`);
}

export async function getApprovalQueue(assigneeUserId?: string): Promise<WorkflowApprovalQueueItem[]> {
  const q = new URLSearchParams();
  if (assigneeUserId) q.set("assigneeUserId", assigneeUserId);
  const qs = q.toString();
  return apiClient(`/api/workflows/approvals/queue${qs ? `?${qs}` : ""}`);
}

export async function approveWorkflowApproval(payload: {
  workflowInstanceId: string;
  approvalRequestId: string;
  approverUserId: string;
  note?: string | null;
}): Promise<void> {
  return apiClient(
    `/api/workflows/instances/${payload.workflowInstanceId}/approvals/${payload.approvalRequestId}/approve`,
    {
      method: "POST",
      body: JSON.stringify({
        approverUserId: payload.approverUserId,
        note: payload.note ?? null,
      }),
    },
  );
}

export async function rejectWorkflowApproval(payload: {
  workflowInstanceId: string;
  approvalRequestId: string;
  approverUserId: string;
  reason: string;
}): Promise<void> {
  return apiClient(
    `/api/workflows/instances/${payload.workflowInstanceId}/approvals/${payload.approvalRequestId}/reject`,
    {
      method: "POST",
      body: JSON.stringify({
        approverUserId: payload.approverUserId,
        reason: payload.reason,
      }),
    },
  );
}

export async function getWorkflowDashboard(): Promise<{
  instancesByStatus: { status: number; count: number }[];
  versionsByState: { state: WorkflowLifecycleState; count: number }[];
  approvalQueue: WorkflowApprovalQueueItem[];
  recentInstances: {
    id: string;
    workflowDefinitionId: string;
    workflowVersionId: string;
    status: number;
    currentNodeId?: string | null;
    primaryLink: { objectType: string; objectId: string };
    createdAt: string;
  }[];
}> {
  return apiClient("/api/workflows/dashboard");
}

/** Versions are embedded in workflow detail; this helper extracts them. */
export function getVersionsFromDetail(detail: WorkflowDefinitionDetail): WorkflowVersionSummary[] {
  return detail.versions ?? [];
}
