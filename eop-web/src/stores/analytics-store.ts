import { create } from "zustand";
import { persist } from "zustand/middleware";

import type { AnalyticsGlobalFilter } from "@/types/analytics";

type AnalyticsState = {
  autoRefresh: boolean;
  refreshIntervalMs: number;
  globalFilter: AnalyticsGlobalFilter;
  setAutoRefresh: (value: boolean) => void;
  setRefreshIntervalMs: (ms: number) => void;
  setGlobalFilter: (filter: AnalyticsGlobalFilter) => void;
};

export const useAnalyticsStore = create<AnalyticsState>()(
  persist(
    (set) => ({
      autoRefresh: true,
      refreshIntervalMs: 30_000,
      globalFilter: {},
      setAutoRefresh: (autoRefresh) => set({ autoRefresh }),
      setRefreshIntervalMs: (refreshIntervalMs) => set({ refreshIntervalMs }),
      setGlobalFilter: (globalFilter) => set({ globalFilter }),
    }),
    { name: "eop-analytics" },
  ),
);
