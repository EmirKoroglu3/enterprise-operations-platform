"use client";

import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";

import * as api from "@/lib/api/notifications";
import { useNotificationsStore } from "@/stores/notifications-store";

import type { NotificationInboxSearchFilter, UpdateNotificationPreferenceRequest } from "@/types/notifications";

export const notificationKeys = {
  all: ["notifications"] as const,
  dashboard: () => [...notificationKeys.all, "dashboard"] as const,
  inbox: (params: Record<string, unknown>) => [...notificationKeys.all, "inbox", params] as const,
  unreadCount: () => [...notificationKeys.all, "unread-count"] as const,
  preferences: () => [...notificationKeys.all, "preferences"] as const,
  templates: () => [...notificationKeys.all, "templates"] as const,
};

function useRefreshInterval() {
  const autoRefresh = useNotificationsStore((s) => s.autoRefresh);
  const refreshIntervalMs = useNotificationsStore((s) => s.refreshIntervalMs);
  return autoRefresh ? refreshIntervalMs : false;
}

export function useNotificationDashboard() {
  return useQuery({
    queryKey: notificationKeys.dashboard(),
    queryFn: api.getNotificationDashboard,
    refetchInterval: useRefreshInterval(),
  });
}

export function useNotificationInbox(params: {
  pageNumber: number;
  pageSize: number;
  filter?: NotificationInboxSearchFilter;
}) {
  const p = { pageNumber: params.pageNumber, pageSize: params.pageSize, filter: params.filter };
  return useQuery({
    queryKey: notificationKeys.inbox(p),
    queryFn: () => api.searchNotificationInbox(p),
    refetchInterval: useRefreshInterval(),
  });
}

export function useNotificationUnreadCount() {
  return useQuery({
    queryKey: notificationKeys.unreadCount(),
    queryFn: api.getNotificationUnreadCount,
    refetchInterval: useRefreshInterval(),
  });
}

export function useNotificationPreferences() {
  return useQuery({
    queryKey: notificationKeys.preferences(),
    queryFn: api.getMyNotificationPreferences,
  });
}

export function useNotificationTemplates() {
  return useQuery({
    queryKey: notificationKeys.templates(),
    queryFn: api.getNotificationTemplates,
  });
}

export function useNotificationMutations() {
  const qc = useQueryClient();
  const invalidateAll = () => qc.invalidateQueries({ queryKey: notificationKeys.all });

  return {
    markRead: useMutation({
      mutationFn: api.markNotificationRead,
      onSuccess: invalidateAll,
    }),
    markUnread: useMutation({
      mutationFn: api.markNotificationUnread,
      onSuccess: invalidateAll,
    }),
    archive: useMutation({
      mutationFn: api.archiveNotification,
      onSuccess: invalidateAll,
    }),
    snooze: useMutation({
      mutationFn: ({ id, until }: { id: string; until: string }) =>
        api.snoozeNotification(id, until),
      onSuccess: invalidateAll,
    }),
    pin: useMutation({
      mutationFn: api.pinNotification,
      onSuccess: invalidateAll,
    }),
    unpin: useMutation({
      mutationFn: api.unpinNotification,
      onSuccess: invalidateAll,
    }),
    delete: useMutation({
      mutationFn: api.deleteNotificationInboxItem,
      onSuccess: invalidateAll,
    }),
    updatePreferences: useMutation({
      mutationFn: (body: UpdateNotificationPreferenceRequest) =>
        api.updateMyNotificationPreferences(body),
      onSuccess: () => qc.invalidateQueries({ queryKey: notificationKeys.preferences() }),
    }),
  };
}
