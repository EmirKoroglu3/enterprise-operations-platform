import {
  AuditAction,
  NotificationTemplateType,
  OrganizationEntityStatus,
  RoleScope,
  SettingCategory,
  TenantPlanType,
  TenantStatus,
  UserStatus,
} from "@/types/admin";

export const userStatusLabels: Record<UserStatus, string> = {
  [UserStatus.Invited]: "Davetli",
  [UserStatus.Active]: "Aktif",
  [UserStatus.Locked]: "Kilitli",
  [UserStatus.Deactivated]: "Devre dışı",
};

export const roleScopeLabels: Record<RoleScope, string> = {
  [RoleScope.TenantWide]: "Tenant geneli",
  [RoleScope.DepartmentScoped]: "Departman kapsamlı",
};

export const tenantStatusLabels: Record<TenantStatus, string> = {
  [TenantStatus.Provisioning]: "Hazırlanıyor",
  [TenantStatus.Active]: "Aktif",
  [TenantStatus.Suspended]: "Askıda",
  [TenantStatus.Deactivated]: "Devre dışı",
  [TenantStatus.Purged]: "Silinmiş",
};

export const tenantPlanLabels: Record<TenantPlanType, string> = {
  [TenantPlanType.Free]: "Ücretsiz",
  [TenantPlanType.Standard]: "Standart",
  [TenantPlanType.Enterprise]: "Kurumsal",
  [TenantPlanType.Custom]: "Özel",
};

export const settingCategoryLabels: Record<SettingCategory, string> = {
  [SettingCategory.Security]: "Güvenlik",
  [SettingCategory.Authentication]: "Kimlik doğrulama",
  [SettingCategory.Notifications]: "Bildirimler",
  [SettingCategory.Email]: "E-posta",
  [SettingCategory.PasswordPolicy]: "Parola politikası",
  [SettingCategory.SessionPolicy]: "Oturum politikası",
  [SettingCategory.FileUpload]: "Dosya limitleri",
  [SettingCategory.Branding]: "Marka",
  [SettingCategory.Localization]: "Yerelleştirme",
  [SettingCategory.WorkingHours]: "Çalışma saatleri",
};

export const auditActionLabels: Record<AuditAction, string> = {
  [AuditAction.Created]: "Oluşturuldu",
  [AuditAction.Updated]: "Güncellendi",
  [AuditAction.Deleted]: "Silindi",
  [AuditAction.Restored]: "Geri yüklendi",
  [AuditAction.StatusChanged]: "Durum değişti",
  [AuditAction.PermissionChanged]: "İzin değişti",
  [AuditAction.Login]: "Giriş",
  [AuditAction.Logout]: "Çıkış",
  [AuditAction.LoginFailed]: "Başarısız giriş",
  [AuditAction.PasswordChanged]: "Parola değişti",
};

export const notificationTemplateTypeLabels: Record<NotificationTemplateType, string> = {
  [NotificationTemplateType.Email]: "E-posta",
  [NotificationTemplateType.System]: "Sistem",
  [NotificationTemplateType.Teams]: "Teams",
  [NotificationTemplateType.Webhook]: "Webhook",
};

export const organizationStatusLabels: Record<OrganizationEntityStatus, string> = {
  [OrganizationEntityStatus.Active]: "Aktif",
  [OrganizationEntityStatus.Inactive]: "Pasif",
};

export function formatBytes(bytes: number): string {
  if (bytes < 1024) return `${bytes} B`;
  if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`;
  if (bytes < 1024 * 1024 * 1024) return `${(bytes / (1024 * 1024)).toFixed(1)} MB`;
  return `${(bytes / (1024 * 1024 * 1024)).toFixed(2)} GB`;
}
