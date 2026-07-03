import { apiClient, apiClientBlob } from "@/lib/api/client";
import { API_BASE_URL } from "@/lib/constants";

import type {
  DocumentDashboard,
  DocumentDetail,
  DocumentFolder,
  DocumentListItem,
  DocumentPreviewInfo,
  DocumentSearchFilter,
  DocumentVersion,
  PaginatedList,
  SharedDocumentListItem,
} from "@/types/documents";

function appendSearchFilter(q: URLSearchParams, filter?: DocumentSearchFilter) {
  if (!filter) return;
  if (filter.folderId) q.set("folderId", filter.folderId);
  if (filter.categoryId) q.set("categoryId", filter.categoryId);
  if (filter.typeId) q.set("typeId", filter.typeId);
  if (filter.authorUserId) q.set("authorUserId", filter.authorUserId);
  if (filter.ownerDepartmentId) q.set("ownerDepartmentId", filter.ownerDepartmentId);
  if (filter.relatedModule != null) q.set("relatedModule", String(filter.relatedModule));
  if (filter.tagId) q.set("tagId", filter.tagId);
  if (filter.keywords) q.set("keywords", filter.keywords);
}

export async function searchDocuments(params: {
  pageNumber?: number;
  pageSize?: number;
  filter?: DocumentSearchFilter;
}): Promise<PaginatedList<DocumentListItem>> {
  const q = new URLSearchParams();
  if (params.pageNumber) q.set("pageNumber", String(params.pageNumber));
  if (params.pageSize) q.set("pageSize", String(params.pageSize));
  appendSearchFilter(q, params.filter);
  return apiClient(`/api/documents?${q.toString()}`);
}

export async function getDocument(id: string): Promise<DocumentDetail> {
  return apiClient(`/api/documents/${id}`);
}

export async function getDocumentVersions(id: string): Promise<DocumentVersion[]> {
  return apiClient(`/api/documents/${id}/versions`);
}

export async function getDocumentDashboard(): Promise<DocumentDashboard> {
  return apiClient("/api/documents/dashboard");
}

export async function getDocumentFolders(parentFolderId?: string): Promise<PaginatedList<DocumentFolder>> {
  const q = new URLSearchParams({ pageNumber: "1", pageSize: "100" });
  if (parentFolderId) q.set("parentFolderId", parentFolderId);
  return apiClient(`/api/documents/folders?${q.toString()}`);
}

export async function getSharedWithMe(): Promise<SharedDocumentListItem[]> {
  return apiClient("/api/documents/shared-with-me");
}

export async function getDocumentPreviewInfo(id: string): Promise<DocumentPreviewInfo> {
  return apiClient(`/api/documents/${id}/preview`);
}

export async function uploadDocument(
  file: File,
  params?: { folderId?: string; keywords?: string; description?: string; tagNames?: string },
): Promise<string> {
  const q = new URLSearchParams();
  if (params?.folderId) q.set("folderId", params.folderId);
  if (params?.keywords) q.set("keywords", params.keywords);
  if (params?.description) q.set("description", params.description);
  if (params?.tagNames) q.set("tagNames", params.tagNames);

  const form = new FormData();
  form.append("file", file);

  return apiClient(`/api/documents/upload?${q.toString()}`, {
    method: "POST",
    body: form,
  });
}

export function getDocumentDownloadUrl(id: string, version?: number): string {
  const q = version != null ? `?version=${version}` : "";
  return `${API_BASE_URL}/api/documents/${id}/download${q}`;
}

export async function downloadDocument(id: string, fileName: string, version?: number): Promise<void> {
  const q = version != null ? `?version=${version}` : "";
  const blob = await apiClientBlob(`/api/documents/${id}/download${q}`);
  const url = URL.createObjectURL(blob);
  const anchor = document.createElement("a");
  anchor.href = url;
  anchor.download = fileName;
  anchor.click();
  URL.revokeObjectURL(url);
}

export async function restoreDocumentVersion(
  id: string,
  versionNumber: number,
  comment?: string,
): Promise<number> {
  const q = comment ? `?comment=${encodeURIComponent(comment)}` : "";
  return apiClient(`/api/documents/${id}/versions/${versionNumber}/restore${q}`, {
    method: "POST",
  });
}

export async function compareDocumentVersions(
  id: string,
  leftVersion: number,
  rightVersion: number,
): Promise<import("@/types/documents").DocumentVersionCompare> {
  const q = new URLSearchParams({
    leftVersion: String(leftVersion),
    rightVersion: String(rightVersion),
  });
  return apiClient(`/api/documents/${id}/versions/compare?${q.toString()}`);
}

export async function toggleDocumentFavorite(id: string, isFavorite: boolean): Promise<void> {
  await apiClient(`/api/documents/${id}/favorites`, {
    method: isFavorite ? "DELETE" : "POST",
    responseType: "void",
  });
}

export async function checkoutDocument(id: string): Promise<void> {
  await apiClient(`/api/documents/${id}/checkout`, { method: "POST", responseType: "void" });
}

export async function checkinDocument(id: string): Promise<void> {
  await apiClient(`/api/documents/${id}/checkin`, { method: "POST", responseType: "void" });
}

export async function deleteDocument(id: string): Promise<void> {
  await apiClient(`/api/documents/${id}`, { method: "DELETE", responseType: "void" });
}

export type { DocumentSearchFilter };
