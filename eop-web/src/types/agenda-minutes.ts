export enum AgendaItemStatus {
  Draft = 0,
  Ready = 1,
  InProgress = 2,
  Completed = 3,
  Skipped = 4,
  Cancelled = 5,
}

export enum MinutesStatus {
  Draft = 0,
  Published = 1,
}

export enum DiscussionStatus {
  Open = 0,
  InProgress = 1,
  Resolved = 2,
  Deferred = 3,
}

export enum MeetingSessionStatus {
  NotStarted = 0,
  InProgress = 1,
  Paused = 2,
  Finished = 3,
}

export enum TimelineEventType {
  MeetingStarted = 0,
  AgendaStarted = 1,
  AgendaFinished = 2,
  DiscussionCreated = 3,
  MinutesUpdated = 4,
  ParticipantJoined = 5,
  ParticipantLeft = 6,
  MeetingPaused = 7,
  MeetingResumed = 8,
  MeetingFinished = 9,
}

export enum AttachmentKind {
  File = 0,
  Image = 1,
  Link = 2,
  ExternalReference = 3,
}

export enum MeetingPriority {
  Low = 0,
  Medium = 1,
  High = 2,
  Critical = 3,
}

export type AgendaAttachment = {
  id: string;
  kind: AttachmentKind;
  name: string;
  url?: string | null;
  storageKey?: string | null;
  contentType?: string | null;
  sizeInBytes?: number | null;
};

export type AgendaItem = {
  id: string;
  meetingId: string;
  parentAgendaItemId?: string | null;
  title: string;
  notes?: string | null;
  status: AgendaItemStatus;
  orderIndex: number;
  estimatedDurationMinutes: number;
  actualDurationMinutes?: number | null;
  ownerUserId: string;
  departmentId?: string | null;
  categoryId?: string | null;
  isPrivate: boolean;
  startedAt?: string | null;
  finishedAt?: string | null;
  tagIds: string[];
  privateViewerUserIds: string[];
  attachments: AgendaAttachment[];
};

export type AgendaCategory = {
  id: string;
  name: string;
  code: string;
  color?: string | null;
  isActive: boolean;
};

export type AgendaTag = {
  id: string;
  name: string;
  color: string;
};

export type AgendaTemplate = {
  id: string;
  name: string;
  description?: string | null;
  status: number;
  itemCount: number;
};

export type MeetingSession = {
  id: string;
  meetingId: string;
  status: MeetingSessionStatus;
  actualStartAt?: string | null;
  actualEndAt?: string | null;
  totalDurationSeconds: number;
  totalPausedSeconds: number;
  currentAgendaItemId?: string | null;
};

export type SpeakerEntry = {
  id: string;
  speakerUserId: string;
  note: string;
  notedAt: string;
};

export type MinutesComment = {
  id: string;
  content: string;
  mentionedUserId?: string | null;
  authorUserId: string;
  createdAt: string;
};

export type MinutesSection = {
  id: string;
  title: string;
  contentHtml: string;
  orderIndex: number;
  agendaItemId?: string | null;
  speakerEntries: SpeakerEntry[];
  comments: MinutesComment[];
  attachments: AgendaAttachment[];
};

export type MeetingMinutes = {
  id: string;
  meetingId: string;
  status: MinutesStatus;
  publishedAt?: string | null;
  versionNumber: number;
  sections: MinutesSection[];
};

export type MinutesVersion = {
  id: string;
  versionNumber: number;
  createdAt: string;
};

export type DiscussionItem = {
  id: string;
  meetingId: string;
  agendaItemId?: string | null;
  title: string;
  summary?: string | null;
  status: DiscussionStatus;
  participantUserIds: string[];
};

export type PendingDecision = {
  id: string;
  meetingId: string;
  title: string;
  description?: string | null;
  status: number;
  minutesSectionId?: string | null;
  discussionItemId?: string | null;
};

export type PendingActionItem = {
  id: string;
  meetingId: string;
  title: string;
  description?: string | null;
  responsibleUserId?: string | null;
  dueDate?: string | null;
  priority: MeetingPriority;
  status: number;
  minutesSectionId?: string | null;
};

export type TimelineEvent = {
  id: string;
  eventType: TimelineEventType;
  description: string;
  occurredAt: string;
  relatedEntityId?: string | null;
  actorUserId?: string | null;
};
