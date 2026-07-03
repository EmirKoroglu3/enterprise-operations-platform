"use client";

import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";

import * as adminApi from "@/lib/api/admin";
import type {
  AddWidgetPayload,
  AssignRolePermissionsPayload,
  CloneRolePayload,
  CreateBranchPayload,
  CreateBusinessCalendarPayload,
  CreateBusinessUnitPayload,
  CreateCompanyPayload,
  CreateDashboardPayload,
  CreateDepartmentPayload,
  CreateFolderPayload,
  CreateNotificationTemplatePayload,
  CreatePermissionGroupPayload,
  CreatePermissionPayload,
  CreatePositionPayload,
  CreateRolePayload,
  CreateSettingPayload,
  CreateTeamPayload,
  CreateTenantPayload,
  CreateUserPayload,
  GrantFileAccessPayload,
  UpdateBusinessCalendarPayload,
  UpdateNotificationTemplatePayload,
  UpdateRolePayload,
  UpdateSettingPayload,
  UpdateTenantPayload,
  UpdateUserPayload,
} from "@/types/admin";
import { AuditAction, NotificationTemplateType, SettingCategory } from "@/types/admin";

export const adminKeys = {
  all: ["admin"] as const,
  overview: () => [...adminKeys.all, "overview"] as const,
  health: () => [...adminKeys.all, "health"] as const,
  users: {
    list: (page: number, search?: string) => [...adminKeys.all, "users", page, search] as const,
    detail: (id: string) => [...adminKeys.all, "users", "detail", id] as const,
    sessions: (id: string) => [...adminKeys.all, "users", "sessions", id] as const,
    loginHistory: (id: string, page: number) => [...adminKeys.all, "users", "login-history", id, page] as const,
  },
  roles: {
    list: (page: number, search?: string) => [...adminKeys.all, "roles", page, search] as const,
    detail: (id: string) => [...adminKeys.all, "roles", "detail", id] as const,
    matrix: () => [...adminKeys.all, "roles", "matrix"] as const,
  },
  permissions: {
    list: (page: number, search?: string, category?: string) =>
      [...adminKeys.all, "permissions", page, search, category] as const,
    catalog: () => [...adminKeys.all, "permissions", "catalog"] as const,
    matrix: () => [...adminKeys.all, "permissions", "matrix"] as const,
    groups: (page: number, search?: string) => [...adminKeys.all, "permission-groups", page, search] as const,
  },
  tenants: {
    list: (page: number, search?: string) => [...adminKeys.all, "tenants", page, search] as const,
    detail: (id: string) => [...adminKeys.all, "tenants", "detail", id] as const,
    calendars: (page: number) => [...adminKeys.all, "tenants", "calendars", page] as const,
    calendarDetail: (id: string) => [...adminKeys.all, "tenants", "calendars", "detail", id] as const,
  },
  organization: {
    tree: () => [...adminKeys.all, "organization", "tree"] as const,
    businessUnits: (page: number, search?: string) =>
      [...adminKeys.all, "organization", "business-units", page, search] as const,
    companies: (page: number, search?: string) =>
      [...adminKeys.all, "organization", "companies", page, search] as const,
    branches: (page: number, search?: string, companyId?: string) =>
      [...adminKeys.all, "organization", "branches", page, search, companyId] as const,
    departments: (page: number, search?: string, branchId?: string) =>
      [...adminKeys.all, "organization", "departments", page, search, branchId] as const,
    teams: (page: number, search?: string, departmentId?: string) =>
      [...adminKeys.all, "organization", "teams", page, search, departmentId] as const,
    positions: (page: number, search?: string) =>
      [...adminKeys.all, "organization", "positions", page, search] as const,
  },
  audit: {
    list: (filters: adminApi.AuditFilterParams) => [...adminKeys.all, "audit", filters] as const,
    detail: (id: string) => [...adminKeys.all, "audit", "detail", id] as const,
    userActivity: (userId: string, page: number) =>
      [...adminKeys.all, "audit", "user", userId, page] as const,
  },
  settings: {
    list: (page: number, category?: SettingCategory) =>
      [...adminKeys.all, "settings", page, category] as const,
  },
  notificationTemplates: {
    list: (page: number, search?: string, type?: NotificationTemplateType) =>
      [...adminKeys.all, "notification-templates", page, search, type] as const,
    detail: (id: string) => [...adminKeys.all, "notification-templates", "detail", id] as const,
  },
  files: {
    list: (page: number, search?: string, folderId?: string) =>
      [...adminKeys.all, "files", page, search, folderId] as const,
    detail: (id: string) => [...adminKeys.all, "files", "detail", id] as const,
    folders: (page: number, parentFolderId?: string) =>
      [...adminKeys.all, "files", "folders", page, parentFolderId] as const,
  },
  dashboards: {
    list: (userId?: string) => [...adminKeys.all, "dashboards", userId] as const,
    detail: (id: string) => [...adminKeys.all, "dashboards", "detail", id] as const,
  },
};

