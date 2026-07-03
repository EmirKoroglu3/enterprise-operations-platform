import { apiClient } from "@/lib/api/client";

import {
  BackgroundJobPriority,
  BackgroundJobRetryBackoffType,
} from "@/types/background-jobs";

import type {
  BackgroundJobDashboard,
  BackgroundJobDetail,
  BackgroundJobExecutionHistoryItem,
  BackgroundJobListItem,
  BackgroundJobRetryQueueItem,
  BackgroundJobSchedulerDashboard,
  BackgroundJobSchedulerItem,
  BackgroundJobSearchFilter,
  PaginatedList,
} from "@/types/background-jobs";

type ApiExecutionListItem = {
  id: string;
  jobDefinitionId?: string | null;
  handlerKey: string;
  state: number;
  scheduleType: number;
  sourceType: number;
  attemptCount: number;
  maxAttempts: number;
  correlationId?: string | null;
  externalJobId?: string | null;
  lastErrorMessage?: string | null;
  scheduledAt?: string | null;
  nextRetryAt?: string | null;
  startedAt?: string | null;
  completedAt?: string | null;
  createdAt: string;
};

type ApiExecutionDetail = ApiExecutionListItem & {
  payloadJson?: string | null;
  retryPolicyId?: string | null;
  lastErrorDetailsJson?: string | null;
  attempts: ApiAttempt[];
  updatedAt?: string | null;
};

type ApiAttempt = {
  attemptNumber: number;
  state: number;
  errorMessage?: string | null;
  startedAt: string;
  completedAt?: string | null;
  duration?: string | null;
};

type ApiPaginated<T> = PaginatedList<T>;

type ApiDashboard = {
  active: { totalCount: number; recentItems: ApiExecutionListItem[] };
  failed: { totalCount: number; last24HoursCount: number; recentItems: ApiExecutionListItem[] };
  pending: { totalCount: number; overdueCount: number; upcomingItems: ApiExecutionListItem[] };
  workflowDelays: { totalCount: number; items: unknown[] };
  slaViolations: { totalCount: number; items: unknown[] };
  byState: { state: number; count: number }[];
  byScheduleType: { scheduleType: number; count: number }[];
  bySource: { sourceType: number; count: number }[];
};

type ApiSchedulerDashboard = {
  totalScheduled: number;
  enabledCount: number;
  disabledCount: number;
  recurringCount: number;
  cronCount: number;
  delayedCount: number;
  items: ApiSchedulerItem[];
};

type ApiSchedulerItem = {
  id: string;
  recurringJobId: string;
  definitionKey: string;
  handlerKey: string;
  displayName?: string | null;
  scheduleType: number;
  cronExpression?: string | null;
  intervalSeconds?: number | null;
  nextExecutionAt?: string | null;
  lastExecutionAt?: string | null;
  isEnabled: boolean;
  priority: number;
};

function mapExecution(item: ApiExecutionListItem): BackgroundJobListItem {
  return {
    id: item.id,
    definitionKey: item.handlerKey,
    handlerKey: item.handlerKey,
    displayName: item.handlerKey,
    state: item.state,
    scheduleType: item.scheduleType,
    sourceType: item.sourceType,
    priority: BackgroundJobPriority.Normal,
    hangfireJobId: item.externalJobId,
    correlationId: item.correlationId,
    retryCount: item.attemptCount,
    maxRetries: item.maxAttempts,
    scheduledAt: item.scheduledAt,
    startedAt: item.startedAt,
    endedAt: item.completedAt,
    lastError: item.lastErrorMessage,
    createdAt: item.createdAt,
  };
}

function mapExecutionDetail(item: ApiExecutionDetail): BackgroundJobDetail {
  return {
    ...mapExecution(item),
    payloadJson: item.payloadJson,
    definitionId: item.jobDefinitionId,
    retryPolicyId: item.retryPolicyId,
    nextRetryAt: item.nextRetryAt,
    updatedAt: item.updatedAt,
  };
}

function mapPaginatedExecutions(
  data: ApiPaginated<ApiExecutionListItem>,
): PaginatedList<BackgroundJobListItem> {
  return {
    ...data,
    items: data.items.map(mapExecution),
  };
}

