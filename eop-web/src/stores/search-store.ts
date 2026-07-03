import { create } from "zustand";
import { persist } from "zustand/middleware";

type SearchState = {
  recentQueries: string[];
  addRecentQuery: (q: string) => void;
  clearRecent: () => void;
};

export const useSearchStore = create<SearchState>()(
  persist(
    (set, get) => ({
      recentQueries: [],
      addRecentQuery: (q) => {
        const trimmed = q.trim();
        if (trimmed.length < 2) return;
        const next = [trimmed, ...get().recentQueries.filter((x) => x !== trimmed)].slice(0, 10);
        set({ recentQueries: next });
      },
      clearRecent: () => set({ recentQueries: [] }),
    }),
    { name: "eop-search" },
  ),
);
