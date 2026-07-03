import {
  MicrosoftConnectionStatus,
  MicrosoftMailQueueStatus,
  MicrosoftProviderHealthStatus,
  MicrosoftProviderKind,
  MicrosoftSyncStatus,
} from "@/types/microsoft";

export const microsoftProviderLabels: Record<MicrosoftProviderKind, string> = {
  [MicrosoftProviderKind.Graph]: "Graph",
  [MicrosoftProviderKind.Teams]: "Teams",
  [MicrosoftProviderKind.Outlook]: "Outlook",
  [MicrosoftProviderKind.Exchange]: "Exchange",
  [MicrosoftProviderKind.SharePoint]: "SharePoint",
  [MicrosoftProviderKind.OneDrive]: "OneDrive",
};

export const microsoftConnectionStatusLabels: Record<MicrosoftConnectionStatus, string> = {
  [MicrosoftConnectionStatus.Disconnected]: "Bağlı Değil",
  [MicrosoftConnectionStatus.Connected]: "Bağlı",
  [MicrosoftConnectionStatus.Expired]: "Süresi Doldu",
  [MicrosoftConnectionStatus.Error]: "Hata",
};

export const microsoftSyncStatusLabels: Record<MicrosoftSyncStatus, string> = {
  [MicrosoftSyncStatus.Pending]: "Bekliyor",
  [MicrosoftSyncStatus.Running]: "Çalışıyor",
  [MicrosoftSyncStatus.Completed]: "Tamamlandı",
  [MicrosoftSyncStatus.Failed]: "Başarısız",
  [MicrosoftSyncStatus.Cancelled]: "İptal",
};

export const microsoftHealthStatusLabels: Record<MicrosoftProviderHealthStatus, string> = {
  [MicrosoftProviderHealthStatus.Unknown]: "Bilinmiyor",
  [MicrosoftProviderHealthStatus.Healthy]: "Sağlıklı",
  [MicrosoftProviderHealthStatus.Degraded]: "Düşük Performans",
  [MicrosoftProviderHealthStatus.Unhealthy]: "Sorunlu",
};

export const microsoftMailStatusLabels: Record<MicrosoftMailQueueStatus, string> = {
  [MicrosoftMailQueueStatus.Pending]: "Bekliyor",
  [MicrosoftMailQueueStatus.Sending]: "Gönderiliyor",
  [MicrosoftMailQueueStatus.Sent]: "Gönderildi",
  [MicrosoftMailQueueStatus.Failed]: "Başarısız",
};
