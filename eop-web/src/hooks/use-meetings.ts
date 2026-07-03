"use client";

import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";

import * as meetingsApi from "@/lib/api/meetings";
import type {
  CreateMeetingPayload,
  UpdateMeetingPayload,
} from "@/types/meetings";
import {
  AttendanceRequirement,
  CalendarScope,
  CalendarView,
  InvitationStatus,
  MeetingDocumentType,
  ParticipantRole,
} from "@/types/meetings";

export const meetingKeys = {
  all: ["meetings"] as const,
  list: (page: number, search?: string) =>
    [...meetingKeys.all, "list", page, search] as const,
  detail: (id: string) => [...meetingKeys.all, "detail", id] as const,
  calendar: (scope: CalendarScope, view: CalendarView, date: string) =>
    [...meetingKeys.all, "calendar", scope, view, date] as const,
  participants: (id: string) =>
    [...meetingKeys.all, "participants", id] as const,
  documents: (id: string) => [...meetingKeys.all, "documents", id] as const,
  catalog: {
    types: ["meeting-catalog", "types"] as const,
    categories: ["meeting-catalog", "categories"] as const,
    labels: ["meeting-catalog", "labels"] as const,
    templates: ["meeting-catalog", "templates"] as const,
    rooms: ["meeting-catalog", "rooms"] as const,
  },
  users: (search?: string) => ["admin-users", search] as const,
  departments: ["admin-departments"] as const,
};

export function useMeetings(page = 1, search?: string) {
  return useQuery({
    queryKey: meetingKeys.list(page, search),
    queryFn: () => meetingsApi.getMeetings({ pageNumber: page, pageSize: 20, search }),
  });
}

export function useMeeting(id: string) {
  return useQuery({
    queryKey: meetingKeys.detail(id),
    queryFn: () => meetingsApi.getMeeting(id),
    enabled: Boolean(id),
  });
}

export function useCalendar(
  scope: CalendarScope,
  view: CalendarView,
  referenceDate: string,
) {
  return useQuery({
    queryKey: meetingKeys.calendar(scope, view, referenceDate),
    queryFn: () =>
      meetingsApi.getCalendar({ scope, view, referenceDate }),
  });
}

export function useMeetingCatalog() {
  const types = useQuery({
    queryKey: meetingKeys.catalog.types,
    queryFn: () => meetingsApi.getMeetingTypes(),
  });
  const categories = useQuery({
    queryKey: meetingKeys.catalog.categories,
    queryFn: () => meetingsApi.getMeetingCategories(),
  });
  const labels = useQuery({
    queryKey: meetingKeys.catalog.labels,
    queryFn: () => meetingsApi.getMeetingLabels(),
  });
  const templates = useQuery({
    queryKey: meetingKeys.catalog.templates,
    queryFn: () => meetingsApi.getMeetingTemplates(),
  });
  const rooms = useQuery({
    queryKey: meetingKeys.catalog.rooms,
    queryFn: () => meetingsApi.getMeetingRooms(),
  });

  return { types, categories, labels, templates, rooms };
}

export function useParticipants(meetingId: string) {
  return useQuery({
    queryKey: meetingKeys.participants(meetingId),
    queryFn: () => meetingsApi.getParticipants(meetingId),
    enabled: Boolean(meetingId),
  });
}

export function useDocuments(meetingId: string) {
  return useQuery({
    queryKey: meetingKeys.documents(meetingId),
    queryFn: () => meetingsApi.getDocuments(meetingId),
    enabled: Boolean(meetingId),
  });
}

export function useUsers(search?: string) {
  return useQuery({
    queryKey: meetingKeys.users(search),
    queryFn: () => meetingsApi.getUsers(search),
  });
}

export function useDepartments() {
  return useQuery({
    queryKey: meetingKeys.departments,
    queryFn: () => meetingsApi.getDepartments(),
  });
}

export function useCreateMeeting() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (payload: CreateMeetingPayload) =>
      meetingsApi.createMeeting(payload),
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: meetingKeys.all });
    },
  });
}

