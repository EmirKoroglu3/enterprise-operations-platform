import { create } from "zustand";

type DocumentsStore = {
  autoRefresh: boolean;
  refreshIntervalMs: number;
  currentFolderId?: string;
  searchKeywords: string;
  setCurrentFolderId: (id?: string) => void;
  setSearchKeywords: (keywords: string) => void;
  toggleAutoRefresh: () => void;
};

export const useDocumentsStore = create<DocumentsStore>((set) => ({
  autoRefresh: true,
  refreshIntervalMs: 60_000,
  currentFolderId: undefined,
  searchKeywords: "",
  setCurrentFolderId: (id) => set({ currentFolderId: id }),
  setSearchKeywords: (searchKeywords) => set({ searchKeywords }),
  toggleAutoRefresh: () => set((s) => ({ autoRefresh: !s.autoRefresh })),
}));
