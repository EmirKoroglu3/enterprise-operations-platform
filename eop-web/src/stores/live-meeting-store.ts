import { create } from "zustand";

import type { MeetingSessionStatus } from "@/types/agenda-minutes";

type LiveMeetingState = {
  activeSectionId: string | null;
  isAutoSaving: boolean;
  lastAutoSavedAt: string | null;
  setActiveSectionId: (id: string | null) => void;
  setAutoSaving: (saving: boolean) => void;
  setLastAutoSavedAt: (at: string) => void;
  sessionStatus: MeetingSessionStatus | null;
  setSessionStatus: (status: MeetingSessionStatus | null) => void;
};

export const useLiveMeetingStore = create<LiveMeetingState>((set) => ({
  activeSectionId: null,
  isAutoSaving: false,
  lastAutoSavedAt: null,
  sessionStatus: null,
  setActiveSectionId: (id) => set({ activeSectionId: id }),
  setAutoSaving: (isAutoSaving) => set({ isAutoSaving }),
  setLastAutoSavedAt: (lastAutoSavedAt) => set({ lastAutoSavedAt }),
  setSessionStatus: (sessionStatus) => set({ sessionStatus }),
}));
