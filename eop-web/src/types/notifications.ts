export enum NotificationPriority {
  Low = 0,
  Normal = 1,
  High = 2,
  Critical = 3,
}

export enum NotificationStatus {
  Draft = 0,
  Pending = 1,
  Scheduled = 2,
  Delivering = 3,
  Delivered = 4,
  PartiallyDelivered = 5,
  Failed = 6,
  Cancelled = 7,
}

export enum NotificationChannelType {
  InApp = 0,
  Email = 1,
  SignalR = 2,
  Teams = 3,
  Sms = 4,
  Push = 5,
  Webhook = 6,
}

export enum NotificationDeliveryStatus {
  Pending = 0,
  Queued = 1,
  Sending = 2,
  Delivered = 3,
  Failed = 4,
  Skipped = 5,
  Retrying = 6,
}

export enum NotificationDeliveryMode {
  Instant = 0,
  Digest = 1,
  Scheduled = 2,
}

export enum NotificationInboxState {
  Unread = 0,
  Read = 1,
  Archived = 2,
  Snoozed = 3,
}

export enum NotificationSourceModule {
  System = 0,
  Meetings = 1,
  Agenda = 2,
  Minutes = 3,
  Decisions = 4,
  Tasks = 5,
  Workflows = 6,
  BackgroundJobs = 7,
  Administration = 8,
}

export type NotificationInboxItem = {
  id: string;
  notificationId: string;
  title: string;
  summary?: string | null;
  body: string;
  priority: NotificationPriority;
  inboxState: NotificationInboxState;
  isPinned: boolean;
  sourceModule: NotificationSourceModule;
  actionUrl?: string | null;
  snoozedUntil?: string | null;
  readAt?: string | null;
  createdAt: string;
};

export type NotificationUserPreference = {
  id: string;
  userId: string;
  enabledChannels: NotificationChannelType[];
  deliveryMode: NotificationDeliveryMode;
  quietHoursStart?: string | null;
  quietHoursEnd?: string | null;
  workingDaysBitmask: number;
  minPriorityForInstant: NotificationPriority;
  digestTimeUtc?: string | null;
  isActive: boolean;
};

export type NotificationTemplateListItem = {
  id: string;
  code: string;
  name: string;
  subject: string;
  isActive: boolean;
  createdAt: string;
};

export type NotificationTemplateDetail = NotificationTemplateListItem & {
  body: string;
  updatedAt?: string | null;
};

export type NotificationDeliveryListItem = {
  id: string;
  notificationId: string;
  userId: string;
  notificationTitle: string;
  channel: NotificationChannelType;
  status: NotificationDeliveryStatus;
  attemptCount: number;
  maxAttempts: number;
  scheduledAt?: string | null;
  deliveredAt?: string | null;
  failedAt?: string | null;
  lastErrorMessage?: string | null;
  createdAt: string;
};

export type NotificationDashboard = {
  unread: { totalCount: number; recentItems: NotificationInboxItem[] };
  failedDeliveries: {
    totalCount: number;
    last24HoursCount: number;
    recentItems: NotificationDeliveryListItem[];
  };
  volume: {
    totalSent: number;
    last24HoursCount: number;
    bySource: { sourceModule: NotificationSourceModule; count: number }[];
    byChannel: { channel: NotificationChannelType; count: number }[];
  };
  successRate: {
    successRatePercent: number;
    deliveredCount: number;
    failedCount: number;
    skippedCount: number;
  };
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

export type NotificationInboxSearchFilter = {
  inboxState?: NotificationInboxState;
  isPinned?: boolean;
  priority?: NotificationPriority;
  sourceModule?: NotificationSourceModule;
  includeSnoozed?: boolean;
  keywords?: string;
};

export type UpdateNotificationPreferenceRequest = {
  enabledChannels: NotificationChannelType[];
  deliveryMode: NotificationDeliveryMode;
  quietHoursStart?: string | null;
  quietHoursEnd?: string | null;
  workingDaysBitmask: number;
  minPriorityForInstant: NotificationPriority;
  digestTimeUtc?: string | null;
  isActive: boolean;
};
