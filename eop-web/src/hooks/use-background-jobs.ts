"use client";



import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";



import * as api from "@/lib/api/background-jobs";

import { useBackgroundJobsStore } from "@/stores/background-jobs-store";

import type { BackgroundJobSearchFilter } from "@/types/background-jobs";



export const backgroundJobKeys = {

  all: ["background-jobs"] as const,

  search: (params: Record<string, unknown>) =>

    [...backgroundJobKeys.all, "search", params] as const,

  detail: (id: string) => [...backgroundJobKeys.all, "detail", id] as const,

  history: (id: string) => [...backgroundJobKeys.all, "history", id] as const,

  dashboard: () => [...backgroundJobKeys.all, "dashboard"] as const,

  scheduler: () => [...backgroundJobKeys.all, "scheduler"] as const,

  monitoring: {

    failed: (params: Record<string, unknown>) =>

      [...backgroundJobKeys.all, "monitoring", "failed", params] as const,

    retryQueue: (params: Record<string, unknown>) =>

      [...backgroundJobKeys.all, "monitoring", "retry-queue", params] as const,

    running: (params: Record<string, unknown>) =>

      [...backgroundJobKeys.all, "monitoring", "running", params] as const,

  },

};



function useRefreshInterval() {

  const autoRefresh = useBackgroundJobsStore((s) => s.autoRefresh);

  const refreshIntervalMs = useBackgroundJobsStore((s) => s.refreshIntervalMs);

  return autoRefresh ? refreshIntervalMs : false;

}



export function useBackgroundJobsSearch(params: {

  pageNumber: number;

  pageSize: number;

  filter?: BackgroundJobSearchFilter;

}) {

  const p = {

    pageNumber: params.pageNumber,

    pageSize: params.pageSize,

    filter: params.filter,

  };

  return useQuery({

    queryKey: backgroundJobKeys.search(p),

    queryFn: () => api.searchBackgroundJobs(p),

    refetchInterval: useRefreshInterval(),

  });

}



export function useBackgroundJob(id: string) {

  return useQuery({

    queryKey: backgroundJobKeys.detail(id),

    queryFn: () => api.getBackgroundJob(id),

    enabled: Boolean(id),

  });

}



export function useBackgroundJobHistory(id: string) {

  return useQuery({

    queryKey: backgroundJobKeys.history(id),

    queryFn: () => api.getBackgroundJobHistory(id),

    enabled: Boolean(id),

  });

}



export function useBackgroundJobDashboard() {

  return useQuery({

    queryKey: backgroundJobKeys.dashboard(),

    queryFn: api.getBackgroundJobDashboard,

    refetchInterval: useRefreshInterval(),

  });

}



export function useBackgroundJobSchedulerDashboard() {

  return useQuery({

    queryKey: backgroundJobKeys.scheduler(),

    queryFn: api.getBackgroundJobSchedulerDashboard,

    refetchInterval: useRefreshInterval(),

  });

}



export function useFailedBackgroundJobs(params: {

  pageNumber: number;

  pageSize: number;

  keywords?: string;

}) {

  return useQuery({

    queryKey: backgroundJobKeys.monitoring.failed(params),

    queryFn: () => api.getFailedBackgroundJobs(params),

    refetchInterval: useRefreshInterval(),

  });

}



export function useBackgroundJobRetryQueue(params: { pageNumber: number; pageSize: number }) {

  return useQuery({

    queryKey: backgroundJobKeys.monitoring.retryQueue(params),

    queryFn: () => api.getBackgroundJobRetryQueue(params),

    refetchInterval: useRefreshInterval(),

  });

}



export function useRunningBackgroundJobs(params: { pageNumber: number; pageSize: number }) {

  return useQuery({

    queryKey: backgroundJobKeys.monitoring.running(params),

    queryFn: () => api.getRunningBackgroundJobs(params),

    refetchInterval: useRefreshInterval(),

  });

}



export function useBackgroundJobMutations() {

  const qc = useQueryClient();

  const invalidateAll = () => qc.invalidateQueries({ queryKey: backgroundJobKeys.all });



  return {

    retry: useMutation({

      mutationFn: api.retryBackgroundJob,

      onSuccess: invalidateAll,

    }),

    cancel: useMutation({

      mutationFn: ({ id, reason }: { id: string; reason?: string }) =>

        api.cancelBackgroundJob(id, reason),

      onSuccess: (_data, vars) => {

        qc.invalidateQueries({ queryKey: backgroundJobKeys.detail(vars.id) });

        invalidateAll();

      },

    }),

    deleteDeadLetter: useMutation({

      mutationFn: api.deleteDeadLetterItem,

      onSuccess: invalidateAll,

    }),

  };

}


