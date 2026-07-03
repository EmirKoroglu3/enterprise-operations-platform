import { apiClient } from "@/lib/api/client";
import type {
  CalendarViewMode,
  PaginatedList,
  SlaEscalationLevel,
  TaskBoard,
  TaskCalendarEvent,
  TaskCategory,
  TaskDashboard,
  TaskDetail,
  TaskKanbanColumn,
  TaskListItem,
  TaskSearchFilter,
  TaskSlaPolicy,
  TaskTag,
  TaskTemplate,
  TaskType,
  WorkTaskAssigneeRole,
  WorkTaskPriority,
  WorkTaskSource,
  WorkTaskStatus,
} from "@/types/tasks";

function appendFilterParams(q: URLSearchParams, filter?: TaskSearchFilter) {
  if (!filter) return;
  if (filter.status != null) q.set("status", String(filter.status));
  if (filter.priority != null) q.set("priority", String(filter.priority));
  if (filter.source != null) q.set("source", String(filter.source));
  if (filter.responsibleUserId) q.set("responsibleUserId", filter.responsibleUserId);
  if (filter.responsibleDepartmentId) q.set("responsibleDepartmentId", filter.responsibleDepartmentId);
  if (filter.responsibleTeamId) q.set("responsibleTeamId", filter.responsibleTeamId);
  if (filter.typeId) q.set("typeId", filter.typeId);
  if (filter.categoryId) q.set("categoryId", filter.categoryId);
  if (filter.parentTaskId) q.set("parentTaskId", filter.parentTaskId);
  if (filter.meetingId) q.set("meetingId", filter.meetingId);
  if (filter.decisionId) q.set("decisionId", filter.decisionId);
  if (filter.kanbanColumnId) q.set("kanbanColumnId", filter.kanbanColumnId);
  if (filter.isOverdue != null) q.set("isOverdue", String(filter.isOverdue));
  if (filter.escalationLevel != null) q.set("escalationLevel", String(filter.escalationLevel));
  if (filter.dueFrom) q.set("dueFrom", filter.dueFrom);
  if (filter.dueTo) q.set("dueTo", filter.dueTo);
  if (filter.from) q.set("from", filter.from);
  if (filter.to) q.set("to", filter.to);
  if (filter.keywords) q.set("keywords", filter.keywords);
}

export async function searchTasks(params: {
  pageNumber?: number;
  pageSize?: number;
  filter?: TaskSearchFilter;
}): Promise<PaginatedList<TaskListItem>> {
  const q = new URLSearchParams();
  if (params.pageNumber) q.set("pageNumber", String(params.pageNumber));
  if (params.pageSize) q.set("pageSize", String(params.pageSize));
  appendFilterParams(q, params.filter);
  return apiClient(`/api/tasks?${q.toString()}`);
}

export async function getTask(id: string): Promise<TaskDetail> {
  return apiClient(`/api/tasks/${id}`);
}

