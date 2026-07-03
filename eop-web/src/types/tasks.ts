export enum WorkTaskStatus {
  Draft = 0,
  Todo = 1,
  InProgress = 2,
  Blocked = 3,
  OnHold = 4,
  Done = 5,
  Cancelled = 6,
}

export enum WorkTaskPriority {
  Low = 0,
  Medium = 1,
  High = 2,
  Critical = 3,
}

export enum WorkTaskSource {
  Manual = 0,
  MeetingMinutes = 1,
  Decision = 2,
  PendingActionItem = 3,
}

export enum WorkTaskAssigneeRole {
  Assignee = 0,
  Responsible = 1,
  Watcher = 2,
  Follower = 3,
}

export enum WorkTaskDependencyType {
  Blocks = 0,
  BlockedBy = 1,
  Related = 2,
}

export enum WorkTaskActivityType {
  Created = 0,
  Updated = 1,
  Assigned = 2,
  StatusChanged = 3,
  Completed = 4,
  Reopened = 5,
  Deleted = 6,
  Commented = 7,
  AttachmentAdded = 8,
  ProgressUpdated = 9,
}

export enum WorkTaskViewScope {
  My = 0,
  Department = 1,
  Team = 2,
  Company = 3,
  Overdue = 4,
  Upcoming = 5,
}

export enum SlaEscalationLevel {
  None = 0,
  Warning = 1,
  Escalated = 2,
}

export enum CalendarViewMode {
  Day = 0,
  Week = 1,
  Month = 2,
  Timeline = 3,
}

export enum TaskAssignmentRequestStatus {
  Pending = 0,
  Approved = 1,
  Rejected = 2,
  Cancelled = 3,
}

export type TaskListItem = {
  id: string;
  title: string;
  status: WorkTaskStatus;
  priority: WorkTaskPriority;
  source: WorkTaskSource;
  responsibleUserId?: string | null;
  responsibleDepartmentId?: string | null;
  responsibleTeamId?: string | null;
  typeId?: string | null;
  categoryId?: string | null;
  dueDate?: string | null;
  progressPercent: number;
  isOverdue: boolean;
  escalationLevel: SlaEscalationLevel;
  kanbanColumnId?: string | null;
  kanbanOrderIndex: number;
  createdAt: string;
};

export type TaskAssignee = {
  userId: string;
  role: WorkTaskAssigneeRole;
};

export type TaskChecklistItem = {
  id: string;
  title: string;
  isCompleted: boolean;
  orderIndex: number;
};

export type TaskDependency = {
  id: string;
  relatedTaskId: string;
  dependencyType: WorkTaskDependencyType;
};

export type TaskComment = {
  id: string;
  content: string;
  mentionedUserId?: string | null;
  authorUserId: string;
  createdAt: string;
};

export type TaskAttachment = {
  id: string;
  name: string;
  url?: string | null;
  storageKey?: string | null;
  uploadedByUserId: string;
  createdAt: string;
};

export type TaskLinkedObject = {
  objectType: string;
  objectId: string;
};

export type TaskDocumentLink = {
  meetingDocumentId: string;
};

export type TaskSubtaskSummary = {
  id: string;
  title: string;
  status: WorkTaskStatus;
  progressPercent: number;
};

export type TaskActivityEvent = {
  activityType: WorkTaskActivityType;
  actorUserId: string;
  occurredAt: string;
  message: string;
};

export type TaskChangeHistory = {
  id: string;
  fieldName: string;
  oldValue?: string | null;
  newValue?: string | null;
  changedByUserId: string;
  changedAt: string;
};

export type TaskDetail = {
  id: string;
  title: string;
  description?: string | null;
  status: WorkTaskStatus;
  priority: WorkTaskPriority;
  source: WorkTaskSource;
  parentTaskId?: string | null;
  typeId?: string | null;
  categoryId?: string | null;
  templateId?: string | null;
  kanbanColumnId?: string | null;
  kanbanOrderIndex: number;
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
  slaPolicyId?: string | null;
  isOverdue: boolean;
  escalationLevel: SlaEscalationLevel;
  reminderDate?: string | null;
  completedAt?: string | null;
  relatedMeetingId?: string | null;
  relatedAgendaItemId?: string | null;
  relatedMinutesSectionId?: string | null;
  relatedDiscussionItemId?: string | null;
  relatedDecisionId?: string | null;
  pendingActionItemId?: string | null;
  assignees: TaskAssignee[];
  tagIds: string[];
  checklistItems: TaskChecklistItem[];
  dependencies: TaskDependency[];
  comments: TaskComment[];
  attachments: TaskAttachment[];
  links: TaskLinkedObject[];
  documents: TaskDocumentLink[];
  subtasks: TaskSubtaskSummary[];
  recentActivity: TaskActivityEvent[];
};

