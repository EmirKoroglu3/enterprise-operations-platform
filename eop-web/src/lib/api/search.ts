import { apiClient } from "@/lib/api/client";

import type {
  GlobalSearchResult,
  SavedSearch,
  SearchDashboard,
  SearchFilter,
  SearchHistoryItem,
  SearchIndexJobType,
  SearchSuggestion,
} from "@/types/search";

export function globalSearch(q: string, pageNumber = 1, pageSize = 20) {
  return apiClient<GlobalSearchResult>(
    `/api/search?q=${encodeURIComponent(q)}&pageNumber=${pageNumber}&pageSize=${pageSize}`,
  );
}

export function advancedSearch(body: { query?: string; filter: SearchFilter; pageNumber?: number; pageSize?: number }) {
  return apiClient<GlobalSearchResult>("/api/search/advanced", {
    method: "POST",
    body: JSON.stringify(body),
  });
}

export function getSuggestions(prefix: string) {
  return apiClient<SearchSuggestion[]>(`/api/search/suggestions?prefix=${encodeURIComponent(prefix)}`);
}

export function getSearchHistory() {
  return apiClient<SearchHistoryItem[]>("/api/search/history");
}

export function getSavedSearches() {
  return apiClient<SavedSearch[]>("/api/search/saved");
}

export function saveSearch(body: { name: string; query: string; filterJson?: string; isPinned?: boolean }) {
  return apiClient<string>("/api/search/saved", {
    method: "POST",
    body: JSON.stringify(body),
  });
}

export function deleteSavedSearch(id: string) {
  return apiClient<void>(`/api/search/saved/${id}`, {
    method: "DELETE",
    responseType: "void",
  });
}

export function getSearchDashboard() {
  return apiClient<SearchDashboard>("/api/search/dashboard");
}

export function triggerIndexJob(jobType: SearchIndexJobType) {
  return apiClient<void>(`/api/search/index/${jobType}`, {
    method: "POST",
    responseType: "void",
  });
}
