import { apiClient } from "@/lib/api/client";
import type {
  CalendarEvent,
  CreateMeetingPayload,
  DepartmentListItem,
  MeetingCategoryItem,
  MeetingDetail,
  MeetingDocument,
  MeetingLabelItem,
  MeetingListItem,
  MeetingParticipant,
  MeetingRoomItem,
  MeetingTemplateItem,
  MeetingTypeItem,
  PaginatedList,
  UpdateMeetingPayload,
  UserListItem,
} from "@/types/meetings";
import {
  AttendanceRequirement,
  CalendarScope,
  CalendarView,
  InvitationStatus,
  MeetingDocumentType,
  ParticipantRole,
} from "@/types/meetings";

type PagedParams = {
  pageNumber?: number;
  pageSize?: number;
  search?: string;
};

export async function getMeetings(
  params: PagedParams = {},
): Promise<PaginatedList<MeetingListItem>> {
  const query = new URLSearchParams();
  if (params.pageNumber) query.set("pageNumber", String(params.pageNumber));
  if (params.pageSize) query.set("pageSize", String(params.pageSize));
  if (params.search) query.set("search", params.search);

  return apiClient(`/api/meetings?${query.toString()}`);
}

export async function getMeeting(id: string): Promise<MeetingDetail> {
  return apiClient(`/api/meetings/${id}`);
}

export async function createMeeting(
  payload: CreateMeetingPayload,
): Promise<string> {
  return apiClient("/api/meetings", {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export async function updateMeeting(
  id: string,
  payload: UpdateMeetingPayload,
): Promise<void> {
  return apiClient(`/api/meetings/${id}`, {
    method: "PUT",
    body: JSON.stringify(payload),
  });
}

export async function deleteMeeting(id: string): Promise<void> {
  return apiClient(`/api/meetings/${id}`, { method: "DELETE" });
}

export async function publishMeeting(id: string): Promise<void> {
  return apiClient(`/api/meetings/${id}/publish`, { method: "POST" });
}

export async function cancelMeeting(
  id: string,
  reason?: string,
): Promise<void> {
  return apiClient(`/api/meetings/${id}/cancel`, {
    method: "POST",
    body: JSON.stringify({ reason }),
  });
}

export async function rescheduleMeeting(
  id: string,
  newStartAt: string,
  newEndAt: string,
): Promise<string> {
  return apiClient(`/api/meetings/${id}/reschedule`, {
    method: "POST",
    body: JSON.stringify({ newStartAt, newEndAt }),
  });
}

export async function getCalendar(params: {
  scope: CalendarScope;
  view: CalendarView;
  referenceDate: string;
}): Promise<CalendarEvent[]> {
  const query = new URLSearchParams({
    scope: String(params.scope),
    view: String(params.view),
    referenceDate: params.referenceDate,
  });
  return apiClient(`/api/meetings/calendar?${query.toString()}`);
}

export async function getMeetingTypes(
  pageSize = 100,
): Promise<PaginatedList<MeetingTypeItem>> {
  return apiClient(`/api/meetings/catalog/types?pageSize=${pageSize}`);
}

export async function getMeetingCategories(
  pageSize = 100,
): Promise<PaginatedList<MeetingCategoryItem>> {
  return apiClient(`/api/meetings/catalog/categories?pageSize=${pageSize}`);
}

export async function getMeetingLabels(
  pageSize = 100,
): Promise<PaginatedList<MeetingLabelItem>> {
  return apiClient(`/api/meetings/catalog/labels?pageSize=${pageSize}`);
}

export async function getMeetingTemplates(
  pageSize = 100,
): Promise<PaginatedList<MeetingTemplateItem>> {
  return apiClient(`/api/meetings/catalog/templates?pageSize=${pageSize}`);
}

export async function getMeetingRooms(
  pageSize = 100,
): Promise<PaginatedList<MeetingRoomItem>> {
  return apiClient(`/api/meetings/catalog/rooms?pageSize=${pageSize}`);
}

export async function getParticipants(
  meetingId: string,
): Promise<MeetingParticipant[]> {
  return apiClient(`/api/meetings/${meetingId}/participants`);
}

export async function addUserParticipant(
  meetingId: string,
  userId: string,
  role: ParticipantRole,
  attendanceRequirement: AttendanceRequirement,
): Promise<string> {
  return apiClient(`/api/meetings/${meetingId}/participants/users`, {
    method: "POST",
    body: JSON.stringify({ userId, role, attendanceRequirement }),
  });
}

export async function addDepartmentParticipant(
  meetingId: string,
  departmentId: string,
  role: ParticipantRole,
  attendanceRequirement: AttendanceRequirement,
): Promise<string> {
  return apiClient(`/api/meetings/${meetingId}/participants/departments`, {
    method: "POST",
    body: JSON.stringify({ departmentId, role, attendanceRequirement }),
  });
}

export async function addExternalParticipant(
  meetingId: string,
  email: string,
  name: string | undefined,
  role: ParticipantRole,
  attendanceRequirement: AttendanceRequirement,
): Promise<string> {
  return apiClient(`/api/meetings/${meetingId}/participants/external`, {
    method: "POST",
    body: JSON.stringify({ email, name, role, attendanceRequirement }),
  });
}

export async function removeParticipant(
  meetingId: string,
  participantId: string,
): Promise<void> {
  return apiClient(`/api/meetings/${meetingId}/participants/${participantId}`, {
    method: "DELETE",
  });
}

export async function respondInvitation(
  meetingId: string,
  participantId: string,
  status: InvitationStatus,
): Promise<void> {
  return apiClient(
    `/api/meetings/${meetingId}/participants/${participantId}/respond`,
    {
      method: "POST",
      body: JSON.stringify({ status }),
    },
  );
}

export async function checkInParticipant(
  meetingId: string,
  participantId: string,
): Promise<void> {
  return apiClient(
    `/api/meetings/${meetingId}/participants/${participantId}/check-in`,
    { method: "POST" },
  );
}

export async function getDocuments(
  meetingId: string,
): Promise<MeetingDocument[]> {
  return apiClient(`/api/meetings/${meetingId}/documents`);
}

export async function addDocument(
  meetingId: string,
  payload: {
    documentType: MeetingDocumentType;
    fileName: string;
    contentType: string;
    sizeInBytes: number;
    storageKey: string;
    storedFileId?: string;
  },
): Promise<string> {
  return apiClient(`/api/meetings/${meetingId}/documents`, {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export async function removeDocument(
  meetingId: string,
  documentId: string,
): Promise<void> {
  return apiClient(`/api/meetings/${meetingId}/documents/${documentId}`, {
    method: "DELETE",
  });
}

export async function getUsers(
  search?: string,
): Promise<PaginatedList<UserListItem>> {
  const query = new URLSearchParams({ pageSize: "50" });
  if (search) query.set("search", search);
  return apiClient(`/api/admin/users?${query.toString()}`);
}

export async function getDepartments(): Promise<
  PaginatedList<DepartmentListItem>
> {
  return apiClient("/api/admin/organization/departments?pageSize=100");
}
