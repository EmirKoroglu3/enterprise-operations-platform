export enum MeetingStatus {
  Draft = 0,
  Published = 1,
  Cancelled = 2,
  Completed = 3,
  Rescheduled = 4,
}

export enum MeetingPriority {
  Low = 0,
  Medium = 1,
  High = 2,
  Critical = 3,
}

export enum MeetingFormat {
  Physical = 0,
  Online = 1,
  Hybrid = 2,
}

export enum MeetingScope {
  Internal = 0,
  External = 1,
}

export enum ParticipantRole {
  Organizer = 0,
  Coordinator = 1,
  Reporter = 2,
  Participant = 3,
  Guest = 4,
}

export enum AttendanceRequirement {
  Required = 0,
  Optional = 1,
}

export enum ParticipantSource {
  User = 0,
  Department = 1,
  Role = 2,
  External = 3,
}

export enum InvitationStatus {
  Pending = 0,
  Accepted = 1,
  Rejected = 2,
  Tentative = 3,
}

export enum MeetingDocumentType {
  Attachment = 0,
  Reference = 1,
  PreRead = 2,
}

export enum CalendarScope {
  Personal = 0,
  Department = 1,
  Company = 2,
}

export enum CalendarView {
  Month = 0,
  Week = 1,
  Day = 2,
}

export enum RecurrenceFrequency {
  None = 0,
  Daily = 1,
  Weekly = 2,
  Monthly = 3,
  Yearly = 4,
}

export type PaginatedList<T> = {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
};

export type MeetingListItem = {
  id: string;
  title: string;
  status: MeetingStatus;
  priority: MeetingPriority;
  format: MeetingFormat;
  startAt: string;
  endAt: string;
  organizerUserId: string;
  departmentId?: string | null;
};

export type MeetingDetail = {
  id: string;
  title: string;
  description?: string | null;
  organizerUserId: string;
  departmentId?: string | null;
  companyId?: string | null;
  meetingTypeId?: string | null;
  categoryId?: string | null;
  templateId?: string | null;
  meetingRoomId?: string | null;
  status: MeetingStatus;
  priority: MeetingPriority;
  format: MeetingFormat;
  scope: MeetingScope;
  timeZone: string;
  startAt: string;
  endAt: string;
  onlineMeetingUrl?: string | null;
  capacity?: number | null;
  recurrenceFrequency: RecurrenceFrequency;
  recurrenceInterval: number;
  recurrenceEndDate?: string | null;
  recurrenceDaysOfWeek?: string | null;
  rescheduledFromMeetingId?: string | null;
  cancellationReason?: string | null;
  publishedAt?: string | null;
  cancelledAt?: string | null;
  labelIds: string[];
};

export type MeetingTypeItem = {
  id: string;
  name: string;
  code: string;
  isActive: boolean;
};

export type MeetingCategoryItem = {
  id: string;
  name: string;
  code: string;
  color?: string | null;
  isActive: boolean;
};

export type MeetingLabelItem = {
  id: string;
  name: string;
  color: string;
};

export type MeetingTemplateItem = {
  id: string;
  name: string;
  isActive: boolean;
  defaultFormat: MeetingFormat;
  defaultDurationMinutes: number;
};

export type MeetingRoomItem = {
  id: string;
  name: string;
  code: string;
  capacity: number;
  isActive: boolean;
};

export type MeetingParticipant = {
  id: string;
  role: ParticipantRole;
  source: ParticipantSource;
  attendanceRequirement: AttendanceRequirement;
  invitationStatus: InvitationStatus;
  userId?: string | null;
  departmentId?: string | null;
  authorizationRoleId?: string | null;
  externalEmail?: string | null;
  externalName?: string | null;
  respondedAt?: string | null;
};

export type MeetingDocument = {
  id: string;
  documentType: MeetingDocumentType;
  fileName: string;
  contentType: string;
  sizeInBytes: number;
  storedFileId?: string | null;
};

export type CalendarEvent = {
  id: string;
  title: string;
  status: MeetingStatus;
  format: MeetingFormat;
  startAt: string;
  endAt: string;
  organizerUserId: string;
  departmentId?: string | null;
  color?: string | null;
};

export type CreateMeetingPayload = {
  title: string;
  startAt: string;
  endAt: string;
  description?: string | null;
  departmentId?: string | null;
  companyId?: string | null;
  meetingTypeId?: string | null;
  categoryId?: string | null;
  templateId?: string | null;
  format?: MeetingFormat;
  scope?: MeetingScope;
  priority?: MeetingPriority;
  meetingRoomId?: string | null;
  capacity?: number | null;
  onlineMeetingUrl?: string | null;
  timeZone?: string;
  labelIds?: string[];
};

export type UpdateMeetingPayload = {
  title: string;
  startAt: string;
  endAt: string;
  description?: string | null;
  timeZone: string;
  format: MeetingFormat;
  scope: MeetingScope;
  priority: MeetingPriority;
  meetingTypeId?: string | null;
  categoryId?: string | null;
  meetingRoomId?: string | null;
  capacity?: number | null;
  onlineMeetingUrl?: string | null;
  departmentId?: string | null;
  companyId?: string | null;
  labelIds?: string[];
};

export type AuthTokenResponse = {
  accessToken: string;
  refreshToken: string;
  accessTokenExpiresAt: string;
  userId: string;
  tenantId: string;
  email: string;
  roles: string[];
  permissions: string[];
};

export type UserListItem = {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  status: number;
  lastLoginAt?: string | null;
  preferredLanguage: string;
  timeZone: string;
};

export type DepartmentListItem = {
  id: string;
  branchId: string;
  parentDepartmentId?: string | null;
  name: string;
  code: string;
  path: string;
  depth: number;
};
