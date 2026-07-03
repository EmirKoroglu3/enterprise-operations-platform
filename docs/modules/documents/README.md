# Enterprise Document Management Platform

## Overview

The **Document Management Platform** provides enterprise-grade document storage, metadata, versioning, checkout, sharing, and audit capabilities on top of the existing `StoredFile` administration infrastructure.

**Storage:** Local (functional)  
**Prepared (stub) providers:** MinIO, Azure Blob, Amazon S3, SharePoint

## Core Concepts

| Concept | Description |
|---------|-------------|
| **StoredFile** | Binary document holder (administration entity) |
| **DocumentMetadata** | Owner, category, type, related module/entity, keywords |
| **DocumentCategoryDefinition** | Document category catalog |
| **DocumentTypeDefinition** | Document type catalog with allowed extensions |
| **DocumentTemplateDefinition** | Reusable templates linked to StoredFile |
| **DocumentTagDefinition** | Tag catalog with normalized names |
| **DocumentCheckout** | Check-out, check-in, lock states |
| **DocumentShareLink** | Internal and temporary share links |
| **DocumentDepartmentGrant** | Department-level permission grants |
| **DocumentAuditEntry** | Per-document audit trail |
| **DocumentFavorite / DocumentRecentAccess** | User favorites and recent access |

## Permissions

| Code | Purpose |
|------|---------|
| `documents.read` | Search, view, download, favorites, recent, dashboard |
| `documents.manage` | Upload, CRUD metadata, folders, versions, checkout |
| `documents.share` | Share links, user/role/department grants |

Document-level access is enforced via owner, `FileAccessGrant`, `DocumentDepartmentGrant`, and internal share links.

## API (Swagger tag: Documents)

```
GET/POST/PUT/DELETE  /api/documents/categories
GET/POST/PUT/DELETE  /api/documents/types
GET/POST/PUT/DELETE  /api/documents/templates
GET/POST/DELETE      /api/documents/tags
GET/POST             /api/documents
POST                 /api/documents/upload
GET                  /api/documents/{id}/download
GET/POST             /api/documents/{id}/versions
GET/POST/PUT/DELETE  /api/documents/folders
GET/POST             /api/documents/{id}/checkout|checkin|lock|unlock
GET/POST/DELETE      /api/documents/favorites, /api/documents/{id}/favorites
GET                  /api/documents/recent
POST                 /api/documents/{id}/share/internal|temporary
GET                  /api/documents/shared-with-me
GET                  /api/documents/shared/download/{token}
GET/POST/DELETE      /api/documents/{id}/permissions/*
GET                  /api/documents/dashboard
GET                  /api/documents/audit
GET                  /api/documents/{id}/preview
```

## Versioning

`FileVersion` supports semantic-style major/minor labels (`MajorVersion.MinorVersion`). Upload version endpoint accepts `isMajorVersion` and `comment`.

## Related Modules

Documents can be linked to meetings, agenda, minutes, decisions, tasks, workflows, and other modules via `DocumentRelatedModule` and `RelatedEntityId`.
