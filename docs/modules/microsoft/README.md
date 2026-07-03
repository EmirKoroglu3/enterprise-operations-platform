# Microsoft 365 Integration Module

Enterprise Microsoft 365 integration via Microsoft Graph API.

## Architecture

- **BuildingBlocks**: `IMicrosoftGraphProvider`, `ITeamsProvider`, `IOutlookProvider`, `IExchangeProvider`, `ISharePointProvider`, `IOneDriveProvider`
- **Infrastructure**: Graph SDK implementations only in `EOP.Infrastructure/Microsoft`
- **Application**: `IMicrosoft365Service`, CQRS commands/queries
- **API**: `/api/microsoft`

## Features

- OAuth2 / Entra ID (authorization code + client credentials)
- Encrypted token storage
- Teams, Outlook, Exchange, SharePoint, OneDrive providers
- Background sync via Hangfire (`microsoft.sync`, `microsoft.mail`, `microsoft.token-refresh`)
- Monitoring: API logs, provider health, dashboard

## Permissions

| Code | Description |
|------|-------------|
| `microsoft.read` | Read integration status |
| `microsoft.manage` | Teams/Exchange operations |
| `microsoft.connect` | User account connections |
| `microsoft.sync` | Trigger synchronization |
| `microsoft.admin` | Tenant config, logs, health |

## Configuration

`appsettings.json` → `Microsoft365` section. Tenant secrets stored encrypted in `microsoft_tenant_registrations`.
