export type PaginatedList<T> = {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
};

export enum UserStatus {
  Invited = 0,
  Active = 1,
  Locked = 2,
  Deactivated = 3,
}

export enum RoleScope {
  TenantWide = 0,
  DepartmentScoped = 1,
}

export enum TenantStatus {
  Provisioning = 0,
  Active = 1,
  Suspended = 2,
  Deactivated = 3,
  Purged = 4,
}

export enum TenantPlanType {
  Free = 0,
  Standard = 1,
  Enterprise = 2,
  Custom = 3,
}

export enum SettingCategory {
  Security = 0,
  Authentication = 1,
  Notifications = 2,
  Email = 3,
  PasswordPolicy = 4,
  SessionPolicy = 5,
  FileUpload = 6,
  Branding = 7,
  Localization = 8,
  WorkingHours = 9,
}

export enum AuditAction {
  Created = 0,
  Updated = 1,
  Deleted = 2,
  Restored = 3,
  StatusChanged = 4,
  PermissionChanged = 5,
  Login = 6,
  Logout = 7,
  LoginFailed = 8,
  PasswordChanged = 9,
}

export enum NotificationTemplateType {
  Email = 0,
  System = 1,
  Teams = 2,
  Webhook = 3,
}

export enum OrganizationEntityStatus {
  Active = 0,
  Inactive = 1,
}

export type UserListItem = {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  status: UserStatus;
  lastLoginAt?: string | null;
  preferredLanguage: string;
  timeZone: string;
};

export type UserDetail = {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  status: UserStatus;
  avatarUrl?: string | null;
  preferredLanguage: string;
  timeZone: string;
  lastLoginAt?: string | null;
  mustChangePassword: boolean;
  roles: string[];
};

export type CreateUserPayload = {
  email: string;
  firstName: string;
  lastName: string;
  password: string;
  status?: UserStatus;
};

export type UpdateUserPayload = {
  firstName: string;
  lastName: string;
  status: UserStatus;
  preferredLanguage: string;
  timeZone: string;
  avatarUrl?: string | null;
};

export type UserLoginHistory = {
  id: string;
  succeeded: boolean;
  ipAddress?: string | null;
  failureReason?: string | null;
  occurredAt: string;
};

export type UserSession = {
  id: string;
  ipAddress?: string | null;
  userAgent?: string | null;
  startedAt: string;
  expiresAt: string;
  isActive: boolean;
};

export type RoleListItem = {
  id: string;
  name: string;
  description?: string | null;
  isSystem: boolean;
  scope: RoleScope;
  permissionCount: number;
};

export type RoleDetail = {
  id: string;
  name: string;
  description?: string | null;
  isSystem: boolean;
  scope: RoleScope;
  permissions: string[];
};

export type CreateRolePayload = {
  name: string;
  description?: string | null;
  scope?: RoleScope;
};

export type UpdateRolePayload = {
  description?: string | null;
};

export type CloneRolePayload = {
  newName: string;
};

export type AssignRolePermissionsPayload = {
  permissionIds: string[];
};

export type PermissionListItem = {
  id: string;
  code: string;
  module: string;
  resource: string;
  action: string;
  category: string;
  description: string;
};

export type PermissionMatrixRow = {
  roleId: string;
  roleName: string;
  permissions: Record<string, boolean>;
};

export type PermissionMatrix = {
  permissionCodes: string[];
  rows: PermissionMatrixRow[];
};

export type PermissionGroupListItem = {
  id: string;
  name: string;
  code: string;
  permissionCount: number;
};

export type CreatePermissionPayload = {
  code: string;
  module: string;
  resource: string;
  action: string;
  description: string;
  category?: string | null;
};

export type CreatePermissionGroupPayload = {
  name: string;
  code: string;
  description?: string | null;
  permissionIds: string[];
};

export type TenantListItem = {
  id: string;
  name: string;
  slug: string;
  status: TenantStatus;
  planType: TenantPlanType;
};

export type TenantDetail = {
  id: string;
  name: string;
  slug: string;
  status: TenantStatus;
  planType: TenantPlanType;
  parentTenantId?: string | null;
  configuration: Record<string, string>;
};

export type CreateTenantPayload = {
  name: string;
  slug: string;
  planType: TenantPlanType;
  parentTenantId?: string | null;
};

export type BusinessCalendarListItem = {
  id: string;
  name: string;
  timeZone: string;
  isDefault: boolean;
};

export type CreateBusinessCalendarPayload = {
  name: string;
  timeZone: string;
  isDefault?: boolean;
};

export type BusinessUnitListItem = {
  id: string;
  name: string;
  code: string;
  status: OrganizationEntityStatus;
};

export type CompanyListItem = {
  id: string;
  name: string;
  code: string;
  status: OrganizationEntityStatus;
  businessUnitId?: string | null;
};

export type BranchListItem = {
  id: string;
  companyId: string;
  name: string;
  code: string;
  status: OrganizationEntityStatus;
};

export type DepartmentListItem = {
  id: string;
  branchId: string;
  parentDepartmentId?: string | null;
  name: string;
  code: string;
  path: string;
  depth: number;
};

