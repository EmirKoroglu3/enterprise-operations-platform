import { apiClient, apiClientBlob } from "@/lib/api/client";
import { API_BASE_URL } from "@/lib/constants";
import type {
  AddWidgetPayload,
  AssignRolePermissionsPayload,
  AuditLogListItem,
  BusinessCalendarListItem,
  BusinessUnitListItem,
  BranchListItem,
  CloneRolePayload,
  CompanyListItem,
  CreateBranchPayload,
  CreateBusinessCalendarPayload,
  CreateBusinessUnitPayload,
  CreateCompanyPayload,
  CreateDashboardPayload,
  CreateDepartmentPayload,
  CreateNotificationTemplatePayload,
  CreatePermissionGroupPayload,
  CreatePermissionPayload,
  CreateRolePayload,
  CreateSettingPayload,
  CreateTenantPayload,
  CreateUserPayload,
  DashboardDetail,
  DashboardListItem,
  DepartmentListItem,
  FileListItem,
  FolderListItem,
  HealthStatus,
  NotificationTemplateListItem,
  OrganizationTree,
  PaginatedList,
  PermissionGroupListItem,
  PermissionListItem,
  PermissionMatrix,
  RoleDetail,
  RoleListItem,
  SettingListItem,
  TenantDetail,
  TenantListItem,
  UpdateRolePayload,
  UpdateSettingPayload,
  UpdateUserPayload,
  UserDetail,
  UserListItem,
  UserLoginHistory,
  UserSession,
} from "@/types/admin";
import { AuditAction, NotificationTemplateType, SettingCategory } from "@/types/admin";

type PageParams = { pageNumber?: number; pageSize?: number; search?: string };

function qs(params: Record<string, string | number | undefined | null>): string {
  const sp = new URLSearchParams();
  for (const [k, v] of Object.entries(params)) {
    if (v !== undefined && v !== null && v !== "") sp.set(k, String(v));
  }
  const s = sp.toString();
  return s ? `?${s}` : "";
}

export function getAdminUsers(params: PageParams = {}) {
  return apiClient<PaginatedList<UserListItem>>(
    `/api/admin/users${qs({ pageNumber: params.pageNumber ?? 1, pageSize: params.pageSize ?? 20, search: params.search })}`,
  );
}

export function getAdminUser(userId: string) {
  return apiClient<UserDetail>(`/api/admin/users/${userId}`);
}

export function createAdminUser(payload: CreateUserPayload) {
  return apiClient<string>("/api/admin/users", { method: "POST", body: JSON.stringify(payload) });
}

export function updateAdminUser(userId: string, payload: UpdateUserPayload) {
  return apiClient<void>(`/api/admin/users/${userId}`, { method: "PUT", body: JSON.stringify(payload) });
}

export function deleteAdminUser(userId: string) {
  return apiClient<void>(`/api/admin/users/${userId}`, { method: "DELETE" });
}

export function resetAdminUserPassword(userId: string, newPassword: string) {
  return apiClient<void>(`/api/admin/users/${userId}/reset-password`, {
    method: "POST",
    body: JSON.stringify({ newPassword }),
  });
}

export function forceAdminUserPasswordChange(userId: string) {
  return apiClient<void>(`/api/admin/users/${userId}/force-password-change`, { method: "POST" });
}

export function getAdminUserLoginHistory(userId: string, pageNumber = 1, pageSize = 20) {
  return apiClient<PaginatedList<UserLoginHistory>>(
    `/api/admin/users/${userId}/login-history${qs({ pageNumber, pageSize })}`,
  );
}

export function getAdminUserSessions(userId: string) {
  return apiClient<UserSession[]>(`/api/admin/users/${userId}/sessions`);
}

export function revokeAdminUserSession(userId: string, sessionId: string) {
  return apiClient<void>(`/api/admin/users/${userId}/sessions/${sessionId}`, { method: "DELETE" });
}

export function getAdminRoles(params: PageParams = {}) {
  return apiClient<PaginatedList<RoleListItem>>(
    `/api/admin/roles${qs({ pageNumber: params.pageNumber ?? 1, pageSize: params.pageSize ?? 20, search: params.search })}`,
  );
}

export function getAdminRole(roleId: string) {
  return apiClient<RoleDetail>(`/api/admin/roles/${roleId}`);
}

export function createAdminRole(payload: CreateRolePayload) {
  return apiClient<string>("/api/admin/roles", { method: "POST", body: JSON.stringify(payload) });
}