export function useUpdateMeeting(id: string) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (payload: UpdateMeetingPayload) =>
      meetingsApi.updateMeeting(id, payload),
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: meetingKeys.detail(id) });
      void queryClient.invalidateQueries({ queryKey: meetingKeys.all });
    },
  });
}

export function useDeleteMeeting() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: meetingsApi.deleteMeeting,
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: meetingKeys.all });
    },
  });
}

export function usePublishMeeting() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: meetingsApi.publishMeeting,
    onSuccess: (_, id) => {
      void queryClient.invalidateQueries({ queryKey: meetingKeys.detail(id) });
      void queryClient.invalidateQueries({ queryKey: meetingKeys.all });
    },
  });
}

export function useCancelMeeting() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: ({ id, reason }: { id: string; reason?: string }) =>
      meetingsApi.cancelMeeting(id, reason),
    onSuccess: (_, { id }) => {
      void queryClient.invalidateQueries({ queryKey: meetingKeys.detail(id) });
      void queryClient.invalidateQueries({ queryKey: meetingKeys.all });
    },
  });
}

export function useRescheduleMeeting() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: ({
      id,
      newStartAt,
      newEndAt,
    }: {
      id: string;
      newStartAt: string;
      newEndAt: string;
    }) => meetingsApi.rescheduleMeeting(id, newStartAt, newEndAt),
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: meetingKeys.all });
    },
  });
}

export function useParticipantMutations(meetingId: string) {
  const queryClient = useQueryClient();
  const invalidate = () =>
    void queryClient.invalidateQueries({
      queryKey: meetingKeys.participants(meetingId),
    });

  return {
    addUser: useMutation({
      mutationFn: ({
        userId,
        role,
        attendanceRequirement,
      }: {
        userId: string;
        role: ParticipantRole;
        attendanceRequirement: AttendanceRequirement;
      }) =>
        meetingsApi.addUserParticipant(
          meetingId,
          userId,
          role,
          attendanceRequirement,
        ),
      onSuccess: invalidate,
    }),
    addDepartment: useMutation({
      mutationFn: ({
        departmentId,
        role,
        attendanceRequirement,
      }: {
        departmentId: string;
        role: ParticipantRole;
        attendanceRequirement: AttendanceRequirement;
      }) =>
        meetingsApi.addDepartmentParticipant(
          meetingId,
          departmentId,
          role,
          attendanceRequirement,
        ),
      onSuccess: invalidate,
    }),
    addExternal: useMutation({
      mutationFn: ({
        email,
        name,
        role,
        attendanceRequirement,
      }: {
        email: string;
        name?: string;
        role: ParticipantRole;
        attendanceRequirement: AttendanceRequirement;
      }) =>
        meetingsApi.addExternalParticipant(
          meetingId,
          email,
          name,
          role,
          attendanceRequirement,
        ),
      onSuccess: invalidate,
    }),
    remove: useMutation({
      mutationFn: (participantId: string) =>
        meetingsApi.removeParticipant(meetingId, participantId),
      onSuccess: invalidate,
    }),
    respond: useMutation({
      mutationFn: ({
        participantId,
        status,
      }: {
        participantId: string;
        status: InvitationStatus;
      }) => meetingsApi.respondInvitation(meetingId, participantId, status),
      onSuccess: invalidate,
    }),
    checkIn: useMutation({
      mutationFn: (participantId: string) =>
        meetingsApi.checkInParticipant(meetingId, participantId),
      onSuccess: invalidate,
    }),
  };
}

export function useDocumentMutations(meetingId: string) {
  const queryClient = useQueryClient();
  return {
    add: useMutation({
      mutationFn: (payload: {
        documentType: MeetingDocumentType;
        fileName: string;
        contentType: string;
        sizeInBytes: number;
        storageKey: string;
      }) => meetingsApi.addDocument(meetingId, payload),
      onSuccess: () => {
        void queryClient.invalidateQueries({
          queryKey: meetingKeys.documents(meetingId),
        });
      },
    }),
    remove: useMutation({
      mutationFn: (documentId: string) =>
        meetingsApi.removeDocument(meetingId, documentId),
      onSuccess: () => {
        void queryClient.invalidateQueries({
          queryKey: meetingKeys.documents(meetingId),
        });
      },
    }),
  };
}
