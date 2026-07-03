"use client";

import { useCallback, useEffect, useRef } from "react";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";

import * as api from "@/lib/api/agenda-minutes";
import { useLiveMeetingStore } from "@/stores/live-meeting-store";
import type { DiscussionStatus, MeetingPriority } from "@/types/agenda-minutes";

export const agendaMinutesKeys = {
  all: ["agenda-minutes"] as const,
  agenda: (meetingId: string) =>
    [...agendaMinutesKeys.all, "agenda", meetingId] as const,
  catalog: (meetingId: string) =>
    [...agendaMinutesKeys.all, "catalog", meetingId] as const,
  session: (meetingId: string) =>
    [...agendaMinutesKeys.all, "session", meetingId] as const,
  minutes: (meetingId: string) =>
    [...agendaMinutesKeys.all, "minutes", meetingId] as const,
  versions: (meetingId: string) =>
    [...agendaMinutesKeys.all, "versions", meetingId] as const,
  discussions: (meetingId: string) =>
    [...agendaMinutesKeys.all, "discussions", meetingId] as const,
  timeline: (meetingId: string) =>
    [...agendaMinutesKeys.all, "timeline", meetingId] as const,
  pendingDecisions: (meetingId: string) =>
    [...agendaMinutesKeys.all, "pending-decisions", meetingId] as const,
  pendingActions: (meetingId: string) =>
    [...agendaMinutesKeys.all, "pending-actions", meetingId] as const,
};

export function useAgendaItems(meetingId: string) {
  return useQuery({
    queryKey: agendaMinutesKeys.agenda(meetingId),
    queryFn: () => api.getAgendaItems(meetingId),
    enabled: Boolean(meetingId),
  });
}

export function useAgendaCatalog(meetingId: string) {
  const categories = useQuery({
    queryKey: [...agendaMinutesKeys.catalog(meetingId), "categories"],
    queryFn: () => api.getAgendaCategories(meetingId),
    enabled: Boolean(meetingId),
  });
  const tags = useQuery({
    queryKey: [...agendaMinutesKeys.catalog(meetingId), "tags"],
    queryFn: () => api.getAgendaTags(meetingId),
    enabled: Boolean(meetingId),
  });
  const templates = useQuery({
    queryKey: [...agendaMinutesKeys.catalog(meetingId), "templates"],
    queryFn: () => api.getAgendaTemplates(meetingId),
    enabled: Boolean(meetingId),
  });
  return { categories, tags, templates };
}

export function useAgendaMutations(meetingId: string) {
  const qc = useQueryClient();
  const invalidate = () =>
    qc.invalidateQueries({ queryKey: agendaMinutesKeys.agenda(meetingId) });

  const create = useMutation({
    mutationFn: (payload: Parameters<typeof api.createAgendaItem>[1]) =>
      api.createAgendaItem(meetingId, payload),
    onSuccess: invalidate,
  });
  const update = useMutation({
    mutationFn: ({
      itemId,
      ...payload
    }: Parameters<typeof api.updateAgendaItem>[2] & { itemId: string }) =>
      api.updateAgendaItem(meetingId, itemId, payload),
    onSuccess: invalidate,
  });
  const remove = useMutation({
    mutationFn: (itemId: string) => api.deleteAgendaItem(meetingId, itemId),
    onSuccess: invalidate,
  });
  const reorder = useMutation({
    mutationFn: (items: { agendaItemId: string; orderIndex: number }[]) =>
      api.reorderAgendaItems(meetingId, items),
    onSuccess: invalidate,
  });
  const start = useMutation({
    mutationFn: (itemId: string) => api.startAgendaItem(meetingId, itemId),
    onSuccess: () => {
      invalidate();
      qc.invalidateQueries({ queryKey: agendaMinutesKeys.timeline(meetingId) });
    },
  });
  const finish = useMutation({
    mutationFn: ({
      itemId,
      actualDurationMinutes,
    }: {
      itemId: string;
      actualDurationMinutes?: number;
    }) => api.finishAgendaItem(meetingId, itemId, actualDurationMinutes),
    onSuccess: () => {
      invalidate();
      qc.invalidateQueries({ queryKey: agendaMinutesKeys.timeline(meetingId) });
    },
  });
  const applyTemplate = useMutation({
    mutationFn: (templateId: string) =>
      api.applyAgendaTemplate(meetingId, templateId),
    onSuccess: invalidate,
  });

  return { create, update, remove, reorder, start, finish, applyTemplate };
}