export function updateAdminRole(roleId: string, payload: UpdateRolePayload) {
  return apiClient<void>(`/api/admin/roles/${roleId}`, { method: "PUT", body: JSON.stringify(payload) });
}

export function deleteAdminRole(roleId: string) {
  return apiClient<void>(`/api/admin/roles/${roleId}`, { method: "DELETE" });
}

export function cloneAdminRole(roleId: string, payload: CloneRolePayload) {
  return apiClient<string>(`/api/admin/roles/${roleId}/clone`, {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export function assignAdminRolePermissions(roleId: string, payload: AssignRolePermissionsPayload) {
  return apiClient<void>(`/api/admin/roles/${roleId}/permissions`, {
    method: "PUT",
    body: JSON.stringify(payload),
  });
}

export function getAdminPermissions(params: PageParams & { category?: string } = {}) {
  return apiClient<PaginatedList<PermissionListItem>>(
    `/api/admin/permissions${qs({
      pageNumber: params.pageNumber ?? 1,
      pageSize: params.pageSize ?? 20,
      search: params.search,
      category: params.category,
    })}`,
  );
}

export function getAdminPermissionMatrix() {
  return apiClient<PermissionMatrix>("/api/admin/permissions/matrix");
}

export function getAdminPermissionGroups(params: PageParams = {}) {
  return apiClient<PaginatedList<PermissionGroupListItem>>(
    `/api/admin/permissions/groups${qs({ pageNumber: params.pageNumber ?? 1, pageSize: params.pageSize ?? 20, search: params.search })}`,
  );
}

export function createAdminPermission(payload: CreatePermissionPayload) {
  return apiClient<string>("/api/admin/permissions", { method: "POST", body: JSON.stringify(payload) });
}

export function createAdminPermissionGroup(payload: CreatePermissionGroupPayload) {
  return apiClient<string>("/api/admin/permissions/groups", {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export function getAdminTenants(params: PageParams = {}) {
  return apiClient<PaginatedList<TenantListItem>>(
    `/api/admin/tenants${qs({ pageNumber: params.pageNumber ?? 1, pageSize: params.pageSize ?? 20, search: params.search })}`,
  );
}

export function getAdminTenant(tenantId: string) {
  return apiClient<TenantDetail>(`/api/admin/tenants/${tenantId}`);
}

export function createAdminTenant(payload: CreateTenantPayload) {
  return apiClient<string>("/api/admin/tenants", { method: "POST", body: JSON.stringify(payload) });
}

export function getAdminBusinessCalendars(pageNumber = 1, pageSize = 20) {
  return apiClient<PaginatedList<BusinessCalendarListItem>>(
    `/api/admin/tenants/calendars${qs({ pageNumber, pageSize })}`,
  );
}

export function createAdminBusinessCalendar(payload: CreateBusinessCalendarPayload) {
  return apiClient<string>("/api/admin/tenants/calendars", {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export function getAdminOrganizationTree() {
  return apiClient<OrganizationTree>("/api/admin/organization/tree");
}

export function getAdminBusinessUnits(params: PageParams = {}) {
  return apiClient<PaginatedList<BusinessUnitListItem>>(
    `/api/admin/organization/business-units${qs({ pageNumber: params.pageNumber ?? 1, pageSize: params.pageSize ?? 20, search: params.search })}`,
  );
}

export function createAdminBusinessUnit(payload: CreateBusinessUnitPayload) {
  return apiClient<string>("/api/admin/organization/business-units", {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export function getAdminCompanies(params: PageParams = {}) {
  return apiClient<PaginatedList<CompanyListItem>>(
    `/api/admin/organization/companies${qs({ pageNumber: params.pageNumber ?? 1, pageSize: params.pageSize ?? 20, search: params.search })}`,
  );
}

export function createAdminCompany(payload: CreateCompanyPayload) {
  return apiClient<string>("/api/admin/organization/companies", {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export function getAdminBranches(params: PageParams & { companyId?: string } = {}) {
  return apiClient<PaginatedList<BranchListItem>>(
    `/api/admin/organization/branches${qs({
      pageNumber: params.pageNumber ?? 1,
      pageSize: params.pageSize ?? 20,
      search: params.search,
      companyId: params.companyId,
    })}`,
  );
}

export function createAdminBranch(payload: CreateBranchPayload) {
  return apiClient<string>("/api/admin/organization/branches", {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export function getAdminDepartments(params: PageParams & { branchId?: string } = {}) {
  return apiClient<PaginatedList<DepartmentListItem>>(
    `/api/admin/organization/departments${qs({
      pageNumber: params.pageNumber ?? 1,
      pageSize: params.pageSize ?? 20,
      search: params.search,
      branchId: params.branchId,
    })}`,
  );
}

export function createAdminDepartment(payload: CreateDepartmentPayload) {
  return apiClient<string>("/api/admin/organization/departments", {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export type AuditFilterParams = {
  pageNumber?: number;
  pageSize?: number;
  userId?: string;
  action?: AuditAction;
  entityType?: string;
  from?: string;
  to?: string;
  search?: string;
};

export function getAdminAuditLogs(params: AuditFilterParams = {}) {
  return apiClient<PaginatedList<AuditLogListItem>>(
    `/api/admin/audit${qs({
      pageNumber: params.pageNumber ?? 1,
      pageSize: params.pageSize ?? 20,
      userId: params.userId,
      action: params.action,
      entityType: params.entityType,
      from: params.from,
      to: params.to,
      search: params.search,
    })}`,
  );
}

export function exportAdminAuditLogs(params: Omit<AuditFilterParams, "pageNumber" | "pageSize"> = {}) {
  return apiClientBlob(
    `/api/admin/audit/export${qs({
      userId: params.userId,
      action: params.action,
      entityType: params.entityType,
      from: params.from,
      to: params.to,
      search: params.search,
    })}`,
  );
}

export function getAdminUserActivity(userId: string, pageNumber = 1, pageSize = 20) {
  return apiClient<PaginatedList<AuditLogListItem>>(
    `/api/admin/audit/users/${userId}/activity${qs({ pageNumber, pageSize })}`,
  );
}

export function getAdminSettings(params: { pageNumber?: number; pageSize?: number; category?: SettingCategory } = {}) {
  return apiClient<PaginatedList<SettingListItem>>(
    `/api/admin/settings${qs({
      pageNumber: params.pageNumber ?? 1,
      pageSize: params.pageSize ?? 20,
      category: params.category,
    })}`,
  );
}

export function createAdminSetting(payload: CreateSettingPayload) {
  return apiClient<string>("/api/admin/settings", { method: "POST", body: JSON.stringify(payload) });
}

export function updateAdminSetting(settingId: string, payload: UpdateSettingPayload) {
  return apiClient<void>(`/api/admin/settings/${settingId}`, {
    method: "PUT",
    body: JSON.stringify(payload),
  });
}

export function getAdminNotificationTemplates(
  params: PageParams & { type?: NotificationTemplateType } = {},
) {
  return apiClient<PaginatedList<NotificationTemplateListItem>>(
    `/api/admin/notification-templates${qs({
      pageNumber: params.pageNumber ?? 1,
      pageSize: params.pageSize ?? 20,
      search: params.search,
      type: params.type,
    })}`,
  );
}

export function createAdminNotificationTemplate(payload: CreateNotificationTemplatePayload) {
  return apiClient<string>("/api/admin/notification-templates", {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export function getAdminFiles(params: PageParams & { folderId?: string } = {}) {
  return apiClient<PaginatedList<FileListItem>>(
    `/api/admin/files${qs({
      pageNumber: params.pageNumber ?? 1,
      pageSize: params.pageSize ?? 20,
      search: params.search,
      folderId: params.folderId,
    })}`,
  );
}

export function getAdminFolders(pageNumber = 1, pageSize = 20, parentFolderId?: string) {
  return apiClient<PaginatedList<FolderListItem>>(
    `/api/admin/files/folders${qs({ pageNumber, pageSize, parentFolderId })}`,
  );
}

export async function uploadAdminFile(file: File, folderId?: string) {
  const form = new FormData();
  form.append("file", file);
  const q = folderId ? `?folderId=${folderId}` : "";
  return apiClient<string>(`/api/admin/files/upload${q}`, { method: "POST", body: form });
}

export function downloadAdminFile(fileId: string, version?: number) {
  return apiClientBlob(`/api/admin/files/${fileId}/download${qs({ version })}`);
}

export function getAdminDashboards(userId?: string) {
  return apiClient<DashboardListItem[]>(`/api/admin/dashboards${qs({ userId })}`);
}

export function getAdminDashboard(dashboardId: string) {
  return apiClient<DashboardDetail>(`/api/admin/dashboards/${dashboardId}`);
}

export function createAdminDashboard(payload: CreateDashboardPayload) {
  return apiClient<string>("/api/admin/dashboards", {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export function addAdminDashboardWidget(dashboardId: string, payload: AddWidgetPayload) {
  return apiClient<string>(`/api/admin/dashboards/${dashboardId}/widgets`, {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export async function getPlatformHealth(): Promise<HealthStatus> {
  try {
    const res = await fetch(`${API_BASE_URL}/health/ready`);
    if (!res.ok) return { status: "Unhealthy" };
    return (await res.json()) as HealthStatus;
  } catch {
    return { status: "Unhealthy" };
  }
}

export function getAdminPermissionCatalog() {
  return apiClient<PermissionListItem[]>("/api/admin/permissions/catalog");
}

export function getAdminPermission(permissionId: string) {
  return apiClient<PermissionListItem>(`/api/admin/permissions/${permissionId}`);
}

export function updateAdminPermission(permissionId: string, payload: import("@/types/admin").UpdatePermissionPayload) {
  return apiClient<void>(`/api/admin/permissions/${permissionId}`, {
    method: "PUT",
    body: JSON.stringify(payload),
  });
}

export function deleteAdminPermission(permissionId: string) {
  return apiClient<void>(`/api/admin/permissions/${permissionId}`, { method: "DELETE" });
}

export function updateAdminPermissionGroup(groupId: string, payload: import("@/types/admin").UpdatePermissionGroupPayload) {
  return apiClient<void>(`/api/admin/permissions/groups/${groupId}`, {
    method: "PUT",
    body: JSON.stringify(payload),
  });
}

export function deleteAdminPermissionGroup(groupId: string) {
  return apiClient<void>(`/api/admin/permissions/groups/${groupId}`, { method: "DELETE" });
}

export function updateAdminTenant(tenantId: string, payload: import("@/types/admin").UpdateTenantPayload) {
  return apiClient<void>(`/api/admin/tenants/${tenantId}`, {
    method: "PUT",
    body: JSON.stringify(payload),
  });
}

export function deleteAdminTenant(tenantId: string) {
  return apiClient<void>(`/api/admin/tenants/${tenantId}`, { method: "DELETE" });
}

export function suspendAdminTenant(tenantId: string) {
  return apiClient<void>(`/api/admin/tenants/${tenantId}/suspend`, { method: "POST" });
}

export function activateAdminTenant(tenantId: string) {
  return apiClient<void>(`/api/admin/tenants/${tenantId}/activate`, { method: "POST" });
}

export function getAdminBusinessCalendar(calendarId: string) {
  return apiClient<import("@/types/admin").BusinessCalendarDetail>(
    `/api/admin/tenants/calendars/${calendarId}`,
  );
}

export function updateAdminBusinessCalendar(
  calendarId: string,
  payload: import("@/types/admin").UpdateBusinessCalendarPayload,
) {
  return apiClient<void>(`/api/admin/tenants/calendars/${calendarId}`, {
    method: "PUT",
    body: JSON.stringify(payload),
  });
}

export function deleteAdminBusinessCalendar(calendarId: string) {
  return apiClient<void>(`/api/admin/tenants/calendars/${calendarId}`, { method: "DELETE" });
}

export function updateAdminBusinessUnit(id: string, name: string) {
  return apiClient<void>(`/api/admin/organization/business-units/${id}`, {
    method: "PUT",
    body: JSON.stringify({ name }),
  });
}

export function deleteAdminBusinessUnit(id: string) {
  return apiClient<void>(`/api/admin/organization/business-units/${id}`, { method: "DELETE" });
}

export function updateAdminCompany(id: string, name: string) {
  return apiClient<void>(`/api/admin/organization/companies/${id}`, {
    method: "PUT",
    body: JSON.stringify({ name }),
  });
}

export function deleteAdminCompany(id: string) {
  return apiClient<void>(`/api/admin/organization/companies/${id}`, { method: "DELETE" });
}

export function updateAdminBranch(id: string, name: string, address?: string | null) {
  return apiClient<void>(`/api/admin/organization/branches/${id}`, {
    method: "PUT",
    body: JSON.stringify({ name, address }),
  });
}

export function deleteAdminBranch(id: string) {
  return apiClient<void>(`/api/admin/organization/branches/${id}`, { method: "DELETE" });
}

export function updateAdminDepartment(id: string, name: string) {
  return apiClient<void>(`/api/admin/organization/departments/${id}`, {
    method: "PUT",
    body: JSON.stringify({ name }),
  });
}

export function deleteAdminDepartment(id: string) {
  return apiClient<void>(`/api/admin/organization/departments/${id}`, { method: "DELETE" });
}

export function getAdminTeams(params: PageParams & { departmentId?: string } = {}) {
  return apiClient<PaginatedList<import("@/types/admin").TeamListItem>>(
    `/api/admin/organization/teams${qs({
      pageNumber: params.pageNumber ?? 1,
      pageSize: params.pageSize ?? 20,
      search: params.search,
      departmentId: params.departmentId,
    })}`,
  );
}

export function createAdminTeam(payload: import("@/types/admin").CreateTeamPayload) {
  return apiClient<string>("/api/admin/organization/teams", {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export function updateAdminTeam(id: string, name: string) {
  return apiClient<void>(`/api/admin/organization/teams/${id}`, {
    method: "PUT",
    body: JSON.stringify({ name }),
  });
}

export function deleteAdminTeam(id: string) {
  return apiClient<void>(`/api/admin/organization/teams/${id}`, { method: "DELETE" });
}

export function getAdminPositions(params: PageParams = {}) {
  return apiClient<PaginatedList<import("@/types/admin").PositionListItem>>(
    `/api/admin/organization/positions${qs({
      pageNumber: params.pageNumber ?? 1,
      pageSize: params.pageSize ?? 20,
      search: params.search,
    })}`,
  );
}

export function createAdminPosition(payload: import("@/types/admin").CreatePositionPayload) {
  return apiClient<string>("/api/admin/organization/positions", {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export function updateAdminPosition(id: string, title: string) {
  return apiClient<void>(`/api/admin/organization/positions/${id}`, {
    method: "PUT",
    body: JSON.stringify({ title }),
  });
}

export function deleteAdminPosition(id: string) {
  return apiClient<void>(`/api/admin/organization/positions/${id}`, { method: "DELETE" });
}

export function getAdminAuditLog(auditLogId: string) {
  return apiClient<import("@/types/admin").AuditLogDetail>(`/api/admin/audit/${auditLogId}`);
}

export function deleteAdminSetting(settingId: string) {
  return apiClient<void>(`/api/admin/settings/${settingId}`, { method: "DELETE" });
}

export function getAdminNotificationTemplate(templateId: string) {
  return apiClient<import("@/types/admin").NotificationTemplateDetail>(
    `/api/admin/notification-templates/${templateId}`,
  );
}

export function updateAdminNotificationTemplate(
  templateId: string,
  payload: import("@/types/admin").UpdateNotificationTemplatePayload,
) {
  return apiClient<void>(`/api/admin/notification-templates/${templateId}`, {
    method: "PUT",
    body: JSON.stringify(payload),
  });
}

export function deleteAdminNotificationTemplate(templateId: string) {
  return apiClient<void>(`/api/admin/notification-templates/${templateId}`, { method: "DELETE" });
}

export function getAdminFile(fileId: string) {
  return apiClient<import("@/types/admin").FileDetail>(`/api/admin/files/${fileId}`);
}

export function deleteAdminFile(fileId: string) {
  return apiClient<void>(`/api/admin/files/${fileId}`, { method: "DELETE" });
}

export function createAdminFolder(payload: import("@/types/admin").CreateFolderPayload) {
  return apiClient<string>("/api/admin/files/folders", {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export function deleteAdminFolder(folderId: string) {
  return apiClient<void>(`/api/admin/files/folders/${folderId}`, { method: "DELETE" });
}

export function grantAdminFileAccess(fileId: string, payload: import("@/types/admin").GrantFileAccessPayload) {
  return apiClient<void>(`/api/admin/files/${fileId}/access`, {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export function getAdminOverview() {
  return apiClient<import("@/types/admin").AdminOverviewStats>("/api/admin/overview");
}

export async function getAdminOverviewStats() {
  const data = await getAdminOverview();
  return {
    userCount: data.userCount,
    tenantCount: data.tenantCount,
    roleCount: data.roleCount,
    auditCount: data.auditLogCount,
    failedLoginCount: data.failedLoginCount,
    storageBytes: data.storageBytes,
    activeSessions: data.activeSessions,
  };
}