export function useAdminOverview() {
  return useQuery({ queryKey: adminKeys.overview(), queryFn: adminApi.getAdminOverviewStats });
}

export function usePlatformHealth() {
  return useQuery({ queryKey: adminKeys.health(), queryFn: adminApi.getPlatformHealth, refetchInterval: 60_000 });
}

export function useAdminUsers(page = 1, search?: string) {
  return useQuery({
    queryKey: adminKeys.users.list(page, search),
    queryFn: () => adminApi.getAdminUsers({ pageNumber: page, pageSize: 20, search }),
  });
}

export function useAdminUser(id: string) {
  return useQuery({
    queryKey: adminKeys.users.detail(id),
    queryFn: () => adminApi.getAdminUser(id),
    enabled: Boolean(id),
  });
}

export function useAdminUserSessions(userId: string) {
  return useQuery({
    queryKey: adminKeys.users.sessions(userId),
    queryFn: () => adminApi.getAdminUserSessions(userId),
    enabled: Boolean(userId),
  });
}

export function useAdminUserLoginHistory(userId: string, page = 1) {
  return useQuery({
    queryKey: adminKeys.users.loginHistory(userId, page),
    queryFn: () => adminApi.getAdminUserLoginHistory(userId, page),
    enabled: Boolean(userId),
  });
}

export function useCreateAdminUser() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (payload: CreateUserPayload) => adminApi.createAdminUser(payload),
    onSuccess: () => void qc.invalidateQueries({ queryKey: [...adminKeys.all, "users"] }),
  });
}

export function useUpdateAdminUser(id: string) {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (payload: UpdateUserPayload) => adminApi.updateAdminUser(id, payload),
    onSuccess: () => {
      void qc.invalidateQueries({ queryKey: adminKeys.users.detail(id) });
      void qc.invalidateQueries({ queryKey: [...adminKeys.all, "users"] });
    },
  });
}

export function useDeleteAdminUser() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (userId: string) => adminApi.deleteAdminUser(userId),
    onSuccess: () => void qc.invalidateQueries({ queryKey: [...adminKeys.all, "users"] }),
  });
}

export function useResetAdminUserPassword(userId: string) {
  return useMutation({
    mutationFn: (newPassword: string) => adminApi.resetAdminUserPassword(userId, newPassword),
  });
}

export function useForceAdminUserPasswordChange(userId: string) {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: () => adminApi.forceAdminUserPasswordChange(userId),
    onSuccess: () => void qc.invalidateQueries({ queryKey: adminKeys.users.detail(userId) }),
  });
}

export function useRevokeAdminUserSession(userId: string) {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (sessionId: string) => adminApi.revokeAdminUserSession(userId, sessionId),
    onSuccess: () => void qc.invalidateQueries({ queryKey: adminKeys.users.sessions(userId) }),
  });
}

export function useAdminRoles(page = 1, search?: string) {
  return useQuery({
    queryKey: adminKeys.roles.list(page, search),
    queryFn: () => adminApi.getAdminRoles({ pageNumber: page, pageSize: 20, search }),
  });
}

export function useAdminRole(id: string) {
  return useQuery({
    queryKey: adminKeys.roles.detail(id),
    queryFn: () => adminApi.getAdminRole(id),
    enabled: Boolean(id),
  });
}

