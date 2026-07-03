import { apiClient } from "@/lib/api/client";

import type {
  NotificationDashboard,
  NotificationInboxItem,
  NotificationInboxSearchFilter,
  NotificationTemplateDetail,
  NotificationTemplateListItem,
  NotificationUserPreference,
  PaginatedList,
  UpdateNotificationPreferenceRequest,
} from "@/types/notifications";

function appendInboxFilter(q: URLSearchParams, filter?: NotificationInboxSearchFilter) {
  if (!filter) return;
  if (filter.inboxState != null) q.set("inboxState", String(filter.inboxState));
  if (filter.isPinned != null) q.set("isPinned", String(filter.isPinned));
  if (filter.priority != null) q.set("priority", String(filter.priority));
  if (filter.sourceModule != null) q.set("sourceModule", String(filter.sourceModule));
  if (filter.includeSnoozed) q.set("includeSnoozed", "true");
  if (filter.keywords) q.set("keywords", filter.keywords);
}

export async function getNotificationDashboard(): Promise<NotificationDashboard> {
  return apiClient("/api/notifications/dashboard");
}

export async function searchNotificationInbox(params: {
  pageNumber?: number;
  pageSize?: number;
  filter?: NotificationInboxSearchFilter;
}): Promise<PaginatedList<NotificationInboxItem>> {
  const q = new URLSearchParams();
  if (params.pageNumber) q.set("pageNumber", String(params.pageNumber));
  if (params.pageSize) q.set("pageSize", String(params.pageSize));
  appendInboxFilter(q, params.filter);
  return apiClient(`/api/notifications/inbox?${q.toString()}`);
}

export async function getNotificationUnreadCount(): Promise<number> {
  return apiClient("/api/notifications/inbox/unread-count");
}

export async function markNotificationRead(id: string): Promise<void> {
  return apiClient(`/api/notifications/inbox/${id}/read`, { method: "POST" });
}

export async function markNotificationUnread(id: string): Promise<void> {
  return apiClient(`/api/notifications/inbox/${id}/unread`, { method: "POST" });
}

export async function archiveNotification(id: string): Promise<void> {
  return apiClient(`/api/notifications/inbox/${id}/archive`, { method: "POST" });
}

export async function snoozeNotification(id: string, snoozedUntil: string): Promise<void> {
  return apiClient(`/api/notifications/inbox/${id}/snooze`, {
    method: "POST",
    body: JSON.stringify({ snoozedUntil }),
  });
}

export async function pinNotification(id: string): Promise<void> {
  return apiClient(`/api/notifications/inbox/${id}/pin`, { method: "POST" });
}

export async function unpinNotification(id: string): Promise<void> {
  return apiClient(`/api/notifications/inbox/${id}/unpin`, { method: "POST" });
}

export async function deleteNotificationInboxItem(id: string): Promise<void> {
  return apiClient(`/api/notifications/inbox/${id}`, { method: "DELETE" });
}

export async function getMyNotificationPreferences(): Promise<NotificationUserPreference> {
  return apiClient("/api/notifications/preferences/me");
}

export async function updateMyNotificationPreferences(
  body: UpdateNotificationPreferenceRequest,
): Promise<void> {
  return apiClient("/api/notifications/preferences/me", {
    method: "PUT",
    body: JSON.stringify(body),
  });
}

export async function getNotificationTemplates(): Promise<NotificationTemplateListItem[]> {
  return apiClient("/api/notifications/templates");
}

export async function getNotificationTemplate(id: string): Promise<NotificationTemplateDetail> {
  return apiClient(`/api/notifications/templates/${id}`);
}

export type { NotificationInboxSearchFilter };