export function useSession(meetingId: string) {
  const setSessionStatus = useLiveMeetingStore((s) => s.setSessionStatus);
  const query = useQuery({
    queryKey: agendaMinutesKeys.session(meetingId),
    queryFn: () => api.getSession(meetingId),
    enabled: Boolean(meetingId),
    refetchInterval: 5000,
  });

  useEffect(() => {
    if (query.data) {
      setSessionStatus(query.data.status);
    }
  }, [query.data, setSessionStatus]);

  return query;
}

export function useSessionMutations(meetingId: string) {
  const qc = useQueryClient();
  const invalidate = () => {
    qc.invalidateQueries({ queryKey: agendaMinutesKeys.session(meetingId) });
    qc.invalidateQueries({ queryKey: agendaMinutesKeys.timeline(meetingId) });
  };

  return {
    start: useMutation({
      mutationFn: () => api.startSession(meetingId),
      onSuccess: invalidate,
    }),
    pause: useMutation({
      mutationFn: () => api.pauseSession(meetingId),
      onSuccess: invalidate,
    }),
    resume: useMutation({
      mutationFn: () => api.resumeSession(meetingId),
      onSuccess: invalidate,
    }),
    finish: useMutation({
      mutationFn: () => api.finishSession(meetingId),
      onSuccess: invalidate,
    }),
  };
}

export function useMinutes(meetingId: string) {
  return useQuery({
    queryKey: agendaMinutesKeys.minutes(meetingId),
    queryFn: () => api.getMinutes(meetingId),
    enabled: Boolean(meetingId),
  });
}

export function useMinutesMutations(meetingId: string) {
  const qc = useQueryClient();
  const invalidate = () => {
    qc.invalidateQueries({ queryKey: agendaMinutesKeys.minutes(meetingId) });
    qc.invalidateQueries({ queryKey: agendaMinutesKeys.timeline(meetingId) });
  };

  return {
    ensure: useMutation({
      mutationFn: () => api.ensureMinutes(meetingId),
      onSuccess: invalidate,
    }),
    addSection: useMutation({
      mutationFn: (payload: Parameters<typeof api.addMinutesSection>[1]) =>
        api.addMinutesSection(meetingId, payload),
      onSuccess: invalidate,
    }),
    updateSection: useMutation({
      mutationFn: ({
        sectionId,
        ...payload
      }: Parameters<typeof api.updateMinutesSection>[2] & {
        sectionId: string;
      }) => api.updateMinutesSection(meetingId, sectionId, payload),
      onSuccess: invalidate,
    }),
    deleteSection: useMutation({
      mutationFn: (sectionId: string) =>
        api.deleteMinutesSection(meetingId, sectionId),
      onSuccess: invalidate,
    }),
    autoSave: useMutation({
      mutationFn: () => api.autoSaveMinutes(meetingId),
      onSuccess: invalidate,
    }),
    publish: useMutation({
      mutationFn: () => api.publishMinutes(meetingId),
      onSuccess: () => {
        invalidate();
        qc.invalidateQueries({
          queryKey: agendaMinutesKeys.versions(meetingId),
        });
      },
    }),
    restoreVersion: useMutation({
      mutationFn: (versionId: string) =>
        api.restoreMinutesVersion(meetingId, versionId),
      onSuccess: invalidate,
    }),
    addSpeakerNote: useMutation({
      mutationFn: ({
        sectionId,
        ...payload
      }: Parameters<typeof api.addSpeakerNote>[2] & { sectionId: string }) =>
        api.addSpeakerNote(meetingId, sectionId, payload),
      onSuccess: invalidate,
    }),
    addComment: useMutation({
      mutationFn: ({
        sectionId,
        ...payload
      }: Parameters<typeof api.addMinutesComment>[2] & { sectionId: string }) =>
        api.addMinutesComment(meetingId, sectionId, payload),
      onSuccess: invalidate,
    }),
    createPendingDecision: useMutation({
      mutationFn: (payload: Parameters<typeof api.createPendingDecision>[1]) =>
        api.createPendingDecision(meetingId, payload),
      onSuccess: () =>
        qc.invalidateQueries({
          queryKey: agendaMinutesKeys.pendingDecisions(meetingId),
        }),
    }),
    createPendingAction: useMutation({
      mutationFn: (payload: Parameters<typeof api.createPendingActionItem>[1]) =>
        api.createPendingActionItem(meetingId, payload),
      onSuccess: () =>
        qc.invalidateQueries({
          queryKey: agendaMinutesKeys.pendingActions(meetingId),
        }),
    }),
  };
}