function mapDashboard(data: ApiDashboard): BackgroundJobDashboard {
  const recentExecutions = [
    ...data.active.recentItems,
    ...data.failed.recentItems,
  ]
    .map(mapExecution)
    .sort((a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime())
    .slice(0, 10);

  const upcomingScheduled: BackgroundJobSchedulerItem[] = data.pending.upcomingItems.map((item) => ({
    id: item.id,
    recurringJobId: item.externalJobId ?? item.id,
    definitionKey: item.handlerKey,
    handlerKey: item.handlerKey,
    displayName: item.handlerKey,
    scheduleType: item.scheduleType,
    cronExpression: null,
    intervalSeconds: null,
    nextExecutionAt: item.scheduledAt ?? item.nextRetryAt,
    lastExecutionAt: item.startedAt,
    isEnabled: true,
    priority: BackgroundJobPriority.Normal,
  }));

  return {
    activeJobs: data.active.totalCount,
    failedJobs: data.failed.totalCount,
    pendingJobs: data.pending.totalCount,
    workflowDelays: data.workflowDelays.totalCount,
    slaViolations: data.slaViolations.totalCount,
    byState: data.byState.map((x) => ({ state: x.state, count: x.count })),
    byScheduleType: data.byScheduleType.map((x) => ({
      scheduleType: x.scheduleType,
      count: x.count,
    })),
    bySource: data.bySource.map((x) => ({ sourceType: x.sourceType, count: x.count })),
    recentExecutions,
    upcomingScheduled,
  };
}

function mapSchedulerDashboard(data: ApiSchedulerDashboard): BackgroundJobSchedulerDashboard {
  return {
    totalScheduled: data.totalScheduled,
    enabledCount: data.enabledCount,
    disabledCount: data.disabledCount,
    recurringCount: data.recurringCount,
    cronCount: data.cronCount,
    delayedCount: data.delayedCount,
    items: data.items.map((item) => ({
      id: item.id,
      recurringJobId: item.recurringJobId,
      definitionKey: item.definitionKey,
      handlerKey: item.handlerKey,
      displayName: item.displayName,
      scheduleType: item.scheduleType,
      cronExpression: item.cronExpression,
      intervalSeconds: item.intervalSeconds,
      nextExecutionAt: item.nextExecutionAt,
      lastExecutionAt: item.lastExecutionAt,
      isEnabled: item.isEnabled,
      priority: item.priority,
    })),
  };
}

function mapRetryQueueItem(item: ApiExecutionListItem): BackgroundJobRetryQueueItem {
  return {
    id: item.id,
    executionId: item.id,
    definitionKey: item.handlerKey,
    handlerKey: item.handlerKey,
    displayName: item.handlerKey,
    retryCount: item.attemptCount,
    maxRetries: item.maxAttempts,
    nextRetryAt: item.nextRetryAt ?? item.scheduledAt ?? item.createdAt,
    lastError: item.lastErrorMessage,
    backoffType: BackgroundJobRetryBackoffType.Exponential,
    priority: BackgroundJobPriority.Normal,
  };
}

function parseDurationMs(duration?: string | null): number | null {
  if (!duration) return null;
  const match = /^(\d+)(?:\.(\d+))?$/.exec(duration);
  if (!match) return null;
  const seconds = Number(match[1]);
  const fraction = match[2] ? Number(`0.${match[2]}`) : 0;
  return Math.round((seconds + fraction) * 1000);
}

function mapAttempts(
  executionId: string,
  attempts: ApiAttempt[],
): BackgroundJobExecutionHistoryItem[] {
  return attempts.map((attempt) => ({
    id: `${executionId}-${attempt.attemptNumber}`,
    executionId,
    state: attempt.state,
    message: attempt.errorMessage ?? `Deneme ${attempt.attemptNumber}`,
    occurredAt: attempt.completedAt ?? attempt.startedAt,
    durationMs: parseDurationMs(attempt.duration),
    errorMessage: attempt.errorMessage,
  }));
}

function appendFilterParams(q: URLSearchParams, filter?: BackgroundJobSearchFilter) {
  if (!filter) return;
  if (filter.state != null) q.set("state", String(filter.state));
  if (filter.scheduleType != null) q.set("scheduleType", String(filter.scheduleType));
  if (filter.sourceType != null) q.set("sourceType", String(filter.sourceType));
  if (filter.handlerKey) q.set("handlerKey", filter.handlerKey);
  if (filter.definitionKey) q.set("handlerKey", filter.definitionKey);
  if (filter.from) q.set("from", filter.from);
  if (filter.to) q.set("to", filter.to);
  if (filter.keywords) q.set("keywords", filter.keywords);
}

export async function searchBackgroundJobs(params: {
  pageNumber?: number;
  pageSize?: number;
  filter?: BackgroundJobSearchFilter;
}): Promise<PaginatedList<BackgroundJobListItem>> {
  const q = new URLSearchParams();
  if (params.pageNumber) q.set("pageNumber", String(params.pageNumber));
  if (params.pageSize) q.set("pageSize", String(params.pageSize));
  appendFilterParams(q, params.filter);
  const data = await apiClient<ApiPaginated<ApiExecutionListItem>>(
    `/api/background-jobs?${q.toString()}`,
  );
  return mapPaginatedExecutions(data);
}

export async function getBackgroundJob(id: string): Promise<BackgroundJobDetail> {
  const data = await apiClient<ApiExecutionDetail>(`/api/background-jobs/${id}`);
  return mapExecutionDetail(data);
}

export async function getBackgroundJobHistory(
  id: string,
): Promise<BackgroundJobExecutionHistoryItem[]> {
  const data = await apiClient<ApiAttempt[]>(`/api/background-jobs/${id}/history`);
  return mapAttempts(id, data);
}

export async function getBackgroundJobDashboard(): Promise<BackgroundJobDashboard> {
  const data = await apiClient<ApiDashboard>("/api/background-jobs/dashboard");
  return mapDashboard(data);
}

export async function getBackgroundJobSchedulerDashboard(): Promise<BackgroundJobSchedulerDashboard> {
  const data = await apiClient<ApiSchedulerDashboard>("/api/background-jobs/scheduler");
  return mapSchedulerDashboard(data);
}

export async function getFailedBackgroundJobs(params: {
  pageNumber?: number;
  pageSize?: number;
  keywords?: string;
}): Promise<PaginatedList<BackgroundJobListItem>> {
  const q = new URLSearchParams();
  if (params.pageNumber) q.set("pageNumber", String(params.pageNumber));
  if (params.pageSize) q.set("pageSize", String(params.pageSize));
  if (params.keywords) q.set("keywords", params.keywords);
  const data = await apiClient<ApiPaginated<ApiExecutionListItem>>(
    `/api/background-jobs/monitoring/failed?${q.toString()}`,
  );
  return mapPaginatedExecutions(data);
}

export async function getBackgroundJobRetryQueue(params: {
  pageNumber?: number;
  pageSize?: number;
}): Promise<PaginatedList<BackgroundJobRetryQueueItem>> {
  const q = new URLSearchParams();
  if (params.pageNumber) q.set("pageNumber", String(params.pageNumber));
  if (params.pageSize) q.set("pageSize", String(params.pageSize));
  const data = await apiClient<ApiPaginated<ApiExecutionListItem>>(
    `/api/background-jobs/monitoring/retry-queue?${q.toString()}`,
  );
  return {
    ...data,
    items: data.items.map(mapRetryQueueItem),
  };
}

export async function getRunningBackgroundJobs(params: {
  pageNumber?: number;
  pageSize?: number;
}): Promise<PaginatedList<BackgroundJobListItem>> {
  const q = new URLSearchParams();
  if (params.pageNumber) q.set("pageNumber", String(params.pageNumber));
  if (params.pageSize) q.set("pageSize", String(params.pageSize));
  const data = await apiClient<ApiPaginated<ApiExecutionListItem>>(
    `/api/background-jobs/monitoring/running?${q.toString()}`,
  );
  return mapPaginatedExecutions(data);
}

export async function retryBackgroundJob(id: string): Promise<void> {
  return apiClient(`/api/background-jobs/${id}/retry`, { method: "POST" });
}

export async function cancelBackgroundJob(id: string, reason?: string): Promise<void> {
  return apiClient(`/api/background-jobs/${id}/cancel`, {
    method: "POST",
    body: JSON.stringify({ reason }),
  });
}

export async function deleteDeadLetterItem(id: string): Promise<void> {
  return apiClient(`/api/background-jobs/dead-letter/${id}`, { method: "DELETE" });
}

export type { BackgroundJobSearchFilter };
