import { apiClient } from "@/lib/api/client";
import type {
  DecisionCategory,
  DecisionDashboard,
  DecisionDetail,
  DecisionListItem,
  DecisionPriority,
  DecisionSearchFilter,
  DecisionStatus,
  DecisionType,
  PaginatedList,
} from "@/types/decisions";
import type { DecisionApprovalMode, DecisionApprovalStep } from "@/types/decisions";
import type { MeetingPriority } from "@/types/agenda-minutes";

export async function searchDecisions(params: {
  pageNumber?: number;
  pageSize?: number;
  status?: DecisionStatus;
  ownerUserId?: string;
  meetingId?: string;
  departmentId?: string;
  priority?: DecisionPriority;
  from?: string;
  to?: string;
  keywords?: string;
}): Promise<PaginatedList<DecisionListItem>> {
  const q = new URLSearchParams();
  if (params.pageNumber) q.set("pageNumber", String(params.pageNumber));
  if (params.pageSize) q.set("pageSize", String(params.pageSize));
  if (params.status != null) q.set("status", String(params.status));
  if (params.ownerUserId) q.set("ownerUserId", params.ownerUserId);
  if (params.meetingId) q.set("meetingId", params.meetingId);
  if (params.departmentId) q.set("departmentId", params.departmentId);
  if (params.priority != null) q.set("priority", String(params.priority));
  if (params.from) q.set("from", params.from);
  if (params.to) q.set("to", params.to);
  if (params.keywords) q.set("keywords", params.keywords);
  return apiClient(`/api/decisions?${q.toString()}`);
}

export async function getDecision(id: string): Promise<DecisionDetail> {
  return apiClient(`/api/decisions/${id}`);
}

export async function createDecision(payload: {
  title: string;
  ownerUserId: string;
  summary?: string | null;
  priority?: DecisionPriority;
  approvalMode?: DecisionApprovalMode;
  sponsorUserId?: string;
  responsibleDepartmentId?: string;
  committeeId?: string;
  relatedMeetingId?: string;
  relatedAgendaItemId?: string;
  relatedMinutesSectionId?: string;
  relatedDiscussionItemId?: string;
}): Promise<string> {
  return apiClient("/api/decisions", {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export async function updateDecision(
  id: string,
  payload: {
    title: string;
    summary?: string | null;
    priority: DecisionPriority;
    ownerUserId: string;
    sponsorUserId?: string | null;
    responsibleDepartmentId?: string | null;
    committeeId?: string | null;
    businessJustification?: string | null;
    expectedBenefits?: string | null;
    risks?: string | null;
    cost?: number | null;
    budget?: number | null;
    businessImpact?: string | null;
    technicalImpact?: string | null;
    dueDate?: string | null;
    reviewDate?: string | null;
  },
): Promise<void> {
  return apiClient(`/api/decisions/${id}`, {
    method: "PUT",
    body: JSON.stringify(payload),
  });
}

export async function deleteDecision(id: string): Promise<void> {
  return apiClient(`/api/decisions/${id}`, { method: "DELETE" });
}

export async function convertPendingDecision(pendingDecisionId: string): Promise<string> {
  return apiClient(`/api/decisions/from-pending/${pendingDecisionId}`, { method: "POST" });
}

export async function configureApproval(
  id: string,
  payload: { approvalMode: DecisionApprovalMode; steps: DecisionApprovalStep[] },
): Promise<void> {
  return apiClient(`/api/decisions/${id}/approval/configure`, {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export async function proposeDecision(id: string): Promise<void> {
  return apiClient(`/api/decisions/${id}/lifecycle/propose`, { method: "POST" });
}
export async function approveDecision(id: string, note?: string): Promise<void> {
  return apiClient(`/api/decisions/${id}/lifecycle/approve`, {
    method: "POST",
    body: JSON.stringify({ note }),
  });
}
export async function rejectDecision(id: string, reason: string): Promise<void> {
  return apiClient(`/api/decisions/${id}/lifecycle/reject`, {
    method: "POST",
    body: JSON.stringify({ reason }),
  });
}
export async function cancelDecision(id: string, reason: string): Promise<void> {
  return apiClient(`/api/decisions/${id}/lifecycle/cancel`, {
    method: "POST",
    body: JSON.stringify({ reason }),
  });
}
export async function archiveDecision(id: string): Promise<void> {
  return apiClient(`/api/decisions/${id}/lifecycle/archive`, { method: "POST" });
}

export async function addStakeholder(id: string, userId: string): Promise<void> {
  return apiClient(`/api/decisions/${id}/stakeholders/${userId}`, { method: "POST" });
}
export async function removeStakeholder(id: string, userId: string): Promise<void> {
  return apiClient(`/api/decisions/${id}/stakeholders/${userId}`, { method: "DELETE" });
}

export async function linkMeetingDocument(id: string, meetingDocumentId: string): Promise<void> {
  return apiClient(`/api/decisions/${id}/documents/meeting/${meetingDocumentId}`, { method: "POST" });
}

export async function linkObject(id: string, objectType: string, objectId: string): Promise<void> {
  return apiClient(`/api/decisions/${id}/links`, {
    method: "POST",
    body: JSON.stringify({ objectType, objectId }),
  });
}
export async function unlinkObject(id: string, objectType: string, objectId: string): Promise<void> {
  return apiClient(`/api/decisions/${id}/links`, {
    method: "DELETE",
    body: JSON.stringify({ objectType, objectId }),
  });
}

export async function createDecisionPendingActionItem(
  id: string,
  payload: {
    title: string;
    description?: string;
    responsibleUserId?: string;
    dueDate?: string;
    priority: MeetingPriority;
  },
): Promise<string> {
  return apiClient(`/api/decisions/${id}/pending-action-items`, {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export async function getDashboard(): Promise<DecisionDashboard> {
  return apiClient("/api/decisions/dashboard");
}

export async function getDecisionTypes(): Promise<DecisionType[]> {
  return apiClient("/api/decisions/catalog/types");
}
export async function createDecisionType(payload: { name: string; code: string }): Promise<string> {
  return apiClient("/api/decisions/catalog/types", { method: "POST", body: JSON.stringify(payload) });
}
export async function updateDecisionType(
  id: string,
  payload: { name: string; code: string; isActive: boolean },
): Promise<void> {
  return apiClient(`/api/decisions/catalog/types/${id}`, { method: "PUT", body: JSON.stringify(payload) });
}
export async function deleteDecisionType(id: string): Promise<void> {
  return apiClient(`/api/decisions/catalog/types/${id}`, { method: "DELETE" });
}

export async function getDecisionCategories(): Promise<DecisionCategory[]> {
  return apiClient("/api/decisions/catalog/categories");
}
export async function createDecisionCategory(payload: { name: string; code: string; color?: string }): Promise<string> {
  return apiClient("/api/decisions/catalog/categories", { method: "POST", body: JSON.stringify(payload) });
}
export async function updateDecisionCategory(
  id: string,
  payload: { name: string; code: string; color?: string | null; isActive: boolean },
): Promise<void> {
  return apiClient(`/api/decisions/catalog/categories/${id}`, { method: "PUT", body: JSON.stringify(payload) });
}
export async function deleteDecisionCategory(id: string): Promise<void> {
  return apiClient(`/api/decisions/catalog/categories/${id}`, { method: "DELETE" });
}

export type { DecisionSearchFilter };

