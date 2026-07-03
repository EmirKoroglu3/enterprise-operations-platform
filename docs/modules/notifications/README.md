# Enterprise Notification & Communication Platform

## Overview

The **Notification & Communication Platform** is the central communication hub for the Enterprise Operations Platform. It supports multi-channel delivery, user preferences, inbox management, templates, and event-driven triggers from all business modules.

**Functional channels:** In-App, SignalR  
**Prepared (stub) channels:** Email, Microsoft Teams, SMS, Push, Webhooks

## Core Concepts

| Concept | Description |
|---------|-------------|
| **NotificationMessage** | Core notification record (title, body, priority, source module) |
| **NotificationInboxItem** | Per-user inbox entry (read/unread, archive, snooze, pin) |
| **NotificationDelivery** | Per-channel delivery attempt with retry and history |
| **NotificationUserPreference** | User channel preferences, quiet hours, digest mode |
| **NotificationTypeDefinition** | Catalog of notification types |
| **NotificationCategoryDefinition** | Catalog of categories |
| **NotificationTemplate** | Reusable templates (administration entity, module API) |

## Channels

| Channel | Status |
|---------|--------|
| In-App | Functional |
| SignalR | Functional (`/hubs/notifications`) |
| Email | Provider abstraction (stub) |
| Teams | Provider abstraction (stub) |
| SMS | Provider abstraction (stub) |
| Push | Provider abstraction (stub) |
| Webhook | Provider abstraction (stub) |

## Event-Driven Triggers

Modules publish `NotificationTriggerIntegrationEvent` via `INotificationTriggerPublisher`:

- Meetings, Agenda, Minutes
- Decisions, Tasks, Workflows
- Background Jobs, Administration

Handler dispatches notifications through the delivery engine (Hangfire background jobs from Phase 9.1).

## Permissions

| Code | Purpose |
|------|---------|
| `notifications.read` | Inbox, dashboard, templates (read) |
| `notifications.manage` | CRUD types/categories/notifications, deliveries, templates |
| `notifications.preferences` | Own user preferences |
| `admin.notifications.manage` | Legacy admin template API |

## API (Swagger tag: Notifications)

```
GET/POST/PUT/DELETE  /api/notifications/types
GET/POST/PUT/DELETE  /api/notifications/categories
GET/POST/PUT/DELETE  /api/notifications
POST                 /api/notifications/dispatch
GET                  /api/notifications/inbox
GET                  /api/notifications/inbox/unread-count
POST                 /api/notifications/inbox/{id}/read|unread|archive|snooze|pin|unpin
DELETE               /api/notifications/inbox/{id}
GET/PUT              /api/notifications/preferences/me
GET                  /api/notifications/deliveries
POST                 /api/notifications/deliveries/{id}/retry
GET                  /api/notifications/dashboard
GET/POST/PUT/DELETE  /api/notifications/templates
```

SignalR hub: `GET /hubs/notifications` — method `ReceiveNotification`

## Frontend Routes

| Route | Purpose |
|-------|---------|
| `/notifications` | Notification Center |
| `/notifications/inbox` | Inbox (filter, read, archive, snooze, pin) |
| `/notifications/preferences` | User preferences |
| `/notifications/templates` | Template list |
| `/notifications/dashboard` | Delivery metrics |

## Delivery Engine

1. `DispatchNotificationAsync` creates notification + inbox + deliveries
2. `NotificationDeliveryEngine` schedules Hangfire jobs per channel
3. `NotificationBackgroundJobProcessor` calls `ProcessDeliveryAsync`
4. In-App / SignalR senders deliver; stubs log and skip external providers
5. Failed deliveries support retry with attempt tracking

## Related Documentation

- [Sequence diagrams](../architecture/notifications-sequence.md)
- [Phase 10 engineering report](../reviews/phase-10-notifications.md)
