"use client";

import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";

import * as api from "@/lib/api/analytics";
import { useAnalyticsStore } from "@/stores/analytics-store";

import type { AnalyticsGlobalFilter } from "@/types/analytics";

export const analyticsKeys = {
  all: ["analytics"] as const,
  executive: (filter?: AnalyticsGlobalFilter) => [...analyticsKeys.all, "executive", filter] as const,
  personal: (filter?: AnalyticsGlobalFilter) => [...analyticsKeys.all, "personal", filter] as const,
  department: (id: string, filter?: AnalyticsGlobalFilter) =>
    [...analyticsKeys.all, "department", id, filter] as const,
  kpis: (filter?: AnalyticsGlobalFilter) => [...analyticsKeys.all, "kpis", filter] as const,
  catalog: () => [...analyticsKeys.all, "catalog"] as const,
  layout: (dashboardId?: string) => [...analyticsKeys.all, "layout", dashboardId] as const,
  scheduled: () => [...analyticsKeys.all, "scheduled"] as const,
};

function useRefreshInterval() {
  const autoRefresh = useAnalyticsStore((s) => s.autoRefresh);
  const ms = useAnalyticsStore((s) => s.refreshIntervalMs);
  return autoRefresh ? ms : false;
}

export function useExecutiveDashboard(filter?: AnalyticsGlobalFilter) {
  return useQuery({
    queryKey: analyticsKeys.executive(filter),
    queryFn: () => api.getExecutiveDashboard(filter),
    refetchInterval: useRefreshInterval(),
  });
}

export function usePersonalDashboard(filter?: AnalyticsGlobalFilter) {
  return useQuery({
    queryKey: analyticsKeys.personal(filter),
    queryFn: () => api.getPersonalDashboard(filter),
    refetchInterval: useRefreshInterval(),
  });
}

export function useDepartmentDashboard(departmentId: string, filter?: AnalyticsGlobalFilter) {
  return useQuery({
    queryKey: analyticsKeys.department(departmentId, filter),
    queryFn: () => api.getDepartmentDashboard(departmentId, filter),
    enabled: !!departmentId,
    refetchInterval: useRefreshInterval(),
  });
}

export function useAnalyticsKpis(filter?: AnalyticsGlobalFilter) {
  return useQuery({
    queryKey: analyticsKeys.kpis(filter),
    queryFn: () => api.getAnalyticsKpis(filter),
  });
}

export function useWidgetCatalog() {
  return useQuery({ queryKey: analyticsKeys.catalog(), queryFn: api.getWidgetCatalog });
}

export function useWidgetLayout(dashboardId?: string) {
  return useQuery({
    queryKey: analyticsKeys.layout(dashboardId),
    queryFn: () => api.getWidgetLayout(dashboardId),
  });
}

export function useScheduledReports() {
  return useQuery({ queryKey: analyticsKeys.scheduled(), queryFn: () => api.searchScheduledReports() });
}

export function useAnalyticsMutations() {
  const qc = useQueryClient();
  const invalidate = () => qc.invalidateQueries({ queryKey: analyticsKeys.all });

  return {
    exportReport: useMutation({ mutationFn: api.exportReport }),
    createScheduledReport: useMutation({
      mutationFn: api.createScheduledReport,
      onSuccess: invalidate,
    }),
    invalidateCache: useMutation({ mutationFn: api.invalidateAnalyticsCache, onSuccess: invalidate }),
    saveLayout: useMutation({ mutationFn: api.saveWidgetLayout, onSuccess: invalidate }),
  };
}
