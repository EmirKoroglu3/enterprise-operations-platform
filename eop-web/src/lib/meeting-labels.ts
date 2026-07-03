import {
  AttendanceRequirement,
  CalendarScope,
  CalendarView,
  InvitationStatus,
  MeetingDocumentType,
  MeetingFormat,
  MeetingPriority,
  MeetingScope,
  MeetingStatus,
  ParticipantRole,
  ParticipantSource,
} from "@/types/meetings";

export const meetingStatusLabels: Record<MeetingStatus, string> = {
  [MeetingStatus.Draft]: "Taslak",
  [MeetingStatus.Published]: "Yayınlandı",
  [MeetingStatus.Cancelled]: "İptal",
  [MeetingStatus.Completed]: "Tamamlandı",
  [MeetingStatus.Rescheduled]: "Yeniden Planlandı",
};

export const meetingPriorityLabels: Record<MeetingPriority, string> = {
  [MeetingPriority.Low]: "Düşük",
  [MeetingPriority.Medium]: "Orta",
  [MeetingPriority.High]: "Yüksek",
  [MeetingPriority.Critical]: "Kritik",
};

export const meetingFormatLabels: Record<MeetingFormat, string> = {
  [MeetingFormat.Physical]: "Fiziksel",
  [MeetingFormat.Online]: "Çevrimiçi",
  [MeetingFormat.Hybrid]: "Hibrit",
};

export const meetingScopeLabels: Record<MeetingScope, string> = {
  [MeetingScope.Internal]: "Dahili",
  [MeetingScope.External]: "Harici",
};

export const participantRoleLabels: Record<ParticipantRole, string> = {
  [ParticipantRole.Organizer]: "Organizatör",
  [ParticipantRole.Coordinator]: "Koordinatör",
  [ParticipantRole.Reporter]: "Raportör",
  [ParticipantRole.Participant]: "Katılımcı",
  [ParticipantRole.Guest]: "Misafir",
};

export const attendanceRequirementLabels: Record<AttendanceRequirement, string> = {
  [AttendanceRequirement.Required]: "Zorunlu",
  [AttendanceRequirement.Optional]: "İsteğe Bağlı",
};

export const invitationStatusLabels: Record<InvitationStatus, string> = {
  [InvitationStatus.Pending]: "Bekliyor",
  [InvitationStatus.Accepted]: "Kabul",
  [InvitationStatus.Rejected]: "Red",
  [InvitationStatus.Tentative]: "Belirsiz",
};

export const participantSourceLabels: Record<ParticipantSource, string> = {
  [ParticipantSource.User]: "Kullanıcı",
  [ParticipantSource.Department]: "Departman",
  [ParticipantSource.Role]: "Rol",
  [ParticipantSource.External]: "Harici",
};

export const documentTypeLabels: Record<MeetingDocumentType, string> = {
  [MeetingDocumentType.Attachment]: "Ek",
  [MeetingDocumentType.Reference]: "Referans",
  [MeetingDocumentType.PreRead]: "Ön Okuma",
};

export const calendarScopeLabels: Record<CalendarScope, string> = {
  [CalendarScope.Personal]: "Kişisel",
  [CalendarScope.Department]: "Departman",
  [CalendarScope.Company]: "Şirket",
};

export const calendarViewLabels: Record<CalendarView, string> = {
  [CalendarView.Month]: "Aylık",
  [CalendarView.Week]: "Haftalık",
  [CalendarView.Day]: "Günlük",
};

export function statusBadgeVariant(
  status: MeetingStatus,
): "default" | "secondary" | "destructive" | "outline" {
  switch (status) {
    case MeetingStatus.Published:
      return "default";
    case MeetingStatus.Draft:
      return "secondary";
    case MeetingStatus.Cancelled:
      return "destructive";
    default:
      return "outline";
  }
}

export function priorityBadgeVariant(
  priority: MeetingPriority,
): "default" | "secondary" | "destructive" | "outline" {
  switch (priority) {
    case MeetingPriority.Critical:
      return "destructive";
    case MeetingPriority.High:
      return "default";
    case MeetingPriority.Medium:
      return "secondary";
    default:
      return "outline";
  }
}