export type OrganizationTreeNode = {
  id: string;
  type: string;
  name: string;
  code: string;
  children: OrganizationTreeNode[];
};

export type OrganizationTree = {
  roots: OrganizationTreeNode[];
};

export type CreateBusinessUnitPayload = {
  name: string;
  code: string;
  parentBusinessUnitId?: string | null;
};

export type CreateCompanyPayload = {
  name: string;
  code: string;
  businessUnitId?: string | null;
};

export type CreateBranchPayload = {
  companyId: string;
  name: string;
  code: string;
  address?: string | null;
};

export type CreateDepartmentPayload = {
  branchId: string;
  name: string;
  code: string;
  parentDepartmentId?: string | null;
};

export type AuditLogListItem = {
  id: string;
  userId?: string | null;
  action: AuditAction;
  entityType: string;
  entityId?: string | null;
  timestamp: string;
};

export type SettingListItem = {
  id: string;
  category: SettingCategory;
  key: string;
  value: string;
};

export type CreateSettingPayload = {
  category: SettingCategory;
  key: string;
  value: string;
};

export type UpdateSettingPayload = {
  value: string;
};

export type NotificationTemplateListItem = {
  id: string;
  templateType: NotificationTemplateType;
  code: string;
  name: string;
  isActive: boolean;
};

export type CreateNotificationTemplatePayload = {
  templateType: NotificationTemplateType;
  code: string;
  name: string;
  subject: string;
  body: string;
};

export type FileListItem = {
  id: string;
  fileName: string;
  contentType: string;
  sizeInBytes: number;
  currentVersion: number;
  folderId?: string | null;
};

export type FileVersion = {
  versionNumber: number;
  sizeInBytes: number;
  createdAt: string;
  createdByUserId: string;
};

export type FileDetail = {
  id: string;
  fileName: string;
  contentType: string;
  sizeInBytes: number;
  currentVersion: number;
  folderId?: string | null;
  versions: FileVersion[];
};

export type FolderListItem = {
  id: string;
  name: string;
  path: string;
  parentFolderId?: string | null;
};

export type DashboardListItem = {
  id: string;
  userId: string;
  name: string;
  isDefault: boolean;
};

export type Widget = {
  id: string;
  widgetType: string;
  title: string;
  configurationJson: string;
  displayOrder: number;
};

export type DashboardDetail = {
  id: string;
  userId: string;
  name: string;
  isDefault: boolean;
  layoutJson: string;
  widgets: Widget[];
};

export type CreateDashboardPayload = {
  userId: string;
  name: string;
  isDefault?: boolean;
  layoutJson?: string | null;
};

export type AddWidgetPayload = {
  widgetType: string;
  title: string;
  configurationJson: string;
  displayOrder: number;
};

export type HealthStatus = {
  status: string;
  checks?: Record<string, { status: string; description?: string }>;
};

export type UpdateTenantPayload = {
  name: string;
  configuration?: Record<string, string> | null;
};

export type BusinessCalendarDetail = {
  id: string;
  name: string;
  timeZone: string;
  workingDays: string;
  workDayStart: string;
  workDayEnd: string;
  isDefault: boolean;
};

export type UpdateBusinessCalendarPayload = {
  timeZone: string;
  workingDays: string;
  workDayStart: string;
  workDayEnd: string;
};

export type TeamListItem = {
  id: string;
  departmentId: string;
  name: string;
  code: string;
  status: OrganizationEntityStatus;
};

export type PositionListItem = {
  id: string;
  title: string;
  code: string;
  status: OrganizationEntityStatus;
  departmentId?: string | null;
};

export type CreateTeamPayload = {
  departmentId: string;
  name: string;
  code: string;
};

export type CreatePositionPayload = {
  title: string;
  code: string;
  departmentId?: string | null;
};

export type AuditLogDetail = {
  id: string;
  tenantId?: string | null;
  userId?: string | null;
  action: AuditAction;
  entityType: string;
  entityId?: string | null;
  oldValues?: string | null;
  newValues?: string | null;
  ipAddress?: string | null;
  userAgent?: string | null;
  correlationId?: string | null;
  timestamp: string;
};

export type NotificationTemplateDetail = {
  id: string;
  templateType: NotificationTemplateType;
  code: string;
  name: string;
  subject: string;
  body: string;
  isActive: boolean;
};

export type UpdateNotificationTemplatePayload = {
  name: string;
  subject: string;
  body: string;
  isActive: boolean;
};

export type UpdatePermissionPayload = {
  description: string;
  category?: string | null;
};

export type UpdatePermissionGroupPayload = {
  name: string;
  description?: string | null;
  permissionIds: string[];
};

export type GrantFileAccessPayload = {
  userId?: string | null;
  roleId?: string | null;
  permission: string;
};

export type CreateFolderPayload = {
  name: string;
  parentFolderId?: string | null;
};

export type AdminOverviewStats = {
  userCount: number;
  tenantCount: number;
  roleCount: number;
  auditLogCount: number;
  failedLoginCount: number;
  storageBytes: number;
  activeSessions: number;
  recentAuditCount: number;
};