export function useAdminPermissionMatrix() {
  return useQuery({
    queryKey: adminKeys.permissions.matrix(),
    queryFn: adminApi.getAdminPermissionMatrix,
  });
}

export function useCreateAdminRole() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (payload: CreateRolePayload) => adminApi.createAdminRole(payload),
    onSuccess: () => void qc.invalidateQueries({ queryKey: [...adminKeys.all, "roles"] }),
  });
}

export function useUpdateAdminRole(id: string) {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (payload: UpdateRolePayload) => adminApi.updateAdminRole(id, payload),
    onSuccess: () => {
      void qc.invalidateQueries({ queryKey: adminKeys.roles.detail(id) });
      void qc.invalidateQueries({ queryKey: [...adminKeys.all, "roles"] });
    },
  });
}

export function useDeleteAdminRole() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (roleId: string) => adminApi.deleteAdminRole(roleId),
    onSuccess: () => void qc.invalidateQueries({ queryKey: [...adminKeys.all, "roles"] }),
  });
}

export function useCloneAdminRole(id: string) {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (payload: CloneRolePayload) => adminApi.cloneAdminRole(id, payload),
    onSuccess: () => void qc.invalidateQueries({ queryKey: [...adminKeys.all, "roles"] }),
  });
}

export function useAssignAdminRolePermissions(roleId: string) {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (payload: AssignRolePermissionsPayload) =>
      adminApi.assignAdminRolePermissions(roleId, payload),
    onSuccess: () => {
      void qc.invalidateQueries({ queryKey: adminKeys.roles.detail(roleId) });
      void qc.invalidateQueries({ queryKey: adminKeys.permissions.matrix() });
    },
  });
}

export function useAdminPermissionCatalog() {
  return useQuery({
    queryKey: adminKeys.permissions.catalog(),
    queryFn: adminApi.getAdminPermissionCatalog,
  });
}

export function useAdminPermissions(page = 1, search?: string, category?: string) {
  return useQuery({
    queryKey: adminKeys.permissions.list(page, search, category),
    queryFn: () => adminApi.getAdminPermissions({ pageNumber: page, pageSize: 20, search, category }),
  });
}

export function useAdminPermissionGroups(page = 1, search?: string) {
  return useQuery({
    queryKey: adminKeys.permissions.groups(page, search),
    queryFn: () => adminApi.getAdminPermissionGroups({ pageNumber: page, pageSize: 20, search }),
  });
}

export function useCreateAdminPermission() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (payload: CreatePermissionPayload) => adminApi.createAdminPermission(payload),
    onSuccess: () => void qc.invalidateQueries({ queryKey: [...adminKeys.all, "permissions"] }),
  });
}

export function useCreateAdminPermissionGroup() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (payload: CreatePermissionGroupPayload) => adminApi.createAdminPermissionGroup(payload),
    onSuccess: () => void qc.invalidateQueries({ queryKey: [...adminKeys.all, "permission-groups"] }),
  });
}

export function useAdminTenants(page = 1, search?: string) {
  return useQuery({
    queryKey: adminKeys.tenants.list(page, search),
    queryFn: () => adminApi.getAdminTenants({ pageNumber: page, pageSize: 20, search }),
  });
}

export function useAdminTenant(id: string) {
  return useQuery({
    queryKey: adminKeys.tenants.detail(id),
    queryFn: () => adminApi.getAdminTenant(id),
    enabled: Boolean(id),
  });
}

export function useCreateAdminTenant() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (payload: CreateTenantPayload) => adminApi.createAdminTenant(payload),
    onSuccess: () => void qc.invalidateQueries({ queryKey: [...adminKeys.all, "tenants"] }),
  });
}

export function useUpdateAdminTenant(id: string) {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (payload: UpdateTenantPayload) => adminApi.updateAdminTenant(id, payload),
    onSuccess: () => {
      void qc.invalidateQueries({ queryKey: adminKeys.tenants.detail(id) });
      void qc.invalidateQueries({ queryKey: [...adminKeys.all, "tenants"] });
    },
  });
}

