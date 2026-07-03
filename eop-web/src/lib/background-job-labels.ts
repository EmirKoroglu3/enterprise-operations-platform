import {

  BackgroundJobDefinitionStatus,

  BackgroundJobExecutionState,

  BackgroundJobPriority,

  BackgroundJobRetryBackoffType,

  BackgroundJobScheduleType,

  BackgroundJobSourceType,

} from "@/types/background-jobs";



export const backgroundJobDefinitionStatusLabels: Record<BackgroundJobDefinitionStatus, string> = {

  [BackgroundJobDefinitionStatus.Draft]: "Taslak",

  [BackgroundJobDefinitionStatus.Active]: "Aktif",

  [BackgroundJobDefinitionStatus.Inactive]: "Pasif",

  [BackgroundJobDefinitionStatus.Archived]: "Arşiv",

};



export const backgroundJobScheduleTypeLabels: Record<BackgroundJobScheduleType, string> = {

  [BackgroundJobScheduleType.OneTime]: "Tek Seferlik",

  [BackgroundJobScheduleType.Delayed]: "Gecikmeli",

  [BackgroundJobScheduleType.Recurring]: "Tekrarlayan",

  [BackgroundJobScheduleType.Cron]: "Cron",

};



export const backgroundJobExecutionStateLabels: Record<BackgroundJobExecutionState, string> = {

  [BackgroundJobExecutionState.Pending]: "Bekliyor",

  [BackgroundJobExecutionState.Queued]: "Kuyrukta",

  [BackgroundJobExecutionState.Running]: "Çalışıyor",

  [BackgroundJobExecutionState.Succeeded]: "Başarılı",

  [BackgroundJobExecutionState.Failed]: "Hatalı",

  [BackgroundJobExecutionState.Cancelled]: "İptal",

  [BackgroundJobExecutionState.Retrying]: "Yeniden Deneniyor",

  [BackgroundJobExecutionState.DeadLettered]: "Ölü Mektup",

};



export const backgroundJobRetryBackoffTypeLabels: Record<BackgroundJobRetryBackoffType, string> = {

  [BackgroundJobRetryBackoffType.Fixed]: "Sabit",

  [BackgroundJobRetryBackoffType.Linear]: "Doğrusal",

  [BackgroundJobRetryBackoffType.Exponential]: "Üstel",

};



export const backgroundJobSourceTypeLabels: Record<BackgroundJobSourceType, string> = {

  [BackgroundJobSourceType.Manual]: "Manuel",

  [BackgroundJobSourceType.Workflow]: "İş Akışı",

  [BackgroundJobSourceType.System]: "Sistem",

  [BackgroundJobSourceType.Scheduled]: "Zamanlanmış",

};



export const backgroundJobPriorityLabels: Record<BackgroundJobPriority, string> = {

  [BackgroundJobPriority.Low]: "Düşük",

  [BackgroundJobPriority.Normal]: "Normal",

  [BackgroundJobPriority.High]: "Yüksek",

  [BackgroundJobPriority.Critical]: "Kritik",

};



export function backgroundJobExecutionBadgeVariant(

  state: BackgroundJobExecutionState,

): "default" | "secondary" | "destructive" | "outline" {

  switch (state) {

    case BackgroundJobExecutionState.Succeeded:

      return "default";

    case BackgroundJobExecutionState.Running:

    case BackgroundJobExecutionState.Retrying:

    case BackgroundJobExecutionState.Queued:

      return "secondary";

    case BackgroundJobExecutionState.Failed:

    case BackgroundJobExecutionState.DeadLettered:

    case BackgroundJobExecutionState.Cancelled:

      return "destructive";

    default:

      return "outline";

  }

}



export function backgroundJobPriorityBadgeVariant(

  priority: BackgroundJobPriority,

): "default" | "secondary" | "destructive" | "outline" {

  switch (priority) {

    case BackgroundJobPriority.Critical:

    case BackgroundJobPriority.High:

      return "destructive";

    case BackgroundJobPriority.Normal:

      return "secondary";

    default:

      return "outline";

  }

}


