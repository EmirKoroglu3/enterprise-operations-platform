import { create } from "zustand";

type MicrosoftStore = {
  autoRefresh: boolean;
  refreshIntervalMs: number;
  toggleAutoRefresh: () => void;
};

export const useMicrosoftStore = create<MicrosoftStore>((set) => ({
  autoRefresh: true,
  refreshIntervalMs: 60_000,
  toggleAutoRefresh: () => set((s) => ({ autoRefresh: !s.autoRefresh })),
}));