export function useDeleteAdminTenant() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (tenantId: string) => adminApi.deleteAdminTenant(tenantId),
    onSuccess: () => void qc.invalidateQueries({ queryKey: [...adminKeys.all, "tenants"] }),
  });
}

export function useSuspendAdminTenant(id: string) {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: () => adminApi.suspendAdminTenant(id),
    onSuccess: () => {
      void qc.invalidateQueries({ queryKey: adminKeys.tenants.detail(id) });
      void qc.invalidateQueries({ queryKey: [...adminKeys.all, "tenants"] });
    },
  });
}

export function useActivateAdminTenant(id: string) {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: () => adminApi.activateAdminTenant(id),
    onSuccess: () => {
      void qc.invalidateQueries({ queryKey: adminKeys.tenants.detail(id) });
      void qc.invalidateQueries({ queryKey: [...adminKeys.all, "tenants"] });
    },
  });
}

export function useAdminBusinessCalendars(page = 1) {
  return useQuery({
    queryKey: adminKeys.tenants.calendars(page),
    queryFn: () => adminApi.getAdminBusinessCalendars(page),
  });
}

export function useCreateAdminBusinessCalendar() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (payload: CreateBusinessCalendarPayload) => adminApi.createAdminBusinessCalendar(payload),
    onSuccess: () => void qc.invalidateQueries({ queryKey: [...adminKeys.all, "tenants", "calendars"] }),
  });
}

export function useAdminBusinessCalendar(id: string) {
  return useQuery({
    queryKey: adminKeys.tenants.calendarDetail(id),
    queryFn: () => adminApi.getAdminBusinessCalendar(id),
    enabled: Boolean(id),
  });
}

export function useUpdateAdminBusinessCalendar(id: string) {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (payload: UpdateBusinessCalendarPayload) => adminApi.updateAdminBusinessCalendar(id, payload),
    onSuccess: () => {
      void qc.invalidateQueries({ queryKey: adminKeys.tenants.calendarDetail(id) });
      void qc.invalidateQueries({ queryKey: [...adminKeys.all, "tenants", "calendars"] });
    },
  });
}

export function useDeleteAdminBusinessCalendar() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (calendarId: string) => adminApi.deleteAdminBusinessCalendar(calendarId),
    onSuccess: () => void qc.invalidateQueries({ queryKey: [...adminKeys.all, "tenants", "calendars"] }),
  });
}

export function useAdminOrganizationTree() {
  return useQuery({
    queryKey: adminKeys.organization.tree(),
    queryFn: adminApi.getAdminOrganizationTree,
  });
}

export function useAdminBusinessUnits(page = 1, search?: string) {
  return useQuery({
    queryKey: adminKeys.organization.businessUnits(page, search),
    queryFn: () => adminApi.getAdminBusinessUnits({ pageNumber: page, pageSize: 20, search }),
  });
}

export function useAdminCompanies(page = 1, search?: string) {
  return useQuery({
    queryKey: adminKeys.organization.companies(page, search),
    queryFn: () => adminApi.getAdminCompanies({ pageNumber: page, pageSize: 20, search }),
  });
}

export function useAdminBranches(page = 1, search?: string, companyId?: string) {
  return useQuery({
    queryKey: adminKeys.organization.branches(page, search, companyId),
    queryFn: () => adminApi.getAdminBranches({ pageNumber: page, pageSize: 20, search, companyId }),
  });
}

export function useAdminDepartments(page = 1, search?: string, branchId?: string) {
  return useQuery({
    queryKey: adminKeys.organization.departments(page, search, branchId),
    queryFn: () => adminApi.getAdminDepartments({ pageNumber: page, pageSize: 20, search, branchId }),
  });
}

export function useCreateAdminBusinessUnit() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (payload: CreateBusinessUnitPayload) => adminApi.createAdminBusinessUnit(payload),
    onSuccess: () => {
      void qc.invalidateQueries({ queryKey: adminKeys.organization.tree() });
      void qc.invalidateQueries({ queryKey: [...adminKeys.all, "organization"] });
    },
  });
}