export async function createTask(payload: {
  title: string;
  priority?: WorkTaskPriority;
  source?: WorkTaskSource;
  responsibleUserId?: string;
  responsibleDepartmentId?: string;
  responsibleTeamId?: string;
  parentTaskId?: string;
  typeId?: string;
  categoryId?: string;
  templateId?: string;
  relatedMeetingId?: string;
  relatedAgendaItemId?: string;
  relatedMinutesSectionId?: string;
  relatedDiscussionItemId?: string;
  relatedDecisionId?: string;
  description?: string;
  startDate?: string;
  dueDate?: string;
  tagIds?: string[];
}): Promise<string> {
  return apiClient("/api/tasks", {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export async function updateTask(
  id: string,
  payload: {
    title: string;
    description?: string | null;
    priority: WorkTaskPriority;
    typeId?: string | null;
    categoryId?: string | null;
    responsibleUserId?: string | null;
    responsibleDepartmentId?: string | null;
    responsibleTeamId?: string | null;
    startDate?: string | null;
    dueDate?: string | null;
    plannedHours?: number | null;
    estimatedHours?: number | null;
    actualHours?: number | null;
    remainingHours?: number | null;
    progressPercent: number;
  },
): Promise<void> {
  return apiClient(`/api/tasks/${id}`, {
    method: "PUT",
    body: JSON.stringify(payload),
  });
}

export async function deleteTask(id: string): Promise<void> {
  return apiClient(`/api/tasks/${id}`, { method: "DELETE" });
}

export async function setTaskStatus(id: string, status: WorkTaskStatus): Promise<void> {
  return apiClient(`/api/tasks/${id}/status`, {
    method: "POST",
    body: JSON.stringify({ status }),
  });
}

export async function cancelTask(id: string, reason: string): Promise<void> {
  return apiClient(`/api/tasks/${id}/cancel`, {
    method: "POST",
    body: JSON.stringify({ reason }),
  });
}

export async function assignTaskUser(
  id: string,
  payload: { userId: string; role: WorkTaskAssigneeRole },
): Promise<void> {
  return apiClient(`/api/tasks/${id}/assign`, {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export async function unassignTaskUser(
  id: string,
  userId: string,
  role: WorkTaskAssigneeRole,
): Promise<void> {
  const q = new URLSearchParams({ role: String(role) });
  return apiClient(`/api/tasks/${id}/assign/${userId}?${q.toString()}`, {
    method: "DELETE",
  });
}

export async function addTaskComment(
  id: string,
  payload: { content: string; mentionedUserId?: string },
): Promise<void> {
  return apiClient(`/api/tasks/${id}/comments`, {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export async function moveTaskKanban(
  id: string,
  payload: { columnId?: string | null; orderIndex: number },
): Promise<void> {
  return apiClient(`/api/tasks/${id}/kanban/move`, {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export async function getMyTasks(params: {
  pageNumber?: number;
  pageSize?: number;
  status?: WorkTaskStatus;
  keywords?: string;
}): Promise<PaginatedList<TaskListItem>> {
  const q = new URLSearchParams();
  if (params.pageNumber) q.set("pageNumber", String(params.pageNumber));
  if (params.pageSize) q.set("pageSize", String(params.pageSize));
  if (params.status != null) q.set("status", String(params.status));
  if (params.keywords) q.set("keywords", params.keywords);
  return apiClient(`/api/tasks/views/my?${q.toString()}`);
}

export async function getDepartmentTasks(
  departmentId: string,
  params: {
    pageNumber?: number;
    pageSize?: number;
    status?: WorkTaskStatus;
    keywords?: string;
  },
): Promise<PaginatedList<TaskListItem>> {
  const q = new URLSearchParams();
  if (params.pageNumber) q.set("pageNumber", String(params.pageNumber));
  if (params.pageSize) q.set("pageSize", String(params.pageSize));
  if (params.status != null) q.set("status", String(params.status));
  if (params.keywords) q.set("keywords", params.keywords);
  return apiClient(`/api/tasks/views/department/${departmentId}?${q.toString()}`);
}

export async function getOverdueTasks(params: {
  pageNumber?: number;
  pageSize?: number;
}): Promise<PaginatedList<TaskListItem>> {
  const q = new URLSearchParams();
  if (params.pageNumber) q.set("pageNumber", String(params.pageNumber));
  if (params.pageSize) q.set("pageSize", String(params.pageSize));
  return apiClient(`/api/tasks/views/overdue?${q.toString()}`);
}

export async function getUpcomingTasks(params: {
  pageNumber?: number;
  pageSize?: number;
}): Promise<PaginatedList<TaskListItem>> {
  const q = new URLSearchParams();
  if (params.pageNumber) q.set("pageNumber", String(params.pageNumber));
  if (params.pageSize) q.set("pageSize", String(params.pageSize));
  return apiClient(`/api/tasks/views/upcoming?${q.toString()}`);
}

export async function getTaskBoard(params?: {
  swimlaneKey?: string;
  departmentId?: string;
  priority?: WorkTaskPriority;
}): Promise<TaskBoard> {
  const q = new URLSearchParams();
  if (params?.swimlaneKey) q.set("swimlaneKey", params.swimlaneKey);
  if (params?.departmentId) q.set("departmentId", params.departmentId);
  if (params?.priority != null) q.set("priority", String(params.priority));
  const qs = q.toString();
  return apiClient(`/api/tasks/board${qs ? `?${qs}` : ""}`);
}

export async function getTaskCalendar(params: {
  view?: CalendarViewMode;
  referenceDate?: string;
  responsibleUserId?: string;
  departmentId?: string;
  teamId?: string;
}): Promise<TaskCalendarEvent[]> {
  const q = new URLSearchParams();
  if (params.view != null) q.set("view", String(params.view));
  if (params.referenceDate) q.set("referenceDate", params.referenceDate);
  if (params.responsibleUserId) q.set("responsibleUserId", params.responsibleUserId);
  if (params.departmentId) q.set("departmentId", params.departmentId);
  if (params.teamId) q.set("teamId", params.teamId);
  return apiClient(`/api/tasks/calendar?${q.toString()}`);
}

export async function getTaskDashboard(): Promise<TaskDashboard> {
  return apiClient("/api/tasks/dashboard");
}

export async function getTaskTypes(): Promise<TaskType[]> {
  return apiClient("/api/tasks/catalog/types");
}

export async function getTaskCategories(): Promise<TaskCategory[]> {
  return apiClient("/api/tasks/catalog/categories");
}

export async function getTaskTags(): Promise<TaskTag[]> {
  return apiClient("/api/tasks/catalog/tags");
}

export async function getTaskTemplates(): Promise<TaskTemplate[]> {
  return apiClient("/api/tasks/catalog/templates");
}

export async function getTaskSlaPolicies(): Promise<TaskSlaPolicy[]> {
  return apiClient("/api/tasks/catalog/sla-policies");
}

export async function getTaskKanbanColumns(): Promise<TaskKanbanColumn[]> {
  return apiClient("/api/tasks/catalog/kanban-columns");
}

export type { TaskSearchFilter, SlaEscalationLevel };
