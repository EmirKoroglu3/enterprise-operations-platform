"use client";

import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";

import * as api from "@/lib/api/decisions";
import type {
  DecisionApprovalMode,
  DecisionApprovalStep,
  DecisionPriority,
  DecisionSearchFilter,
  DecisionStatus,
} from "@/types/decisions";

export const decisionKeys = {
  all: ["decisions"] as const,
  search: (params: Record<string, unknown>) =>
    [...decisionKeys.all, "search", params] as const,
  detail: (id: string) => [...decisionKeys.all, "detail", id] as const,
  dashboard: () => [...decisionKeys.all, "dashboard"] as const,
  catalog: {
    types: () => [...decisionKeys.all, "catalog", "types"] as const,
    categories: () => [...decisionKeys.all, "catalog", "categories"] as const,
  },
};

export function useDecisionsSearch(params: {
  pageNumber: number;
  pageSize: number;
  filter?: DecisionSearchFilter;
}) {
  const p = {
    pageNumber: params.pageNumber,
    pageSize: params.pageSize,
    ...(params.filter ?? {}),
  };
  return useQuery({
    queryKey: decisionKeys.search(p),
    queryFn: () => api.searchDecisions(p),
  });
}

export function useDecision(id: string) {
  return useQuery({
    queryKey: decisionKeys.detail(id),
    queryFn: () => api.getDecision(id),
    enabled: Boolean(id),
  });
}

export function useDecisionMutations() {
  const qc = useQueryClient();

  return {
    create: useMutation({
      mutationFn: api.createDecision,
      onSuccess: () => qc.invalidateQueries({ queryKey: decisionKeys.all }),
    }),
    update: useMutation({
      mutationFn: ({ id, payload }: { id: string; payload: Parameters<typeof api.updateDecision>[1] }) =>
        api.updateDecision(id, payload),
      onSuccess: (_data, vars) => {
        qc.invalidateQueries({ queryKey: decisionKeys.detail(vars.id) });
        qc.invalidateQueries({ queryKey: decisionKeys.all });
      },
    }),
    remove: useMutation({
      mutationFn: api.deleteDecision,
      onSuccess: () => qc.invalidateQueries({ queryKey: decisionKeys.all }),
    }),
    convertPending: useMutation({
      mutationFn: api.convertPendingDecision,
      onSuccess: () => qc.invalidateQueries({ queryKey: decisionKeys.all }),
    }),
    configureApproval: useMutation({
      mutationFn: (vars: { id: string; approvalMode: DecisionApprovalMode; steps: DecisionApprovalStep[] }) =>
        api.configureApproval(vars.id, { approvalMode: vars.approvalMode, steps: vars.steps }),
      onSuccess: (_data, vars) => qc.invalidateQueries({ queryKey: decisionKeys.detail(vars.id) }),
    }),
    propose: useMutation({
      mutationFn: api.proposeDecision,
      onSuccess: (_data, id) => qc.invalidateQueries({ queryKey: decisionKeys.detail(id) }),
    }),
    approve: useMutation({
      mutationFn: ({ id, note }: { id: string; note?: string }) => api.approveDecision(id, note),
      onSuccess: (_data, vars) => {
        qc.invalidateQueries({ queryKey: decisionKeys.detail(vars.id) });
        qc.invalidateQueries({ queryKey: decisionKeys.dashboard() });
      },
    }),
    reject: useMutation({
      mutationFn: ({ id, reason }: { id: string; reason: string }) => api.rejectDecision(id, reason),
      onSuccess: (_data, vars) => {
        qc.invalidateQueries({ queryKey: decisionKeys.detail(vars.id) });
        qc.invalidateQueries({ queryKey: decisionKeys.dashboard() });
      },
    }),
    cancel: useMutation({
      mutationFn: ({ id, reason }: { id: string; reason: string }) => api.cancelDecision(id, reason),
      onSuccess: (_data, vars) => qc.invalidateQueries({ queryKey: decisionKeys.detail(vars.id) }),
    }),
    archive: useMutation({
      mutationFn: api.archiveDecision,
      onSuccess: (_data, id) => qc.invalidateQueries({ queryKey: decisionKeys.detail(id) }),
    }),
    createPendingAction: useMutation({
      mutationFn: ({ id, payload }: { id: string; payload: Parameters<typeof api.createDecisionPendingActionItem>[1] }) =>
        api.createDecisionPendingActionItem(id, payload),
    }),
  };
}

export function useDecisionDashboard() {
  return useQuery({
    queryKey: decisionKeys.dashboard(),
    queryFn: api.getDashboard,
  });
}

export function useDecisionCatalog() {
  const types = useQuery({
    queryKey: decisionKeys.catalog.types(),
    queryFn: api.getDecisionTypes,
  });
  const categories = useQuery({
    queryKey: decisionKeys.catalog.categories(),
    queryFn: api.getDecisionCategories,
  });

  return { types, categories };
}

export type { DecisionStatus, DecisionPriority };

