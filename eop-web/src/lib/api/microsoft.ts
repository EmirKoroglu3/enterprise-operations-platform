import { apiClient } from "@/lib/api/client";

import type {
  MicrosoftDashboard,
  MicrosoftProviderHealth,
  MicrosoftTenantConfig,
  MicrosoftUserConnection,
  PaginatedList,
} from "@/types/microsoft";

export const getMicrosoftConfig = () => apiClient<MicrosoftTenantConfig>("/api/microsoft/config");
export const getMicrosoftDashboard = () => apiClient<MicrosoftDashboard>("/api/microsoft/dashboard");
export const getMicrosoftConnections = () => apiClient<MicrosoftUserConnection[]>("/api/microsoft/connections");
export const getMicrosoftHealth = () => apiClient<MicrosoftProviderHealth[]>("/api/microsoft/health");
export const getMicrosoftAuthorizeUrl = () =>
  apiClient<{ authorizationUrl: string; state: string }>("/api/microsoft/connect/authorize");

export async function upsertMicrosoftConfig(body: Partial<MicrosoftTenantConfig> & {
  microsoftTenantId: string;
  clientId: string;
  clientSecret?: string;
  redirectUri: string;
  graphScopes: string;
}) {
  return apiClient<string>("/api/microsoft/config", {
    method: "PUT",
    body: JSON.stringify(body),
  });
}

export async function completeMicrosoftConnection(code: string, state: string) {
  return apiClient<MicrosoftUserConnection>("/api/microsoft/connect/callback", {
    method: "POST",
    body: JSON.stringify({ code, state }),
  });
}

export async function disconnectMicrosoft(connectionId: string) {
  return apiClient<void>(`/api/microsoft/connections/${connectionId}`, {
    method: "DELETE",
    responseType: "void",
  });
}

export async function refreshMicrosoftConnection(connectionId: string) {
  return apiClient<MicrosoftUserConnection>(`/api/microsoft/connections/${connectionId}/refresh`, {
    method: "POST",
  });
}

export async function triggerMicrosoftSync(body: { provider: number; syncType: number }) {
  return apiClient<string>("/api/microsoft/sync", {
    method: "POST",
    body: JSON.stringify(body),
  });
}

export async function triggerSharePointSync(incremental = true) {
  return apiClient<string>("/api/microsoft/sharepoint/sync", {
    method: "POST",
    body: JSON.stringify({ incremental }),
  });
}

export async function triggerOneDriveSync(incremental = true) {
  return apiClient<string>("/api/microsoft/onedrive/sync", {
    method: "POST",
    body: JSON.stringify({ incremental }),
  });
}

export async function refreshMicrosoftHealth() {
  return apiClient<void>("/api/microsoft/health/refresh", {
    method: "POST",
    responseType: "void",
  });
}

export const searchMicrosoftApiLogs = (page = 1) =>
  apiClient<PaginatedList<unknown>>(`/api/microsoft/api-logs?pageNumber=${page}&pageSize=20`);

export const searchMicrosoftSyncJobs = (page = 1) =>
  apiClient<PaginatedList<unknown>>(`/api/microsoft/sync-jobs?pageNumber=${page}&pageSize=20`);
