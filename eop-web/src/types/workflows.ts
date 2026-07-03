export enum WorkflowLifecycleState {
  Draft = 0,
  Published = 1,
  Archived = 2,
}

export enum WorkflowRunStatus {
  NotStarted = 0,
  Running = 1,
  Paused = 2,
  Cancelled = 3,
  Completed = 4,
  Failed = 5,
}

export enum WorkflowApprovalDecision {
  Pending = 0,
  Approved = 1,
  Rejected = 2,
  AutoApproved = 3,
  AutoRejected = 4,
}

export enum WorkflowEventType {
  Started = 0,
  Resumed = 1,
  Paused = 2,
  Cancelled = 3,
  Completed = 4,
  Failed = 5,
  StepEntered = 6,
  StepExited = 7,
  Assigned = 8,
  Approved = 9,
  Rejected = 10,
  Escalated = 11,
  ReminderSent = 12,
  Timeout = 13,
  AutoApproval = 14,
  AutoReject = 15,
}

export type WorkflowDefinitionListItem = {
  id: string;
  name: string;
  code: string;
  description?: string | null;
  categoryId?: string | null;
  isActive: boolean;
  publishedVersionId?: string | null;
  createdAt: string;
};

export type WorkflowVersionSummary = {
  id: string;
  versionNumber: number;
  state: WorkflowLifecycleState;
  changelog?: string | null;
  isActive: boolean;
  nodeCount: number;
  edgeCount: number;
  createdAt: string;
};

export type WorkflowDefinitionDetail = {
  id: string;
  name: string;
  code: string;
  description?: string | null;
  categoryId?: string | null;
  isActive: boolean;
  publishedVersionId?: string | null;
  versions: WorkflowVersionSummary[];
  createdAt: string;
};

export type WorkflowTemplate = {
  id: string;
  name: string;
  description?: string | null;
  categoryId?: string | null;
  definitionJson?: string | null;
  isActive: boolean;
};

export type WorkflowAttachedObjectLink = {
  objectType: string;
  objectId: string;
  externalReference?: string | null;
};

export type WorkflowStepExecution = {
  id: string;
  nodeId: string;
  enteredAt: string;
  enteredByUserId: string;
  exitedAt?: string | null;
  exitedByUserId?: string | null;
  note?: string | null;
};

export type WorkflowExecutionEvent = {
  id: string;
  eventType: WorkflowEventType;
  actorUserId: string;
  occurredAt: string;
  message: string;
};

export type WorkflowApprovalRequest = {
  id: string;
  workflowInstanceId: string;
  nodeId: string;
  mode: number;
  decision: WorkflowApprovalDecision;
  dueAt?: string | null;
  departmentId?: string | null;
  roleId?: string | null;
  assignees: { userId: string }[];
  records: { approverUserId: string; isApproved: boolean; note?: string | null; occurredAt: string }[];
  createdAt: string;
};

export type WorkflowInstanceDetail = {
  id: string;
  workflowDefinitionId: string;
  workflowVersionId: string;
  status: WorkflowRunStatus;
  currentNodeId?: string | null;
  previousNodeId?: string | null;
  nextNodeId?: string | null;
  variablesJson?: string | null;
  linkedObjects: WorkflowAttachedObjectLink[];
  steps: WorkflowStepExecution[];
  events: WorkflowExecutionEvent[];
  approvals: WorkflowApprovalRequest[];
  createdAt: string;
};

export type WorkflowApprovalQueueItem = {
  approvalRequestId: string;
  workflowInstanceId: string;
  workflowDefinitionId: string;
  workflowVersionId: string;
  nodeId: string;
  mode: number;
  dueAt?: string | null;
  primaryLink: WorkflowAttachedObjectLink;
  createdAt: string;
};

export type WorkflowSearchFilter = {
  categoryId?: string;
  isActive?: boolean;
  publishedState?: WorkflowLifecycleState;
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