export type TaskSearchFilter = {
  status?: WorkTaskStatus;
  priority?: WorkTaskPriority;
  source?: WorkTaskSource;
  responsibleUserId?: string;
  responsibleDepartmentId?: string;
  responsibleTeamId?: string;
  typeId?: string;
  categoryId?: string;
  parentTaskId?: string;
  meetingId?: string;
  decisionId?: string;
  kanbanColumnId?: string;
  isOverdue?: boolean;
  escalationLevel?: SlaEscalationLevel;
  dueFrom?: string;
  dueTo?: string;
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

export type TaskDashboard = {
  byStatus: { status: WorkTaskStatus; count: number }[];
  byPriority: { priority: WorkTaskPriority; count: number }[];
  byDepartment: { departmentId?: string | null; count: number }[];
  overdueTasks: TaskListItem[];
  upcomingDeadlines: TaskListItem[];
  personalWorkload: TaskPersonalWorkload;
};

export type TaskPersonalWorkload = {
  assignedCount: number;
  inProgressCount: number;
  dueThisWeekCount: number;
  totalRemainingHours?: number | null;
};

export type TaskBoardCard = {
  taskId: string;
  title: string;
  status: WorkTaskStatus;
  priority: WorkTaskPriority;
  progressPercent: number;
  isOverdue: boolean;
  responsibleUserId?: string | null;
  dueDate?: string | null;
  kanbanOrderIndex: number;
  tagIds: string[];
};

export type TaskBoardColumn = {
  columnId?: string | null;
  name: string;
  mappedStatus?: WorkTaskStatus | null;
  orderIndex: number;
  cards: TaskBoardCard[];
};

export type TaskBoard = {
  columns: TaskBoardColumn[];
  swimlaneKey?: string | null;
};

export type TaskCalendarEvent = {
  taskId: string;
  title: string;
  status: WorkTaskStatus;
  priority: WorkTaskPriority;
  start: string;
  end: string;
  isAllDay: boolean;
  responsibleUserId?: string | null;
  isOverdue: boolean;
};

export type TaskType = {
  id: string;
  name: string;
  description?: string | null;
  isActive: boolean;
};

export type TaskCategory = {
  id: string;
  name: string;
  description?: string | null;
  color?: string | null;
  isActive: boolean;
};

export type TaskTag = {
  id: string;
  name: string;
  color?: string | null;
  isActive: boolean;
};

export type TaskTemplate = {
  id: string;
  name: string;
  description?: string | null;
  typeId?: string | null;
  categoryId?: string | null;
  defaultPriority: WorkTaskPriority;
  defaultEstimatedHours?: number | null;
  checklistJson?: string | null;
  isActive: boolean;
};

export type TaskSlaPolicy = {
  id: string;
  name: string;
  description?: string | null;
  warningHoursBeforeDue: number;
  escalationHoursAfterDue: number;
  isActive: boolean;
};

export type TaskKanbanColumn = {
  id: string;
  name: string;
  mappedStatus?: WorkTaskStatus | null;
  orderIndex: number;
  swimlaneKey?: string | null;
  isActive: boolean;
};

export type TaskAssignmentRequest = {
  id: string;
  taskId: string;
  requestedByUserId: string;
  targetUserId: string;
  requestedRole: WorkTaskAssigneeRole;
  status: TaskAssignmentRequestStatus;
  note?: string | null;
  respondedByUserId?: string | null;
  respondedAt?: string | null;
  createdAt: string;
};

export type TaskWorkflowIntegrationPoint = {
  id: string;
  taskId: string;
  integrationKey: string;
  payloadJson?: string | null;
  isEnabled: boolean;
};
