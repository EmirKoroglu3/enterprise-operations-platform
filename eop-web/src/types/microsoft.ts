export enum MicrosoftConnectionStatus {
  Disconnected = 0,
  Connected = 1,
  Expired = 2,
  Error = 3,
}

export enum MicrosoftProviderKind {
  Graph = 0,
  Teams = 1,
  Outlook = 2,
  Exchange = 3,
  SharePoint = 4,
  OneDrive = 5,
}

export enum MicrosoftSyncStatus {
  Pending = 0,
  Running = 1,
  Completed = 2,
  Failed = 3,
  Cancelled = 4,
}

export enum MicrosoftProviderHealthStatus {
  Unknown = 0,
  Healthy = 1,
  Degraded = 2,
  Unhealthy = 3,
}

export enum MicrosoftMailQueueStatus {
  Pending = 0,
  Sending = 1,
  Sent = 2,
  Failed = 3,
}

export type MicrosoftTenantConfig = {
  id: string;
  microsoftTenantId: string;
  clientId: string;
  redirectUri: string;
  graphScopes: string;
  isEnabled: boolean;
  teamsEnabled: boolean;
  outlookEnabled: boolean;
  exchangeEnabled: boolean;
  sharePointEnabled: boolean;
  oneDriveEnabled: boolean;
  sharePointSiteUrl?: string | null;
  oneDriveDriveId?: string | null;
  hasClientSecret: boolean;
  lastHealthCheckAt?: string | null;
};

export type MicrosoftUserConnection = {
  id: string;
  userId: string;
  microsoftUserId: string;
  microsoftUserPrincipalName: string;
  status: MicrosoftConnectionStatus;
  isDefault: boolean;
  accessTokenExpiresAt: string;
  scopes?: string | null;
  lastError?: string | null;
  connectedAt?: string | null;
};

export type MicrosoftDashboard = {
  isConfigured: boolean;
  isConnected: boolean;
  activeConnections: number;
  pendingSyncJobs: number;
  failedSyncJobsLast24h: number;
  apiCallsLast24h: number;
  failedApiCallsLast24h: number;
  mailQueuePending: number;
  providerHealth: MicrosoftProviderHealth[];
  recentSyncJobs: MicrosoftSyncJob[];
  recentApiCalls: MicrosoftApiCallLog[];
};

export type MicrosoftProviderHealth = {
  provider: MicrosoftProviderKind;
  status: MicrosoftProviderHealthStatus;
  message?: string | null;
  checkedAt: string;
  failedCallsLastHour: number;
  tokenExpiresAt?: string | null;
  lastSyncAt?: string | null;
};

export type MicrosoftSyncJob = {
  id: string;
  provider: MicrosoftProviderKind;
  syncType: number;
  status: MicrosoftSyncStatus;
  itemsProcessed: number;
  itemsFailed: number;
  errorMessage?: string | null;
  startedAt?: string | null;
  completedAt?: string | null;
  createdAt: string;
};

export type MicrosoftApiCallLog = {
  id: string;
  provider: MicrosoftProviderKind;
  operation: string;
  status: number;
  httpStatusCode: number;
  durationMs: number;
  errorMessage?: string | null;
  calledAt: string;
};

export type PaginatedList<T> = {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
};
