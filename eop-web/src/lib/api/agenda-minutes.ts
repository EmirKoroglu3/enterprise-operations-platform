import { apiClient } from "@/lib/api/client";
import type {
  AgendaCategory,
  AgendaItem,
  AgendaTag,
  AgendaTemplate,
  DiscussionItem,
  DiscussionStatus,
  MeetingMinutes,
  MeetingPriority,
  MeetingSession,
  MinutesVersion,
  PendingActionItem,
  PendingDecision,
  TimelineEvent,
} from "@/types/agenda-minutes";

const base = (meetingId: string) => `/api/meetings/${meetingId}`;

// Agenda
export async function getAgendaItems(meetingId: string): Promise<AgendaItem[]> {
  return apiClient(`${base(meetingId)}/agenda`);
}

export async function createAgendaItem(
  meetingId: string,
  payload: {
    title: string;
    orderIndex: number;
    notes?: string;
    estimatedDurationMinutes?: number;
    parentAgendaItemId?: string;
    departmentId?: string;
    categoryId?: string;
    isPrivate?: boolean;
    tagIds?: string[];
    privateViewerUserIds?: string[];
  },
): Promise<string> {
  return apiClient(`${base(meetingId)}/agenda`, {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export async function updateAgendaItem(
  meetingId: string,
  itemId: string,
  payload: {
    title: string;
    notes?: string | null;
    estimatedDurationMinutes: number;
    ownerUserId: string;
    departmentId?: string | null;
    categoryId?: string | null;
    isPrivate: boolean;
    tagIds?: string[];
    privateViewerUserIds?: string[];
  },
): Promise<void> {
  return apiClient(`${base(meetingId)}/agenda/${itemId}`, {
    method: "PUT",
    body: JSON.stringify(payload),
  });
}

export async function deleteAgendaItem(
  meetingId: string,
  itemId: string,
): Promise<void> {
  return apiClient(`${base(meetingId)}/agenda/${itemId}`, { method: "DELETE" });
}

export async function reorderAgendaItems(
  meetingId: string,
  items: { agendaItemId: string; orderIndex: number }[],
): Promise<void> {
  return apiClient(`${base(meetingId)}/agenda/reorder`, {
    method: "POST",
    body: JSON.stringify({ items }),
  });
}

export async function startAgendaItem(
  meetingId: string,
  itemId: string,
): Promise<void> {
  return apiClient(`${base(meetingId)}/agenda/${itemId}/start`, {
    method: "POST",
  });
}

export async function finishAgendaItem(
  meetingId: string,
  itemId: string,
  actualDurationMinutes?: number,
): Promise<void> {
  return apiClient(`${base(meetingId)}/agenda/${itemId}/finish`, {
    method: "POST",
    body: JSON.stringify({ actualDurationMinutes }),
  });
}

export async function getAgendaCategories(meetingId: string): Promise<AgendaCategory[]> {
  return apiClient(`${base(meetingId)}/agenda/catalog/categories`);
}

export async function getAgendaTags(meetingId: string): Promise<AgendaTag[]> {
  return apiClient(`${base(meetingId)}/agenda/catalog/tags`);
}

export async function getAgendaTemplates(meetingId: string): Promise<AgendaTemplate[]> {
  return apiClient(`${base(meetingId)}/agenda/catalog/templates`);
}

export async function applyAgendaTemplate(
  meetingId: string,
  templateId: string,
): Promise<number> {
  return apiClient(`${base(meetingId)}/agenda/catalog/templates/${templateId}/apply`, {
    method: "POST",
  });
}

// Session
export async function getSession(meetingId: string): Promise<MeetingSession> {
  return apiClient(`${base(meetingId)}/session`);
}

export async function startSession(meetingId: string): Promise<string> {
  return apiClient(`${base(meetingId)}/session/start`, { method: "POST" });
}

export async function pauseSession(meetingId: string): Promise<void> {
  return apiClient(`${base(meetingId)}/session/pause`, { method: "POST" });
}

export async function resumeSession(meetingId: string): Promise<void> {
  return apiClient(`${base(meetingId)}/session/resume`, { method: "POST" });
}

export async function finishSession(meetingId: string): Promise<void> {
  return apiClient(`${base(meetingId)}/session/finish`, { method: "POST" });
}

// Minutes
export async function getMinutes(meetingId: string): Promise<MeetingMinutes> {
  return apiClient(`${base(meetingId)}/minutes`);
}

export async function ensureMinutes(meetingId: string): Promise<string> {
  return apiClient(`${base(meetingId)}/minutes`, { method: "POST" });
}

export async function addMinutesSection(
  meetingId: string,
  payload: {
    title: string;
    contentHtml: string;
    orderIndex: number;
    agendaItemId?: string;
  },
): Promise<string> {
  return apiClient(`${base(meetingId)}/minutes/sections`, {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export async function updateMinutesSection(
  meetingId: string,
  sectionId: string,
  payload: { title: string; contentHtml: string; agendaItemId?: string | null },
): Promise<void> {
  return apiClient(`${base(meetingId)}/minutes/sections/${sectionId}`, {
    method: "PUT",
    body: JSON.stringify(payload),
  });
}

export async function deleteMinutesSection(
  meetingId: string,
  sectionId: string,
): Promise<void> {
  return apiClient(`${base(meetingId)}/minutes/sections/${sectionId}`, {
    method: "DELETE",
  });
}

export async function autoSaveMinutes(meetingId: string): Promise<void> {
  return apiClient(`${base(meetingId)}/minutes/auto-save`, { method: "POST" });
}

export async function publishMinutes(meetingId: string): Promise<void> {
  return apiClient(`${base(meetingId)}/minutes/publish`, { method: "POST" });
}

export async function getMinutesVersions(
  meetingId: string,
): Promise<MinutesVersion[]> {
  return apiClient(`${base(meetingId)}/minutes/versions`);
}

export async function restoreMinutesVersion(
  meetingId: string,
  versionId: string,
): Promise<void> {
  return apiClient(`${base(meetingId)}/minutes/versions/${versionId}/restore`, {
    method: "POST",
  });
}

export async function addSpeakerNote(
  meetingId: string,
  sectionId: string,
  payload: { speakerUserId: string; note: string; notedAt: string },
): Promise<string> {
  return apiClient(`${base(meetingId)}/minutes/sections/${sectionId}/speaker-notes`, {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export async function addMinutesComment(
  meetingId: string,
  sectionId: string,
  payload: { content: string; mentionedUserId?: string },
): Promise<string> {
  return apiClient(`${base(meetingId)}/minutes/sections/${sectionId}/comments`, {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export async function getPendingDecisions(
  meetingId: string,
): Promise<PendingDecision[]> {
  return apiClient(`${base(meetingId)}/minutes/pending-decisions`);
}

export async function createPendingDecision(
  meetingId: string,
  payload: {
    title: string;
    description?: string;
    minutesSectionId?: string;
    discussionItemId?: string;
  },
): Promise<string> {
  return apiClient(`${base(meetingId)}/minutes/pending-decisions`, {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export async function getPendingActionItems(
  meetingId: string,
): Promise<PendingActionItem[]> {
  return apiClient(`${base(meetingId)}/minutes/pending-action-items`);
}

export async function createPendingActionItem(
  meetingId: string,
  payload: {
    title: string;
    description?: string;
    responsibleUserId?: string;
    dueDate?: string;
    priority: MeetingPriority;
    minutesSectionId?: string;
  },
): Promise<string> {
  return apiClient(`${base(meetingId)}/minutes/pending-action-items`, {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

// Discussions
export async function getDiscussions(
  meetingId: string,
): Promise<DiscussionItem[]> {
  return apiClient(`${base(meetingId)}/discussions`);
}

export async function createDiscussion(
  meetingId: string,
  payload: {
    title: string;
    summary?: string;
    agendaItemId?: string;
    participantUserIds?: string[];
  },
): Promise<string> {
  return apiClient(`${base(meetingId)}/discussions`, {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export async function updateDiscussion(
  meetingId: string,
  discussionId: string,
  payload: { title: string; summary?: string; status: DiscussionStatus },
): Promise<void> {
  return apiClient(`${base(meetingId)}/discussions/${discussionId}`, {
    method: "PUT",
    body: JSON.stringify(payload),
  });
}

// Timeline
export async function getTimeline(meetingId: string): Promise<TimelineEvent[]> {
  return apiClient(`${base(meetingId)}/timeline`);
}
