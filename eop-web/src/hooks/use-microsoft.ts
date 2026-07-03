"use client";

import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";

import * as api from "@/lib/api/microsoft";
import { useMicrosoftStore } from "@/stores/microsoft-store";

export const microsoftKeys = {
  all: ["microsoft"] as const,
  config: () => [...microsoftKeys.all, "config"] as const,
  dashboard: () => [...microsoftKeys.all, "dashboard"] as const,
  connections: () => [...microsoftKeys.all, "connections"] as const,
  health: () => [...microsoftKeys.all, "health"] as const,
};

function useRefreshInterval() {
  const autoRefresh = useMicrosoftStore((s) => s.autoRefresh);
  const ms = useMicrosoftStore((s) => s.refreshIntervalMs);
  return autoRefresh ? ms : false;
}

export function useMicrosoftDashboard() {
  return useQuery({
    queryKey: microsoftKeys.dashboard(),
    queryFn: api.getMicrosoftDashboard,
    refetchInterval: useRefreshInterval(),
  });
}

export function useMicrosoftConfig() {
  return useQuery({ queryKey: microsoftKeys.config(), queryFn: api.getMicrosoftConfig });
}

export function useMicrosoftConnections() {
  return useQuery({ queryKey: microsoftKeys.connections(), queryFn: api.getMicrosoftConnections });
}

export function useMicrosoftHealth() {
  return useQuery({ queryKey: microsoftKeys.health(), queryFn: api.getMicrosoftHealth });
}

export function useMicrosoftMutations() {
  const qc = useQueryClient();
  const invalidate = () => qc.invalidateQueries({ queryKey: microsoftKeys.all });

  return {
    connect: useMutation({
      mutationFn: () => api.getMicrosoftAuthorizeUrl(),
      onSuccess: (data) => {
        window.location.href = data.authorizationUrl;
      },
    }),
    disconnect: useMutation({ mutationFn: api.disconnectMicrosoft, onSuccess: invalidate }),
    refreshConnection: useMutation({ mutationFn: api.refreshMicrosoftConnection, onSuccess: invalidate }),
    refreshHealth: useMutation({ mutationFn: api.refreshMicrosoftHealth, onSuccess: invalidate }),
    syncSharePoint: useMutation({ mutationFn: () => api.triggerSharePointSync(), onSuccess: invalidate }),
    syncOneDrive: useMutation({ mutationFn: () => api.triggerOneDriveSync(), onSuccess: invalidate }),
  };
}
