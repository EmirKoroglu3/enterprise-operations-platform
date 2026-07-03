import type { SearchEntityType, SearchResultItem } from "@/types/search";

const ENTITY_ROUTES: Partial<Record<SearchEntityType, (id: string) => string>> = {
  Meeting: (id) => `/meetings/${id}`,
  AgendaItem: (id) => `/meetings/${id}/agenda`,
  MeetingMinutes: (id) => `/meetings/${id}/minutes`,
  Discussion: (id) => `/meetings/${id}/discussions`,
  Decision: (id) => `/decisions/${id}`,
  Task: (id) => `/tasks/${id}`,
  Workflow: (id) => `/workflows/${id}`,
  Notification: () => `/notifications/inbox`,
  Document: (id) => `/documents/${id}`,
  User: () => `/admin`,
  Department: () => `/dashboard/departments`,
  Company: () => "/admin",
  Branch: () => "/admin",
  Team: () => "/admin",
  AuditLog: () => "/admin",
  Microsoft365: () => `/microsoft`,
};

export function resolveSearchResultHref(item: SearchResultItem): string | null {
  if (item.urlPath && item.urlPath !== "#") {
    return item.urlPath;
  }

  const builder = ENTITY_ROUTES[item.entityType];
  if (!builder) {
    return null;
  }

  return builder(item.entityId);
}
