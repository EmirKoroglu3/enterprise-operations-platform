"use client";

import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";

import * as api from "@/lib/api/tasks";
import type {
  CalendarViewMode,
  TaskSearchFilter,
  WorkTaskAssigneeRole,
  WorkTaskPriority,
  WorkTaskSource,
  WorkTaskStatus,
} from "@/types/tasks";

export const taskKeys = {
  all: ["tasks"] as const,
  search: (params: Record<string, unknown>) => [...taskKeys.all, "search", params] as const,
  detail: (id: string) => [...taskKeys.all, "detail", id] as const,
  my: (params: Record<string, unknown>) => [...taskKeys.all, "my", params] as const,
  department: (departmentId: string, params: Record<string, unknown>) =>
    [...taskKeys.all, "department", departmentId, params] as const,
  overdue: (params: Record<string, unknown>) => [...taskKeys.all, "overdue", params] as const,
  upcoming: (params: Record<string, unknown>) => [...taskKeys.all, "upcoming", params] as const,
  board: (params: Record<string, unknown>) => [...taskKeys.all, "board", params] as const,
  calendar: (params: Record<string, unknown>) => [...taskKeys.all, "calendar", params] as const,
  dashboard: () => [...taskKeys.all, "dashboard"] as const,
  catalog: {
    types: () => [...taskKeys.all, "catalog", "types"] as const,
    categories: () => [...taskKeys.all, "catalog", "categories"] as const,
    tags: () => [...taskKeys.all, "catalog", "tags"] as const,
    templates: () => [...taskKeys.all, "catalog", "templates"] as const,
    slaPolicies: () => [...taskKeys.all, "catalog", "sla-policies"] as const,
    kanbanColumns: () => [...taskKeys.all, "catalog", "kanban-columns"] as const,
  },
};

export function useTasksSearch(params: {
  pageNumber: number;
  pageSize: number;
  filter?: TaskSearchFilter;
}) {
  const p = {
    pageNumber: params.pageNumber,
    pageSize: params.pageSize,
    filter: params.filter,
  };
  return useQuery({
    queryKey: taskKeys.search(p),
    queryFn: () => api.searchTasks(p),
  });
}

export function useTask(id: string) {
  return useQuery({
    queryKey: taskKeys.detail(id),
    queryFn: () => api.getTask(id),
    enabled: Boolean(id),
  });
}

export function useMyTasks(params: {
  pageNumber: number;
  pageSize: number;
  status?: WorkTaskStatus;
  keywords?: string;
}) {
  return useQuery({
    queryKey: taskKeys.my(params),
    queryFn: () => api.getMyTasks(params),
  });
}

export function useDepartmentTasks(
  departmentId: string,
  params: {
    pageNumber: number;
    pageSize: number;
    status?: WorkTaskStatus;
    keywords?: string;
  },
) {
  return useQuery({
    queryKey: taskKeys.department(departmentId, params),
    queryFn: () => api.getDepartmentTasks(departmentId, params),
    enabled: Boolean(departmentId),
  });
}

export function useTaskBoard(params?: {
  swimlaneKey?: string;
  departmentId?: string;
  priority?: WorkTaskPriority;
}) {
  return useQuery({
    queryKey: taskKeys.board(params ?? {}),
    queryFn: () => api.getTaskBoard(params),
  });
}

export function useTaskCalendar(params: {
  view: CalendarViewMode;
  referenceDate: string;
  responsibleUserId?: string;
  departmentId?: string;
  teamId?: string;
}) {
  return useQuery({
    queryKey: taskKeys.calendar(params),
    queryFn: () => api.getTaskCalendar(params),
  });
}

export function useTaskDashboard() {
  return useQuery({
    queryKey: taskKeys.dashboard(),
    queryFn: api.getTaskDashboard,
  });
}

export function useTaskCatalog() {
  const types = useQuery({
    queryKey: taskKeys.catalog.types(),
    queryFn: api.getTaskTypes,
  });
  const categories = useQuery({
    queryKey: taskKeys.catalog.categories(),
    queryFn: api.getTaskCategories,
  });
  const tags = useQuery({
    queryKey: taskKeys.catalog.tags(),
    queryFn: api.getTaskTags,
  });
  const templates = useQuery({
    queryKey: taskKeys.catalog.templates(),
    queryFn: api.getTaskTemplates,
  });
  const kanbanColumns = useQuery({
    queryKey: taskKeys.catalog.kanbanColumns(),
    queryFn: api.getTaskKanbanColumns,
  });

  return { types, categories, tags, templates, kanbanColumns };
}

export function useTaskMutations() {
  const qc = useQueryClient();

  const invalidateAll = () => qc.invalidateQueries({ queryKey: taskKeys.all });

  return {
    create: useMutation({
      mutationFn: api.createTask,
      onSuccess: invalidateAll,
    }),
    update: useMutation({
      mutationFn: ({ id, payload }: { id: string; payload: Parameters<typeof api.updateTask>[1] }) =>
        api.updateTask(id, payload),
      onSuccess: (_data, vars) => {
        qc.invalidateQueries({ queryKey: taskKeys.detail(vars.id) });
        invalidateAll();
      },
    }),
    remove: useMutation({
      mutationFn: api.deleteTask,
      onSuccess: invalidateAll,
    }),
    setStatus: useMutation({
      mutationFn: ({ id, status }: { id: string; status: WorkTaskStatus }) =>
        api.setTaskStatus(id, status),
      onSuccess: (_data, vars) => {
        qc.invalidateQueries({ queryKey: taskKeys.detail(vars.id) });
        invalidateAll();
      },
    }),
    cancel: useMutation({
      mutationFn: ({ id, reason }: { id: string; reason: string }) => api.cancelTask(id, reason),
      onSuccess: (_data, vars) => {
        qc.invalidateQueries({ queryKey: taskKeys.detail(vars.id) });
        invalidateAll();
      },
    }),
    assign: useMutation({
      mutationFn: ({
        id,
        userId,
        role,
      }: {
        id: string;
        userId: string;
        role: WorkTaskAssigneeRole;
      }) => api.assignTaskUser(id, { userId, role }),
      onSuccess: (_data, vars) => {
        qc.invalidateQueries({ queryKey: taskKeys.detail(vars.id) });
        invalidateAll();
      },
    }),
    addComment: useMutation({
      mutationFn: ({
        id,
        content,
        mentionedUserId,
      }: {
        id: string;
        content: string;
        mentionedUserId?: string;
      }) => api.addTaskComment(id, { content, mentionedUserId }),
      onSuccess: (_data, vars) => {
        qc.invalidateQueries({ queryKey: taskKeys.detail(vars.id) });
      },
    }),
    moveKanban: useMutation({
      mutationFn: ({
        id,
        columnId,
        orderIndex,
      }: {
        id: string;
        columnId?: string | null;
        orderIndex: number;
      }) => api.moveTaskKanban(id, { columnId, orderIndex }),
      onSuccess: invalidateAll,
    }),
  };
}

export type { WorkTaskStatus, WorkTaskPriority, WorkTaskSource, CalendarViewMode };
