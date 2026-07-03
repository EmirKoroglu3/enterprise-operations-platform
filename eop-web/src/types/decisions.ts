export enum DecisionStatus {
  Draft = 0,
  Proposed = 1,
  Approved = 2,
  Rejected = 3,
  Cancelled = 4,
  Archived = 5,
}

export enum DecisionPriority {
  Low = 0,
  Medium = 1,
  High = 2,
  Critical = 3,
}

export enum DecisionApprovalMode {
  Single = 0,
  MultiLevelSequential = 1,
  MultiLevelParallel = 2,
}

export type DecisionListItem = {
  id: string;
  title: string;
  status: DecisionStatus;
  priority: DecisionPriority;
  ownerUserId: string;
  responsibleDepartmentId?: string | null;
  relatedMeetingId?: string | null;
  dueDate?: string | null;
  reviewDate?: string | null;
  createdAt: string;
};

export type DecisionApprovalStep = {
  level: number;
  parallelGroup: number;
  approverUserId: string;
};

export type DecisionApprovalRecord = {
  approverUserId: string;
  isApproved: boolean;
  note?: string | null;
  occurredAt: string;
};

export type DecisionStateTransition = {
  fromStatus: DecisionStatus;
  toStatus: DecisionStatus;
  reason: string;
  actorUserId: string;
  occurredAt: string;
};

export type DecisionDocumentLink = {
  meetingDocumentId: string;
};

export type DecisionDetail = {
  id: string;
  title: string;
  summary?: string | null;
  status: DecisionStatus;
  priority: DecisionPriority;
  approvalMode: DecisionApprovalMode;
  ownerUserId: string;
  sponsorUserId?: string | null;
  responsibleDepartmentId?: string | null;
  committeeId?: string | null;
  relatedMeetingId?: string | null;
  relatedAgendaItemId?: string | null;
  relatedMinutesSectionId?: string | null;
  relatedDiscussionItemId?: string | null;
  businessJustification?: string | null;
  expectedBenefits?: string | null;
  risks?: string | null;
  cost?: number | null;
  budget?: number | null;
  businessImpact?: string | null;
  technicalImpact?: string | null;
  dueDate?: string | null;
  reviewDate?: string | null;
  stakeholderUserIds: string[];
  approvalSteps: DecisionApprovalStep[];
  approvals: DecisionApprovalRecord[];
  timeline: DecisionStateTransition[];
  documents: DecisionDocumentLink[];
};

export type DecisionSearchFilter = {
  status?: DecisionStatus;
  ownerUserId?: string;
  meetingId?: string;
  departmentId?: string;
  priority?: DecisionPriority;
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

export type DecisionDashboard = {
  byStatus: { status: DecisionStatus; count: number }[];
  byDepartment: { departmentId?: string | null; count: number }[];
  upcomingReviews: DecisionListItem[];
  overdueReviews: DecisionListItem[];
  approvalQueue: DecisionListItem[];
};

export type DecisionType = { id: string; name: string; code: string; isActive: boolean };
export type DecisionCategory = { id: string; name: string; code: string; color?: string | null; isActive: boolean };

