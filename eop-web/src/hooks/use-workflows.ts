"use client";

import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";

import * as api from "@/lib/api/workflows";
import type { WorkflowSearchFilter } from "@/types/workflows";

export const workflowKeys = {
  all: ["workflows"] as const,
  search: (params: Record<string, unknown>) => [...workflowKeys.all, "search", params] as const,
  detail: (id: string) => [...workflowKeys.all, "detail", id] as const,
  templates: () => [...workflowKeys.all, "catalog-templates"] as const,
  instances: {
    detail: (instanceId: string) => [...workflowKeys.all, "instances", "detail", instanceId] as const,
  },
  approvals: {
    queue: (assigneeUserId?: string) =>
      [...workflowKeys.all, "approvals", "queue", assigneeUserId ?? "all"] as const,
  },
  dashboard: () => [...workflowKeys.all, "dashboard"] as const,
};

export function useWorkflowsSearch(params: {
  pageNumber: number;
  pageSize: number;
  filter?: WorkflowSearchFilter;
}) {
  const p = { pageNumber: params.pageNumber, pageSize: params.pageSize, filter: params.filter };
  return useQuery({
    queryKey: workflowKeys.search(p),
    queryFn: () => api.searchWorkflows(p),
  });
}

export function useWorkflow(id: string) {
  return useQuery({
    queryKey: workflowKeys.detail(id),
    queryFn: () => api.getWorkflow(id),
    enabled: Boolean(id),
  });
}

export function useCatalogTemplates() {
  return useQuery({
    queryKey: workflowKeys.templates(),
    queryFn: () => api.listCatalogTemplates(),
  });
}

export function useWorkflowInstance(instanceId: string) {
  return useQuery({
    queryKey: workflowKeys.instances.detail(instanceId),
    queryFn: () => api.getWorkflowInstance(instanceId),
    enabled: Boolean(instanceId),
  });
}

export function useWorkflowApprovalsQueue(assigneeUserId?: string) {
  return useQuery({
    queryKey: workflowKeys.approvals.queue(assigneeUserId),
    queryFn: () => api.getApprovalQueue(assigneeUserId),
  });
}

export function useWorkflowDashboard() {
  return useQuery({
    queryKey: workflowKeys.dashboard(),
    queryFn: () => api.getWorkflowDashboard(),
  });
}

export function useWorkflowMutations() {
  const qc = useQueryClient();
  const invalidateAll = () => qc.invalidateQueries({ queryKey: workflowKeys.all });

  return {
    createWorkflow: useMutation({
      mutationFn: api.createWorkflow,
      onSuccess: invalidateAll,
    }),
    updateWorkflow: useMutation({
      mutationFn: ({ id, payload }: { id: string; payload: Parameters<typeof api.updateWorkflow>[1] }) =>
        api.updateWorkflow(id, payload),
      onSuccess: (_data, vars) => {
        qc.invalidateQueries({ queryKey: workflowKeys.detail(vars.id) });
        invalidateAll();
      },
    }),
    deleteWorkflow: useMutation({
      mutationFn: api.deleteWorkflow,
      onSuccess: invalidateAll,
    }),
    activateWorkflow: useMutation({
      mutationFn: api.activateWorkflow,
      onSuccess: (_data, id) => qc.invalidateQueries({ queryKey: workflowKeys.detail(id) }),
    }),
    deactivateWorkflow: useMutation({
      mutationFn: api.deactivateWorkflow,
      onSuccess: (_data, id) => qc.invalidateQueries({ queryKey: workflowKeys.detail(id) }),
    }),
    createDraftVersion: useMutation({
      mutationFn: ({ workflowId, changelog }: { workflowId: string; changelog?: string | null }) =>
        api.createWorkflowDraftVersion(workflowId, changelog),
      onSuccess: (_data, vars) => qc.invalidateQueries({ queryKey: workflowKeys.detail(vars.workflowId) }),
    }),
    publishVersion: useMutation({
      mutationFn: ({
        workflowId,
        workflowVersionId,
      }: {
        workflowId: string;
        workflowVersionId: string;
      }) => api.publishWorkflowVersion(workflowId, workflowVersionId),
      onSuccess: (_data, vars) => {
        qc.invalidateQueries({ queryKey: workflowKeys.detail(vars.workflowId) });
      },
    }),
    unpublishWorkflow: useMutation({
      mutationFn: api.unpublishWorkflow,
      onSuccess: (_data, workflowId) => qc.invalidateQueries({ queryKey: workflowKeys.detail(workflowId) }),
    }),
    createCatalogTemplate: useMutation({
      mutationFn: api.createCatalogTemplate,
      onSuccess: () => qc.invalidateQueries({ queryKey: workflowKeys.templates() }),
    }),
    updateCatalogTemplate: useMutation({
      mutationFn: ({ id, payload }: { id: string; payload: Parameters<typeof api.updateCatalogTemplate>[1] }) =>
        api.updateCatalogTemplate(id, payload),
      onSuccess: () => qc.invalidateQueries({ queryKey: workflowKeys.templates() }),
    }),
    deleteCatalogTemplate: useMutation({
      mutationFn: api.deleteCatalogTemplate,
      onSuccess: () => qc.invalidateQueries({ queryKey: workflowKeys.templates() }),
    }),
    approve: useMutation({
      mutationFn: api.approveWorkflowApproval,
      onSuccess: () => {
        qc.invalidateQueries({ queryKey: workflowKeys.approvals.queue() });
        invalidateAll();
      },
    }),
    reject: useMutation({
      mutationFn: api.rejectWorkflowApproval,
      onSuccess: () => {
        qc.invalidateQueries({ queryKey: workflowKeys.approvals.queue() });
        invalidateAll();
      },
    }),
  };
}

/** @deprecated Use useWorkflowInstance */
export const useWorkflowExecution = useWorkflowInstance;
