# Microsoft 365 Integration Sequence

## OAuth Connection Flow

```mermaid
sequenceDiagram
    participant User
    participant Web as eop-web
    participant API as EOP.Api
    participant Svc as Microsoft365Service
    participant Graph as MicrosoftGraphProvider
    participant Entra as Microsoft Entra ID

    User->>Web: Bağlan
    Web->>API: GET /api/microsoft/connect/authorize
    API->>Svc: GetAuthorizationUrlAsync
    Svc-->>Web: authorizationUrl
    Web->>Entra: Redirect (OAuth2 code flow)
    Entra-->>Web: callback?code&state
    Web->>API: POST /api/microsoft/connect/callback
    API->>Svc: CompleteConnectionAsync
    Svc->>Graph: ExchangeAuthorizationCodeWithCredentialsAsync
    Graph->>Entra: Token endpoint
    Entra-->>Graph: access_token + refresh_token
    Svc-->>API: Encrypted tokens persisted
```

## SharePoint Sync Flow

```mermaid
sequenceDiagram
    participant API
    participant Svc as Microsoft365Service
    participant Jobs as Hangfire
    participant SP as SharePointProvider

    API->>Svc: POST /api/microsoft/sharepoint/sync
    Svc->>Jobs: microsoft.sync job
    Jobs->>Svc: ProcessSyncJobAsync
    Svc->>SP: SyncFolderAsync (Graph API)
```
