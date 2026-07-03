"use client";

import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";

import * as api from "@/lib/api/documents";
import { useDocumentsStore } from "@/stores/documents-store";

import type { DocumentSearchFilter } from "@/types/documents";

export const documentKeys = {
  all: ["documents"] as const,
  search: (params: Record<string, unknown>) => [...documentKeys.all, "search", params] as const,
  detail: (id: string) => [...documentKeys.all, "detail", id] as const,
  versions: (id: string) => [...documentKeys.all, "versions", id] as const,
  dashboard: () => [...documentKeys.all, "dashboard"] as const,
  folders: (parentId?: string) => [...documentKeys.all, "folders", parentId ?? "root"] as const,
  shared: () => [...documentKeys.all, "shared"] as const,
  preview: (id: string) => [...documentKeys.all, "preview", id] as const,
};

function useRefreshInterval() {
  const autoRefresh = useDocumentsStore((s) => s.autoRefresh);
  const ms = useDocumentsStore((s) => s.refreshIntervalMs);
  return autoRefresh ? ms : false;
}

export function useDocumentsSearch(params: {
  pageNumber: number;
  pageSize: number;
  filter?: DocumentSearchFilter;
}) {
  const p = { pageNumber: params.pageNumber, pageSize: params.pageSize, filter: params.filter };
  return useQuery({
    queryKey: documentKeys.search(p),
    queryFn: () => api.searchDocuments(p),
    refetchInterval: useRefreshInterval(),
  });
}

export function useDocument(id: string) {
  return useQuery({
    queryKey: documentKeys.detail(id),
    queryFn: () => api.getDocument(id),
    enabled: Boolean(id),
  });
}

export function useDocumentVersions(id: string) {
  return useQuery({
    queryKey: documentKeys.versions(id),
    queryFn: () => api.getDocumentVersions(id),
    enabled: Boolean(id),
  });
}

export function useDocumentDashboard() {
  return useQuery({
    queryKey: documentKeys.dashboard(),
    queryFn: api.getDocumentDashboard,
    refetchInterval: useRefreshInterval(),
  });
}

export function useDocumentFolders(parentFolderId?: string) {
  return useQuery({
    queryKey: documentKeys.folders(parentFolderId),
    queryFn: () => api.getDocumentFolders(parentFolderId),
  });
}

export function useSharedDocuments() {
  return useQuery({
    queryKey: documentKeys.shared(),
    queryFn: api.getSharedWithMe,
  });
}

export function useDocumentPreview(id: string) {
  return useQuery({
    queryKey: documentKeys.preview(id),
    queryFn: () => api.getDocumentPreviewInfo(id),
    enabled: Boolean(id),
  });
}

export function useDocumentMutations() {
  const qc = useQueryClient();
  const invalidate = () => qc.invalidateQueries({ queryKey: documentKeys.all });

  return {
    upload: useMutation({
      mutationFn: ({ file, ...params }: { file: File; folderId?: string; keywords?: string; description?: string }) =>
        api.uploadDocument(file, params),
      onSuccess: invalidate,
    }),
    favorite: useMutation({
      mutationFn: ({ id, isFavorite }: { id: string; isFavorite: boolean }) =>
        api.toggleDocumentFavorite(id, isFavorite),
      onSuccess: invalidate,
    }),
    checkout: useMutation({ mutationFn: api.checkoutDocument, onSuccess: invalidate }),
    checkin: useMutation({ mutationFn: api.checkinDocument, onSuccess: invalidate }),
    delete: useMutation({ mutationFn: api.deleteDocument, onSuccess: invalidate }),
    restore: useMutation({
      mutationFn: ({ id, versionNumber, comment }: { id: string; versionNumber: number; comment?: string }) =>
        api.restoreDocumentVersion(id, versionNumber, comment),
      onSuccess: invalidate,
    }),
  };
}
