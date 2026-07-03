import { DecisionApprovalMode, DecisionPriority, DecisionStatus } from "@/types/decisions";

export const decisionStatusLabels: Record<DecisionStatus, string> = {
  [DecisionStatus.Draft]: "Taslak",
  [DecisionStatus.Proposed]: "Önerildi",
  [DecisionStatus.Approved]: "Onaylandı",
  [DecisionStatus.Rejected]: "Reddedildi",
  [DecisionStatus.Cancelled]: "İptal",
  [DecisionStatus.Archived]: "Arşiv",
};

export const decisionPriorityLabels: Record<DecisionPriority, string> = {
  [DecisionPriority.Low]: "Düşük",
  [DecisionPriority.Medium]: "Orta",
  [DecisionPriority.High]: "Yüksek",
  [DecisionPriority.Critical]: "Kritik",
};

export const decisionApprovalModeLabels: Record<DecisionApprovalMode, string> = {
  [DecisionApprovalMode.Single]: "Tek Onay",
  [DecisionApprovalMode.MultiLevelSequential]: "Çok Seviye (Sıralı)",
  [DecisionApprovalMode.MultiLevelParallel]: "Çok Seviye (Paralel)",
};

