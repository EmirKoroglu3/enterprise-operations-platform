import {
  CalendarViewMode,
  SlaEscalationLevel,
  TaskAssignmentRequestStatus,
  WorkTaskActivityType,
  WorkTaskAssigneeRole,
  WorkTaskDependencyType,
  WorkTaskPriority,
  WorkTaskSource,
  WorkTaskStatus,
} from "@/types/tasks";

export const taskStatusLabels: Record<WorkTaskStatus, string> = {
  [WorkTaskStatus.Draft]: "Taslak",
  [WorkTaskStatus.Todo]: "Yapılacak",
  [WorkTaskStatus.InProgress]: "Devam Ediyor",
  [WorkTaskStatus.Blocked]: "Engellendi",
  [WorkTaskStatus.OnHold]: "Beklemede",
  [WorkTaskStatus.Done]: "Tamamlandı",
  [WorkTaskStatus.Cancelled]: "İptal",
};

export const taskPriorityLabels: Record<WorkTaskPriority, string> = {
  [WorkTaskPriority.Low]: "Düşük",
  [WorkTaskPriority.Medium]: "Orta",
  [WorkTaskPriority.High]: "Yüksek",
  [WorkTaskPriority.Critical]: "Kritik",
};

export const taskSourceLabels: Record<WorkTaskSource, string> = {
  [WorkTaskSource.Manual]: "Manuel",
  [WorkTaskSource.MeetingMinutes]: "Toplantı Tutanağı",
  [WorkTaskSource.Decision]: "Karar",
  [WorkTaskSource.PendingActionItem]: "Bekleyen Aksiyon",
};

export const taskAssigneeRoleLabels: Record<WorkTaskAssigneeRole, string> = {
  [WorkTaskAssigneeRole.Assignee]: "Atanan",
  [WorkTaskAssigneeRole.Responsible]: "Sorumlu",
  [WorkTaskAssigneeRole.Watcher]: "İzleyici",
  [WorkTaskAssigneeRole.Follower]: "Takipçi",
};

export const taskDependencyTypeLabels: Record<WorkTaskDependencyType, string> = {
  [WorkTaskDependencyType.Blocks]: "Engelliyor",
  [WorkTaskDependencyType.BlockedBy]: "Engelleniyor",
  [WorkTaskDependencyType.Related]: "İlişkili",
};

export const taskActivityTypeLabels: Record<WorkTaskActivityType, string> = {
  [WorkTaskActivityType.Created]: "Oluşturuldu",
  [WorkTaskActivityType.Updated]: "Güncellendi",
  [WorkTaskActivityType.Assigned]: "Atandı",
  [WorkTaskActivityType.StatusChanged]: "Durum Değişti",
  [WorkTaskActivityType.Completed]: "Tamamlandı",
  [WorkTaskActivityType.Reopened]: "Yeniden Açıldı",
  [WorkTaskActivityType.Deleted]: "Silindi",
  [WorkTaskActivityType.Commented]: "Yorum",
  [WorkTaskActivityType.AttachmentAdded]: "Ek Eklendi",
  [WorkTaskActivityType.ProgressUpdated]: "İlerleme Güncellendi",
};

export const slaEscalationLabels: Record<SlaEscalationLevel, string> = {
  [SlaEscalationLevel.None]: "Yok",
  [SlaEscalationLevel.Warning]: "Uyarı",
  [SlaEscalationLevel.Escalated]: "Eskale",
};

export const calendarViewModeLabels: Record<CalendarViewMode, string> = {
  [CalendarViewMode.Day]: "Gün",
  [CalendarViewMode.Week]: "Hafta",
  [CalendarViewMode.Month]: "Ay",
  [CalendarViewMode.Timeline]: "Zaman Çizelgesi",
};

export const taskAssignmentRequestStatusLabels: Record<TaskAssignmentRequestStatus, string> = {
  [TaskAssignmentRequestStatus.Pending]: "Bekliyor",
  [TaskAssignmentRequestStatus.Approved]: "Onaylandı",
  [TaskAssignmentRequestStatus.Rejected]: "Reddedildi",
  [TaskAssignmentRequestStatus.Cancelled]: "İptal",
};

export function taskStatusBadgeVariant(
  status: WorkTaskStatus,
): "default" | "secondary" | "destructive" | "outline" {
  switch (status) {
    case WorkTaskStatus.Done:
      return "default";
    case WorkTaskStatus.InProgress:
      return "secondary";
    case WorkTaskStatus.Blocked:
    case WorkTaskStatus.Cancelled:
      return "destructive";
    default:
      return "outline";
  }
}

export function taskPriorityBadgeVariant(
  priority: WorkTaskPriority,
): "default" | "secondary" | "destructive" | "outline" {
  switch (priority) {
    case WorkTaskPriority.Critical:
    case WorkTaskPriority.High:
      return "destructive";
    case WorkTaskPriority.Medium:
      return "secondary";
    default:
      return "outline";
  }
}
