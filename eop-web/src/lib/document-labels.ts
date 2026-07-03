import {
  DocumentAuditAction,
  DocumentCheckoutState,
  DocumentPreviewType,
  DocumentRelatedModule,
  DocumentShareLinkStatus,
} from "@/types/documents";

export const documentCheckoutStateLabels: Record<DocumentCheckoutState, string> = {
  [DocumentCheckoutState.Available]: "Müsait",
  [DocumentCheckoutState.CheckedOut]: "Çıkış Yapıldı",
  [DocumentCheckoutState.Locked]: "Kilitli",
};

export const documentRelatedModuleLabels: Record<DocumentRelatedModule, string> = {
  [DocumentRelatedModule.System]: "Sistem",
  [DocumentRelatedModule.Meetings]: "Toplantılar",
  [DocumentRelatedModule.Agenda]: "Gündem",
  [DocumentRelatedModule.Minutes]: "Tutanaklar",
  [DocumentRelatedModule.Decisions]: "Kararlar",
  [DocumentRelatedModule.Tasks]: "Görevler",
  [DocumentRelatedModule.Workflows]: "İş Akışları",
  [DocumentRelatedModule.Notifications]: "Bildirimler",
  [DocumentRelatedModule.Administration]: "Yönetim",
};

export const documentAuditActionLabels: Record<DocumentAuditAction, string> = {
  [DocumentAuditAction.Upload]: "Yükleme",
  [DocumentAuditAction.Download]: "İndirme",
  [DocumentAuditAction.Edit]: "Düzenleme",
  [DocumentAuditAction.Delete]: "Silme",
  [DocumentAuditAction.Restore]: "Geri Yükleme",
  [DocumentAuditAction.Share]: "Paylaşım",
  [DocumentAuditAction.VersionChange]: "Versiyon",
  [DocumentAuditAction.Checkout]: "Çıkış",
  [DocumentAuditAction.Checkin]: "Giriş",
  [DocumentAuditAction.Lock]: "Kilitleme",
  [DocumentAuditAction.Unlock]: "Kilit Açma",
};

export const documentPreviewTypeLabels: Record<DocumentPreviewType, string> = {
  [DocumentPreviewType.Pdf]: "PDF",
  [DocumentPreviewType.Image]: "Görsel",
  [DocumentPreviewType.Office]: "Office",
  [DocumentPreviewType.Unsupported]: "Desteklenmiyor",
};

export const documentShareStatusLabels: Record<DocumentShareLinkStatus, string> = {
  [DocumentShareLinkStatus.Active]: "Aktif",
  [DocumentShareLinkStatus.Expired]: "Süresi Doldu",
  [DocumentShareLinkStatus.Revoked]: "İptal",
  [DocumentShareLinkStatus.Exhausted]: "Limit Doldu",
};

export function formatFileSize(bytes: number): string {
  if (bytes < 1024) return `${bytes} B`;
  if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`;
  if (bytes < 1024 * 1024 * 1024) return `${(bytes / (1024 * 1024)).toFixed(1)} MB`;
  return `${(bytes / (1024 * 1024 * 1024)).toFixed(1)} GB`;
}