export function useCreateAdminCompany() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (payload: CreateCompanyPayload) => adminApi.createAdminCompany(payload),
    onSuccess: () => {
      void qc.invalidateQueries({ queryKey: adminKeys.organization.tree() });
      void qc.invalidateQueries({ queryKey: [...adminKeys.all, "organization"] });
    },
  });
}

export function useCreateAdminBranch() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (payload: CreateBranchPayload) => adminApi.createAdminBranch(payload),
    onSuccess: () => {
      void qc.invalidateQueries({ queryKey: adminKeys.organization.tree() });
      void qc.invalidateQueries({ queryKey: [...adminKeys.all, "organization"] });
    },
  });
}

export function useCreateAdminDepartment() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (payload: CreateDepartmentPayload) => adminApi.createAdminDepartment(payload),
    onSuccess: () => {
      void qc.invalidateQueries({ queryKey: adminKeys.organization.tree() });
      void qc.invalidateQueries({ queryKey: [...adminKeys.all, "organization"] });
    },
  });
}

export function useUpdateAdminBusinessUnit() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: ({ id, name }: { id: string; name: string }) => adminApi.updateAdminBusinessUnit(id, name),
    onSuccess: () => {
      void qc.invalidateQueries({ queryKey: adminKeys.organization.tree() });
      void qc.invalidateQueries({ queryKey: [...adminKeys.all, "organization"] });
    },
  });
}

export function useDeleteAdminBusinessUnit() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => adminApi.deleteAdminBusinessUnit(id),
    onSuccess: () => {
      void qc.invalidateQueries({ queryKey: adminKeys.organization.tree() });
      void qc.invalidateQueries({ queryKey: [...adminKeys.all, "organization"] });
    },
  });
}

export function useUpdateAdminCompany() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: ({ id, name }: { id: string; name: string }) => adminApi.updateAdminCompany(id, name),
    onSuccess: () => {
      void qc.invalidateQueries({ queryKey: adminKeys.organization.tree() });
      void qc.invalidateQueries({ queryKey: [...adminKeys.all, "organization"] });
    },
  });
}

export function useDeleteAdminCompany() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => adminApi.deleteAdminCompany(id),
    onSuccess: () => {
      void qc.invalidateQueries({ queryKey: adminKeys.organization.tree() });
      void qc.invalidateQueries({ queryKey: [...adminKeys.all, "organization"] });
    },
  });
}

export function useUpdateAdminBranch() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: ({ id, name, address }: { id: string; name: string; address?: string | null }) =>
      adminApi.updateAdminBranch(id, name, address),
    onSuccess: () => {
      void qc.invalidateQueries({ queryKey: adminKeys.organization.tree() });
      void qc.invalidateQueries({ queryKey: [...adminKeys.all, "organization"] });
    },
  });
}

export function useDeleteAdminBranch() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => adminApi.deleteAdminBranch(id),
    onSuccess: () => {
      void qc.invalidateQueries({ queryKey: adminKeys.organization.tree() });
      void qc.invalidateQueries({ queryKey: [...adminKeys.all, "organization"] });
    },
  });
}

export function useUpdateAdminDepartment() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: ({ id, name }: { id: string; name: string }) => adminApi.updateAdminDepartment(id, name),
    onSuccess: () => {
      void qc.invalidateQueries({ queryKey: adminKeys.organization.tree() });
      void qc.invalidateQueries({ queryKey: [...adminKeys.all, "organization"] });
    },
  });
}

export function useDeleteAdminDepartment() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => adminApi.deleteAdminDepartment(id),
    onSuccess: () => {
      void qc.invalidateQueries({ queryKey: adminKeys.organization.tree() });
      void qc.invalidateQueries({ queryKey: [...adminKeys.all, "organization"] });
    },
  });
}

export function useAdminTeams(page = 1, search?: string, departmentId?: string) {
  return useQuery({
    queryKey: adminKeys.organization.teams(page, search, departmentId),
    queryFn: () => adminApi.getAdminTeams({ pageNumber: page, pageSize: 20, search, departmentId }),
  });
}

