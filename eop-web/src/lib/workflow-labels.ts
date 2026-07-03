import {
  WorkflowApprovalDecision,
  WorkflowEventType,
  WorkflowLifecycleState,
  WorkflowRunStatus,
} from "@/types/workflows";

export const workflowLifecycleStateLabels: Record<WorkflowLifecycleState, string> = {
  [WorkflowLifecycleState.Draft]: "Taslak",
  [WorkflowLifecycleState.Published]: "Yayınlandı",
  [WorkflowLifecycleState.Archived]: "Arşiv",
};

export const workflowRunStatusLabels: Record<WorkflowRunStatus, string> = {
  [WorkflowRunStatus.NotStarted]: "Başlamadı",
  [WorkflowRunStatus.Running]: "Çalışıyor",
  [WorkflowRunStatus.Paused]: "Duraklatıldı",
  [WorkflowRunStatus.Cancelled]: "İptal",
  [WorkflowRunStatus.Completed]: "Tamamlandı",
  [WorkflowRunStatus.Failed]: "Hatalı",
};

export const workflowApprovalDecisionLabels: Record<WorkflowApprovalDecision, string> = {
  [WorkflowApprovalDecision.Pending]: "Bekliyor",
  [WorkflowApprovalDecision.Approved]: "Onaylandı",
  [WorkflowApprovalDecision.Rejected]: "Reddedildi",
  [WorkflowApprovalDecision.AutoApproved]: "Otomatik Onay",
  [WorkflowApprovalDecision.AutoRejected]: "Otomatik Red",
};

export const workflowEventTypeLabels: Record<WorkflowEventType, string> = {
  [WorkflowEventType.Started]: "Başladı",
  [WorkflowEventType.Resumed]: "Devam Etti",
  [WorkflowEventType.Paused]: "Duraklatıldı",
  [WorkflowEventType.Cancelled]: "İptal",
  [WorkflowEventType.Completed]: "Tamamlandı",
  [WorkflowEventType.Failed]: "Hata",
  [WorkflowEventType.StepEntered]: "Adıma Girildi",
  [WorkflowEventType.StepExited]: "Adımdan Çıkıldı",
  [WorkflowEventType.Assigned]: "Atandı",
  [WorkflowEventType.Approved]: "Onaylandı",
  [WorkflowEventType.Rejected]: "Reddedildi",
  [WorkflowEventType.Escalated]: "Yükseltildi",
  [WorkflowEventType.ReminderSent]: "Hatırlatma",
  [WorkflowEventType.Timeout]: "Zaman Aşımı",
  [WorkflowEventType.AutoApproval]: "Otomatik Onay",
  [WorkflowEventType.AutoReject]: "Otomatik Red",
};

export function workflowRunBadgeVariant(
  status: WorkflowRunStatus,
): "default" | "secondary" | "destructive" | "outline" {
  switch (status) {
    case WorkflowRunStatus.Completed:
      return "default";
    case WorkflowRunStatus.Running:
    case WorkflowRunStatus.Paused:
      return "secondary";
    case WorkflowRunStatus.Failed:
    case WorkflowRunStatus.Cancelled:
      return "destructive";
    default:
      return "outline";
  }
}
