export enum DocumentCheckoutState {
  Available = 0,
  CheckedOut = 1,
  Locked = 2,
}

export enum DocumentRelatedModule {
  System = 0,
  Meetings = 1,
  Agenda = 2,
  Minutes = 3,
  Decisions = 4,
  Tasks = 5,
  Workflows = 6,
  Notifications = 7,
  Administration = 8,
}

export enum DocumentShareLinkStatus {
  Active = 0,
  Expired = 1,
  Revoked = 2,
  Exhausted = 3,
}

export enum DocumentAuditAction {
  Upload = 0,
  Download = 1,
  Edit = 2,
  Delete = 3,
  Restore = 4,
  Share = 5,
  VersionChange = 6,
  Checkout = 7,
  Checkin = 8,
  Lock = 9,
  Unlock = 10,
}

export enum DocumentPreviewType {
  Pdf = 0,
  Image = 1,
  Office = 2,
  Unsupported = 99,
}

export type DocumentListItem = {
  id: string;
  fileName: string;
  contentType: string;
  sizeInBytes: number;
  currentVersion: number;
  versionLabel: string;
  folderId?: string | null;
  ownerUserId: string;
  categoryId?: string | null;
  typeId?: string | null;
  checkoutState: DocumentCheckoutState;
  isFavorite: boolean;
  createdAt: string;
  updatedAt?: string | null;
};

export type DocumentVersion = {
  versionNumber: number;
  majorVersion: number;
  minorVersion: number;
  isMajorVersion: boolean;
  comment?: string | null;
  versionLabel: string;
  sizeInBytes: number;
  createdAt: string;
  createdByUserId: string;
};

export type DocumentMetadata = {
  id: string;
  ownerUserId: string;
  authorUserId?: string | null;
  ownerDepartmentId?: string | null;
  ownerCompanyId?: string | null;
  categoryId?: string | null;
  typeId?: string | null;
  relatedModule: DocumentRelatedModule;
  relatedEntityType?: string | null;
  relatedEntityId?: string | null;
  keywords?: string | null;
  customMetadataJson?: string | null;
  description?: string | null;
};

export type DocumentDetail = {
  id: string;
  fileName: string;
  contentType: string;
  sizeInBytes: number;
  currentVersion: number;
  versionLabel: string;
  folderId?: string | null;
  metadata: DocumentMetadata;
  versions: DocumentVersion[];
  tags: { id: string; name: string; createdAt: string }[];
  checkout?: {
    id: string;
    state: DocumentCheckoutState;
    checkedOutByUserId?: string | null;
    checkedOutAt?: string | null;
    lockReason?: string | null;
  } | null;
  createdAt: string;
  updatedAt?: string | null;
};

export type DocumentFolder = {
  id: string;
  name: string;
  path: string;
  parentFolderId?: string | null;
  createdAt: string;
};

export type DocumentFavorite = {
  id: string;
  storedFileId: string;
  fileName: string;
  contentType: string;
  favoritedAt: string;
};

export type SharedDocumentListItem = {
  shareLinkId: string;
  storedFileId: string;
  fileName: string;
  contentType: string;
  sharedByUserId: string;
  expiresAt?: string | null;
  status: DocumentShareLinkStatus;
  sharedAt: string;
};

export type DocumentDashboard = {
  totalDocuments: number;
  totalFolders: number;
  checkedOutCount: number;
  sharedLinksActive: number;
  favoritesCount: number;
  recentAccessCount: number;
  totalStorageBytes: number;
  recentDocuments: DocumentListItem[];
  mostDownloaded: { documentId: string; fileName: string; downloadCount: number }[];
  recentAudit: {
    id: string;
    storedFileId: string;
    action: DocumentAuditAction;
    detailsJson?: string | null;
    performedByUserId: string;
    performedAt: string;
  }[];
  versionActivity: {
    id: string;
    storedFileId: string;
    action: DocumentAuditAction;
    detailsJson?: string | null;
    performedByUserId: string;
    performedAt: string;
  }[];
};

export type DocumentVersionCompare = {
  left: DocumentVersion;
  right: DocumentVersion;
  sizeChanged: boolean;
  labelChanged: boolean;
  sizeDifferenceInBytes: number;
  summary: string;
};

export type DocumentSearchFilter = {
  folderId?: string;
  categoryId?: string;
  typeId?: string;
  authorUserId?: string;
  ownerDepartmentId?: string;
  relatedModule?: DocumentRelatedModule;
  tagId?: string;
  keywords?: string;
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

export type DocumentPreviewInfo = {
  documentId: string;
  versionNumber?: number | null;
  previewType: DocumentPreviewType;
  contentType: string;
  isSupported: boolean;
  message?: string | null;
};
