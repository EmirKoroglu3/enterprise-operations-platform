"use client";

import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";

import * as api from "@/lib/api/search";

export const searchKeys = {
  all: ["search"] as const,
  results: (q: string) => [...searchKeys.all, "results", q] as const,
  suggestions: (prefix: string) => [...searchKeys.all, "suggestions", prefix] as const,
  history: () => [...searchKeys.all, "history"] as const,
  saved: () => [...searchKeys.all, "saved"] as const,
  dashboard: () => [...searchKeys.all, "dashboard"] as const,
};

export function useGlobalSearch(query: string, enabled = true) {
  return useQuery({
    queryKey: searchKeys.results(query),
    queryFn: () => api.globalSearch(query),
    enabled: enabled && query.length >= 2,
  });
}

export function useSearchSuggestions(prefix: string) {
  return useQuery({
    queryKey: searchKeys.suggestions(prefix),
    queryFn: () => api.getSuggestions(prefix),
    enabled: prefix.length >= 1,
  });
}

export function useSearchHistory() {
  return useQuery({ queryKey: searchKeys.history(), queryFn: api.getSearchHistory });
}

export function useSavedSearches() {
  return useQuery({ queryKey: searchKeys.saved(), queryFn: api.getSavedSearches });
}

export function useSearchDashboard() {
  return useQuery({ queryKey: searchKeys.dashboard(), queryFn: api.getSearchDashboard });
}

export function useSearchMutations() {
  const qc = useQueryClient();
  const invalidate = () => qc.invalidateQueries({ queryKey: searchKeys.all });

  return {
    saveSearch: useMutation({ mutationFn: api.saveSearch, onSuccess: invalidate }),
    deleteSaved: useMutation({ mutationFn: api.deleteSavedSearch, onSuccess: invalidate }),
    triggerIndex: useMutation({ mutationFn: api.triggerIndexJob, onSuccess: invalidate }),
    advancedSearch: useMutation({ mutationFn: api.advancedSearch }),
  };
}
