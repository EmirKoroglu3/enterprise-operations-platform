import { create } from "zustand";

import { NotificationInboxState } from "@/types/notifications";

type NotificationsStore = {
  autoRefresh: boolean;
  refreshIntervalMs: number;
  inboxFilter: {
    inboxState?: NotificationInboxState;
    keywords: string;
    includeSnoozed: boolean;
  };
  toggleAutoRefresh: () => void;
  setInboxFilter: (partial: Partial<NotificationsStore["inboxFilter"]>) => void;
};

export const useNotificationsStore = create<NotificationsStore>((set) => ({
  autoRefresh: true,
  refreshIntervalMs: 30_000,
  inboxFilter: {
    keywords: "",
    includeSnoozed: false,
  },
  toggleAutoRefresh: () => set((s) => ({ autoRefresh: !s.autoRefresh })),
  setInboxFilter: (partial) =>
    set((s) => ({ inboxFilter: { ...s.inboxFilter, ...partial } })),
}));
