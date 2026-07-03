export enum BackgroundJobDefinitionStatus {

  Draft = 0,

  Active = 1,

  Inactive = 2,

  Archived = 3,

}



export enum BackgroundJobScheduleType {

  OneTime = 0,

  Delayed = 1,

  Recurring = 2,

  Cron = 3,

}



export enum BackgroundJobExecutionState {

  Pending = 0,

  Queued = 1,

  Running = 2,

  Succeeded = 3,

  Failed = 4,

  Cancelled = 5,

  Retrying = 6,

  DeadLettered = 7,

}



export enum BackgroundJobRetryBackoffType {

  Fixed = 0,

  Linear = 1,

  Exponential = 2,

}



export enum BackgroundJobSourceType {

  Manual = 0,

  Workflow = 1,

  System = 2,

  Scheduled = 3,

}



export enum BackgroundJobPriority {

  Low = 0,

  Normal = 1,

  High = 2,

  Critical = 3,

}



export type BackgroundJobListItem = {

  id: string;

  definitionKey: string;

  handlerKey: string;

  displayName?: string | null;

  state: BackgroundJobExecutionState;

  scheduleType: BackgroundJobScheduleType;

  sourceType: BackgroundJobSourceType;

  priority: BackgroundJobPriority;

  hangfireJobId?: string | null;

  correlationId?: string | null;

  retryCount: number;

  maxRetries: number;

  scheduledAt?: string | null;

  startedAt?: string | null;

  endedAt?: string | null;

  lastError?: string | null;

  createdAt: string;

};



export type BackgroundJobDetail = BackgroundJobListItem & {

  payloadJson?: string | null;

  resultJson?: string | null;

  definitionId?: string | null;

  retryPolicyId?: string | null;

  nextRetryAt?: string | null;

  updatedAt?: string | null;

};



export type BackgroundJobDefinitionListItem = {

  id: string;

  key: string;

  name: string;

  handlerKey: string;

  status: BackgroundJobDefinitionStatus;

  defaultScheduleType: BackgroundJobScheduleType;

  defaultPriority: BackgroundJobPriority;

  isActive: boolean;

  createdAt: string;

};



export type BackgroundJobDefinitionDetail = BackgroundJobDefinitionListItem & {

  description?: string | null;

  defaultPayloadJson?: string | null;

  retryPolicyId?: string | null;

  updatedAt?: string | null;

};



export type BackgroundJobExecutionHistoryItem = {

  id: string;

  executionId: string;

  state: BackgroundJobExecutionState;

  message: string;

  occurredAt: string;

  durationMs?: number | null;

  errorMessage?: string | null;

};



export type BackgroundJobRetryQueueItem = {

  id: string;

  executionId: string;

  definitionKey: string;

  handlerKey: string;

  displayName?: string | null;

  retryCount: number;

  maxRetries: number;

  nextRetryAt: string;

  lastError?: string | null;

  backoffType: BackgroundJobRetryBackoffType;

  priority: BackgroundJobPriority;

};



export type BackgroundJobDeadLetterItem = {

  id: string;

  executionId: string;

  definitionKey: string;

  handlerKey: string;

  displayName?: string | null;

  failedAt: string;

  retryCount: number;

  lastError?: string | null;

  payloadJson?: string | null;

};



export type BackgroundJobSchedulerItem = {

  id: string;

  recurringJobId: string;

  definitionKey: string;

  handlerKey: string;

  displayName?: string | null;

  scheduleType: BackgroundJobScheduleType;

  cronExpression?: string | null;

  intervalSeconds?: number | null;

  nextExecutionAt?: string | null;

  lastExecutionAt?: string | null;

  isEnabled: boolean;

  priority: BackgroundJobPriority;

};



export type BackgroundJobRetryPolicy = {

  id: string;

  name: string;

  maxRetries: number;

  backoffType: BackgroundJobRetryBackoffType;

  initialDelaySeconds: number;

  maxDelaySeconds?: number | null;

  isActive: boolean;

};



export type BackgroundJobDashboard = {

  activeJobs: number;

  failedJobs: number;

  pendingJobs: number;

  workflowDelays: number;

  slaViolations: number;

  byState: { state: BackgroundJobExecutionState; count: number }[];

  byScheduleType: { scheduleType: BackgroundJobScheduleType; count: number }[];

  bySource: { sourceType: BackgroundJobSourceType; count: number }[];

  recentExecutions: BackgroundJobListItem[];

  upcomingScheduled: BackgroundJobSchedulerItem[];

};



export type BackgroundJobSchedulerDashboard = {

  totalScheduled: number;

  enabledCount: number;

  disabledCount: number;

  recurringCount: number;

  cronCount: number;

  delayedCount: number;

  items: BackgroundJobSchedulerItem[];

};



export type BackgroundJobSearchFilter = {

  state?: BackgroundJobExecutionState;

  scheduleType?: BackgroundJobScheduleType;

  sourceType?: BackgroundJobSourceType;

  priority?: BackgroundJobPriority;

  handlerKey?: string;

  definitionKey?: string;

  from?: string;

  to?: string;

  keywords?: string;

};



export type PaginatedList<T> = {

  items: T[];

  totalCount: number;

  pageNumber: number;

  pageSize: number;

  totalPages: number;

  hasPreviousPage: boolean;

  hasNextPage: boolean;

};