export function useMinutesAutoSave(meetingId: string, enabled = true) {
  const { autoSave } = useMinutesMutations(meetingId);
  const setAutoSaving = useLiveMeetingStore((s) => s.setAutoSaving);
  const setLastAutoSavedAt = useLiveMeetingStore((s) => s.setLastAutoSavedAt);
  const timerRef = useRef<ReturnType<typeof setInterval> | null>(null);

  const triggerAutoSave = useCallback(async () => {
    setAutoSaving(true);
    try {
      await autoSave.mutateAsync();
      setLastAutoSavedAt(new Date().toISOString());
    } finally {
      setAutoSaving(false);
    }
  }, [autoSave, setAutoSaving, setLastAutoSavedAt]);

  useEffect(() => {
    if (!enabled || !meetingId) return;
    timerRef.current = setInterval(() => {
      void triggerAutoSave();
    }, 30000);
    return () => {
      if (timerRef.current) clearInterval(timerRef.current);
    };
  }, [enabled, meetingId, triggerAutoSave]);

  return { triggerAutoSave };
}

export function useMinutesVersions(meetingId: string) {
  return useQuery({
    queryKey: agendaMinutesKeys.versions(meetingId),
    queryFn: () => api.getMinutesVersions(meetingId),
    enabled: Boolean(meetingId),
  });
}

export function useDiscussions(meetingId: string) {
  return useQuery({
    queryKey: agendaMinutesKeys.discussions(meetingId),
    queryFn: () => api.getDiscussions(meetingId),
    enabled: Boolean(meetingId),
  });
}

export function useDiscussionMutations(meetingId: string) {
  const qc = useQueryClient();
  const invalidate = () => {
    qc.invalidateQueries({
      queryKey: agendaMinutesKeys.discussions(meetingId),
    });
    qc.invalidateQueries({ queryKey: agendaMinutesKeys.timeline(meetingId) });
  };

  return {
    create: useMutation({
      mutationFn: (payload: Parameters<typeof api.createDiscussion>[1]) =>
        api.createDiscussion(meetingId, payload),
      onSuccess: invalidate,
    }),
    update: useMutation({
      mutationFn: ({
        discussionId,
        ...payload
      }: Parameters<typeof api.updateDiscussion>[2] & {
        discussionId: string;
        status: DiscussionStatus;
      }) => api.updateDiscussion(meetingId, discussionId, payload),
      onSuccess: invalidate,
    }),
  };
}

export function useTimeline(meetingId: string) {
  return useQuery({
    queryKey: agendaMinutesKeys.timeline(meetingId),
    queryFn: () => api.getTimeline(meetingId),
    enabled: Boolean(meetingId),
    refetchInterval: 10000,
  });
}

export function usePendingFoundation(meetingId: string) {
  const decisions = useQuery({
    queryKey: agendaMinutesKeys.pendingDecisions(meetingId),
    queryFn: () => api.getPendingDecisions(meetingId),
    enabled: Boolean(meetingId),
  });
  const actions = useQuery({
    queryKey: agendaMinutesKeys.pendingActions(meetingId),
    queryFn: () => api.getPendingActionItems(meetingId),
    enabled: Boolean(meetingId),
  });
  return { decisions, actions };
}

export type { MeetingPriority };
