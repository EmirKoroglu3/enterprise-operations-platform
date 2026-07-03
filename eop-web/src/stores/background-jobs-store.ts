import { create } from "zustand";



import type {

  BackgroundJobExecutionState,

  BackgroundJobScheduleType,

} from "@/types/background-jobs";



type BackgroundJobsUiState = {

  selectedJobId: string | null;

  keywords: string;

  stateFilter: BackgroundJobExecutionState | "";

  scheduleTypeFilter: BackgroundJobScheduleType | "";

  pageNumber: number;

  pageSize: number;

  autoRefresh: boolean;

  refreshIntervalMs: number;

  setSelectedJob: (id: string | null) => void;

  setKeywords: (keywords: string) => void;

  setStateFilter: (state: BackgroundJobExecutionState | "") => void;

  setScheduleTypeFilter: (scheduleType: BackgroundJobScheduleType | "") => void;

  setPageNumber: (page: number) => void;

  setPageSize: (size: number) => void;

  toggleAutoRefresh: () => void;

  clear: () => void;

};



export const useBackgroundJobsStore = create<BackgroundJobsUiState>((set) => ({

  selectedJobId: null,

  keywords: "",

  stateFilter: "",

  scheduleTypeFilter: "",

  pageNumber: 1,

  pageSize: 20,

  autoRefresh: true,

  refreshIntervalMs: 30_000,

  setSelectedJob: (id) => set({ selectedJobId: id }),

  setKeywords: (keywords) => set({ keywords, pageNumber: 1 }),

  setStateFilter: (stateFilter) => set({ stateFilter, pageNumber: 1 }),

  setScheduleTypeFilter: (scheduleTypeFilter) => set({ scheduleTypeFilter, pageNumber: 1 }),

  setPageNumber: (pageNumber) => set({ pageNumber }),

  setPageSize: (pageSize) => set({ pageSize, pageNumber: 1 }),

  toggleAutoRefresh: () => set((s) => ({ autoRefresh: !s.autoRefresh })),

  clear: () =>

    set({

      selectedJobId: null,

      keywords: "",

      stateFilter: "",

      scheduleTypeFilter: "",

      pageNumber: 1,

      pageSize: 20,

    }),

}));


