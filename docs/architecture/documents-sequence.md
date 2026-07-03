# Document Management Platform — Sequence Diagrams

## 1. Document Upload with Metadata

```mermaid
sequenceDiagram
    participant User as User
    participant API as DocumentsController
    participant Med as MediatR
    participant Svc as DocumentService
    participant Storage as IDocumentStorageProvider
    participant DB as PostgreSQL

    User->>API: POST /api/documents/upload (multipart)
    API->>Med: UploadDocumentCommand
    Med->>Svc: UploadDocumentAsync
    Svc->>Storage: UploadAsync
    Storage-->>Svc: StoredFileReference
    Svc->>DB: StoredFile + DocumentMetadata + DocumentCheckout
    Svc->>DB: DocumentAuditEntry (Upload)
    Svc-->>API: documentId
```

## 2. Document Download with Permission Check

```mermaid
sequenceDiagram
    participant User as User
    participant API as DocumentsController
    participant Svc as DocumentService
    participant DB as PostgreSQL
    participant Storage as IDocumentStorageProvider

    User->>API: GET /api/documents/{id}/download
    API->>Svc: DownloadDocumentAsync
    Svc->>Svc: CanDownloadDocumentAsync (owner/grants/dept/share)
    alt Access denied
        Svc-->>API: 403 Forbidden
    else Access granted
        Svc->>Storage: DownloadAsync
        Svc->>DB: Audit + RecentAccess
        Svc-->>API: File stream
    end
```

## 3. Temporary Share Link Download

```mermaid
sequenceDiagram
    participant Guest as Anonymous User
    participant API as DocumentsController
    participant Svc as DocumentService
    participant DB as PostgreSQL
    participant Storage as IDocumentStorageProvider

    Guest->>API: GET /api/documents/shared/download/{token}
    API->>Svc: DownloadViaShareTokenAsync
    Svc->>DB: Validate DocumentShareLink (expiry, max downloads)
    Svc->>Storage: DownloadAsync
    Svc->>DB: RecordDownload + Audit
    Svc-->>API: File stream
```

## 4. Version Upload (Major/Minor)

```mermaid
sequenceDiagram
    participant User as User
    participant API as DocumentsController
    participant Svc as DocumentService
    participant DB as PostgreSQL

    User->>API: POST /api/documents/{id}/versions?isMajorVersion=true
    API->>Svc: UploadVersionAsync
    Svc->>Svc: Check checkout state
    Svc->>Svc: StoredFile.AddVersion (major/minor increment)
    Svc->>DB: FileVersion + Audit (VersionChange)
```