export function useCreateAdminTeam() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (payload: CreateTeamPayload) => adminApi.createAdminTeam(payload),
    onSuccess: () => {
      void qc.invalidateQueries({ queryKey: adminKeys.organization.tree() });
      void qc.invalidateQueries({ queryKey: [...adminKeys.all, "organization"] });
    },
  });
}

export function useUpdateAdminTeam() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: ({ id, name }: { id: string; name: string }) => adminApi.updateAdminTeam(id, name),
    onSuccess: () => {
      void qc.invalidateQueries({ queryKey: adminKeys.organization.tree() });
      void qc.invalidateQueries({ queryKey: [...adminKeys.all, "organization"] });
    },
  });
}

export function useDeleteAdminTeam() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => adminApi.deleteAdminTeam(id),
    onSuccess: () => {
      void qc.invalidateQueries({ queryKey: adminKeys.organization.tree() });
      void qc.invalidateQueries({ queryKey: [...adminKeys.all, "organization"] });
    },
  });
}

export function useAdminPositions(page = 1, search?: string) {
  return useQuery({
    queryKey: adminKeys.organization.positions(page, search),
    queryFn: () => adminApi.getAdminPositions({ pageNumber: page, pageSize: 20, search }),
  });
}

export function useCreateAdminPosition() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (payload: CreatePositionPayload) => adminApi.createAdminPosition(payload),
    onSuccess: () => {
      void qc.invalidateQueries({ queryKey: adminKeys.organization.tree() });
      void qc.invalidateQueries({ queryKey: [...adminKeys.all, "organization"] });
    },
  });
}

export function useUpdateAdminPosition() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: ({ id, title }: { id: string; title: string }) => adminApi.updateAdminPosition(id, title),
    onSuccess: () => {
      void qc.invalidateQueries({ queryKey: adminKeys.organization.tree() });
      void qc.invalidateQueries({ queryKey: [...adminKeys.all, "organization"] });
    },
  });
}

export function useDeleteAdminPosition() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => adminApi.deleteAdminPosition(id),
    onSuccess: () => {
      void qc.invalidateQueries({ queryKey: adminKeys.organization.tree() });
      void qc.invalidateQueries({ queryKey: [...adminKeys.all, "organization"] });
    },
  });
}

export function useAdminAuditLogs(filters: adminApi.AuditFilterParams) {
  return useQuery({
    queryKey: adminKeys.audit.list(filters),
    queryFn: () => adminApi.getAdminAuditLogs(filters),
  });
}

export function useAdminAuditLog(id: string) {
  return useQuery({
    queryKey: adminKeys.audit.detail(id),
    queryFn: () => adminApi.getAdminAuditLog(id),
    enabled: Boolean(id),
  });
}

export function useAdminSettings(page = 1, category?: SettingCategory) {
  return useQuery({
    queryKey: adminKeys.settings.list(page, category),
    queryFn: () => adminApi.getAdminSettings({ pageNumber: page, pageSize: 20, category }),
  });
}

export function useCreateAdminSetting() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (payload: CreateSettingPayload) => adminApi.createAdminSetting(payload),
    onSuccess: () => void qc.invalidateQueries({ queryKey: [...adminKeys.all, "settings"] }),
  });
}

export function useUpdateAdminSetting() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: ({ id, payload }: { id: string; payload: UpdateSettingPayload }) =>
      adminApi.updateAdminSetting(id, payload),
    onSuccess: () => void qc.invalidateQueries({ queryKey: [...adminKeys.all, "settings"] }),
  });
}

export function useDeleteAdminSetting() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (settingId: string) => adminApi.deleteAdminSetting(settingId),
    onSuccess: () => void qc.invalidateQueries({ queryKey: [...adminKeys.all, "settings"] }),
  });
}

export function useAdminNotificationTemplates(
  page = 1,
  search?: string,
  type?: NotificationTemplateType,
) {
  return useQuery({
    queryKey: adminKeys.notificationTemplates.list(page, search, type),
    queryFn: () => adminApi.getAdminNotificationTemplates({ pageNumber: page, pageSize: 20, search, type }),
  });
}

export function useCreateAdminNotificationTemplate() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (payload: CreateNotificationTemplatePayload) =>
      adminApi.createAdminNotificationTemplate(payload),
    onSuccess: () => void qc.invalidateQueries({ queryKey: [...adminKeys.all, "notification-templates"] }),
  });
}

