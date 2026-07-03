import {
  NotificationChannelType,
  NotificationDeliveryMode,
  NotificationInboxState,
  NotificationPriority,
  NotificationSourceModule,
  NotificationStatus,
  NotificationDeliveryStatus,
} from "@/types/notifications";

export const notificationPriorityLabels: Record<NotificationPriority, string> = {
  [NotificationPriority.Low]: "Düşük",
  [NotificationPriority.Normal]: "Normal",
  [NotificationPriority.High]: "Yüksek",
  [NotificationPriority.Critical]: "Kritik",
};

export const notificationStatusLabels: Record<NotificationStatus, string> = {
  [NotificationStatus.Draft]: "Taslak",
  [NotificationStatus.Pending]: "Bekliyor",
  [NotificationStatus.Scheduled]: "Zamanlandı",
  [NotificationStatus.Delivering]: "Gönderiliyor",
  [NotificationStatus.Delivered]: "Teslim Edildi",
  [NotificationStatus.PartiallyDelivered]: "Kısmen Teslim",
  [NotificationStatus.Failed]: "Başarısız",
  [NotificationStatus.Cancelled]: "İptal",
};

export const notificationInboxStateLabels: Record<NotificationInboxState, string> = {
  [NotificationInboxState.Unread]: "Okunmadı",
  [NotificationInboxState.Read]: "Okundu",
  [NotificationInboxState.Archived]: "Arşiv",
  [NotificationInboxState.Snoozed]: "Ertelendi",
};

export const notificationChannelLabels: Record<NotificationChannelType, string> = {
  [NotificationChannelType.InApp]: "Uygulama İçi",
  [NotificationChannelType.Email]: "E-posta",
  [NotificationChannelType.SignalR]: "Anlık (SignalR)",
  [NotificationChannelType.Teams]: "Microsoft Teams",
  [NotificationChannelType.Sms]: "SMS",
  [NotificationChannelType.Push]: "Push",
  [NotificationChannelType.Webhook]: "Webhook",
};

export const notificationSourceModuleLabels: Record<NotificationSourceModule, string> = {
  [NotificationSourceModule.System]: "Sistem",
  [NotificationSourceModule.Meetings]: "Toplantılar",
  [NotificationSourceModule.Agenda]: "Gündem",
  [NotificationSourceModule.Minutes]: "Tutanaklar",
  [NotificationSourceModule.Decisions]: "Kararlar",
  [NotificationSourceModule.Tasks]: "Görevler",
  [NotificationSourceModule.Workflows]: "İş Akışları",
  [NotificationSourceModule.BackgroundJobs]: "Arka Plan İşleri",
  [NotificationSourceModule.Administration]: "Yönetim",
};

export const notificationDeliveryModeLabels: Record<NotificationDeliveryMode, string> = {
  [NotificationDeliveryMode.Instant]: "Anında",
  [NotificationDeliveryMode.Digest]: "Özet",
  [NotificationDeliveryMode.Scheduled]: "Zamanlanmış",
};

export const notificationDeliveryStatusLabels: Record<NotificationDeliveryStatus, string> = {
  [NotificationDeliveryStatus.Pending]: "Bekliyor",
  [NotificationDeliveryStatus.Queued]: "Kuyrukta",
  [NotificationDeliveryStatus.Sending]: "Gönderiliyor",
  [NotificationDeliveryStatus.Delivered]: "Teslim Edildi",
  [NotificationDeliveryStatus.Failed]: "Başarısız",
  [NotificationDeliveryStatus.Skipped]: "Atlandı",
  [NotificationDeliveryStatus.Retrying]: "Yeniden Deneniyor",
};

export function notificationPriorityBadgeVariant(
  priority: NotificationPriority,
): "default" | "secondary" | "destructive" | "outline" {
  switch (priority) {
    case NotificationPriority.Critical:
      return "destructive";
    case NotificationPriority.High:
      return "default";
    case NotificationPriority.Low:
      return "outline";
    default:
      return "secondary";
  }
}

export const workingDayOptions = [
  { bit: 1, label: "Paz" },
  { bit: 2, label: "Pzt" },
  { bit: 4, label: "Sal" },
  { bit: 8, label: "Çar" },
  { bit: 16, label: "Per" },
  { bit: 32, label: "Cum" },
  { bit: 64, label: "Cmt" },
];
