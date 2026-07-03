export type SearchEntityType =
  | "Meeting" | "AgendaItem" | "MeetingMinutes" | "Discussion" | "Decision"
  | "Task" | "Workflow" | "Notification" | "Document" | "User"
  | "Department" | "Company" | "Branch" | "Team" | "AuditLog" | "Microsoft365";

export type SearchSortBy = "Relevance" | "DateDesc" | "DateAsc" | "Title";
export type SearchIndexJobType = "Incremental" | "FullRebuild" | "Repair" | "Cleanup";

export type SearchFilter = {
  from?: string;
  to?: string;
  departmentId?: string;
  companyId?: string;
  branchId?: string;
  userId?: string;
  status?: string;
  priority?: string;
  tags?: string;
  entityTypes?: SearchEntityType[];
};

export type SearchResultItem = {
  indexEntryId: string;
  entityType: SearchEntityType;
  entityId: string;
  title: string;
  snippet?: string;
  highlight?: string;
  urlPath?: string;
  status?: string;
  priority?: string;
  tags?: string;
  entityTimestamp?: string;
  rank: number;
};

export type GlobalSearchResult = {
  items: SearchResultItem[];
  totalCount: number;
  groups: { entityType: SearchEntityType; count: number }[];
  related: SearchResultItem[];
  searchedAt: string;
};

export type SearchSuggestion = { text: string; hitCount: number; entityType?: SearchEntityType };

export type SearchHistoryItem = {
  id: string;
  query: string;
  resultCount: number;
  searchedAt: string;
  filterJson?: string;
};

export type SavedSearch = {
  id: string;
  name: string;
  query: string;
  filterJson?: string;
  isPinned: boolean;
  createdAt: string;
};

export type SearchDashboard = {
  topKeywords: { keyword: string; count: number }[];
  recentSearches: SearchHistoryItem[];
  performance: { averageQueryMs: number; queriesLast24h: number; activeProvider: string };
  indexHealth: {
    health: string;
    indexedCount: number;
    lastFullRebuildAt?: string;
    lastIncrementalAt?: string;
    lastError?: string;
  };
  failedIndexingJobs: number;
};