export function useAdminNotificationTemplate(id: string) {
  return useQuery({
    queryKey: adminKeys.notificationTemplates.detail(id),
    queryFn: () => adminApi.getAdminNotificationTemplate(id),
    enabled: Boolean(id),
  });
}

export function useUpdateAdminNotificationTemplate(id: string) {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (payload: UpdateNotificationTemplatePayload) =>
      adminApi.updateAdminNotificationTemplate(id, payload),
    onSuccess: () => {
      void qc.invalidateQueries({ queryKey: adminKeys.notificationTemplates.detail(id) });
      void qc.invalidateQueries({ queryKey: [...adminKeys.all, "notification-templates"] });
    },
  });
}

export function useDeleteAdminNotificationTemplate() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (templateId: string) => adminApi.deleteAdminNotificationTemplate(templateId),
    onSuccess: () => void qc.invalidateQueries({ queryKey: [...adminKeys.all, "notification-templates"] }),
  });
}

export function useAdminFiles(page = 1, search?: string, folderId?: string) {
  return useQuery({
    queryKey: adminKeys.files.list(page, search, folderId),
    queryFn: () => adminApi.getAdminFiles({ pageNumber: page, pageSize: 20, search, folderId }),
  });
}

export function useAdminFolders(page = 1, parentFolderId?: string) {
  return useQuery({
    queryKey: adminKeys.files.folders(page, parentFolderId),
    queryFn: () => adminApi.getAdminFolders(page, 20, parentFolderId),
  });
}

export function useUploadAdminFile() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: ({ file, folderId }: { file: File; folderId?: string }) =>
      adminApi.uploadAdminFile(file, folderId),
    onSuccess: () => void qc.invalidateQueries({ queryKey: [...adminKeys.all, "files"] }),
  });
}

export function useAdminFile(id: string) {
  return useQuery({
    queryKey: adminKeys.files.detail(id),
    queryFn: () => adminApi.getAdminFile(id),
    enabled: Boolean(id),
  });
}

export function useDeleteAdminFile() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (fileId: string) => adminApi.deleteAdminFile(fileId),
    onSuccess: () => void qc.invalidateQueries({ queryKey: [...adminKeys.all, "files"] }),
  });
}

export function useCreateAdminFolder() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (payload: CreateFolderPayload) => adminApi.createAdminFolder(payload),
    onSuccess: () => void qc.invalidateQueries({ queryKey: [...adminKeys.all, "files"] }),
  });
}

export function useDeleteAdminFolder() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (folderId: string) => adminApi.deleteAdminFolder(folderId),
    onSuccess: () => void qc.invalidateQueries({ queryKey: [...adminKeys.all, "files"] }),
  });
}

export function useGrantAdminFileAccess(fileId: string) {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (payload: GrantFileAccessPayload) => adminApi.grantAdminFileAccess(fileId, payload),
    onSuccess: () => void qc.invalidateQueries({ queryKey: adminKeys.files.detail(fileId) }),
  });
}

export function useAdminDashboards(userId?: string) {
  return useQuery({
    queryKey: adminKeys.dashboards.list(userId),
    queryFn: () => adminApi.getAdminDashboards(userId),
  });
}

export function useAdminDashboard(id: string) {
  return useQuery({
    queryKey: adminKeys.dashboards.detail(id),
    queryFn: () => adminApi.getAdminDashboard(id),
    enabled: Boolean(id),
  });
}

export function useCreateAdminDashboard() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (payload: CreateDashboardPayload) => adminApi.createAdminDashboard(payload),
    onSuccess: () => void qc.invalidateQueries({ queryKey: [...adminKeys.all, "dashboards"] }),
  });
}

export function useAddAdminDashboardWidget(dashboardId: string) {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (payload: AddWidgetPayload) => adminApi.addAdminDashboardWidget(dashboardId, payload),
    onSuccess: () => void qc.invalidateQueries({ queryKey: adminKeys.dashboards.detail(dashboardId) }),
  });
}

export { AuditAction };
