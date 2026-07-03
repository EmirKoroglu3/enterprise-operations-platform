# Notification Platform — Sequence Diagrams

## 1. Event-Driven Notification Trigger

```mermaid
sequenceDiagram
    participant Module as Business Module
    participant Pub as INotificationTriggerPublisher
    participant Bus as IEventPublisher
    participant Handler as NotificationTriggerIntegrationEventHandler
    participant Svc as NotificationService
    participant Engine as NotificationDeliveryEngine

    Module->>Pub: PublishAsync(NotificationTriggerPayload)
    Pub->>Bus: NotificationTriggerIntegrationEvent
    Bus->>Handler: HandleAsync
    Handler->>Svc: DispatchNotificationAsync
    Svc->>Svc: Create Notification + Inbox + Deliveries
    Svc->>Engine: Schedule channel jobs (Hangfire)
```

## 2. Immediate Delivery (In-App + SignalR)

```mermaid
sequenceDiagram
    participant HF as Hangfire
    participant Proc as NotificationBackgroundJobProcessor
    participant Svc as NotificationService
    participant InApp as InAppNotificationSender
    participant SR as SignalRNotificationSender
    participant Hub as NotificationHub
    participant UI as Next.js Client

    HF->>Proc: notification.inapp / notification.signalr
    Proc->>Svc: ProcessDeliveryAsync(deliveryId)
    alt In-App
        Svc->>InApp: Deliver (persist inbox state)
    else SignalR
        Svc->>SR: SendToUserAsync(ReceiveNotification)
        SR->>Hub: user:{userId} group
        Hub-->>UI: Real-time push
    end
    Svc->>Svc: Mark delivery Delivered / Failed
```

## 3. User Preferences & Quiet Hours

```mermaid
sequenceDiagram
    participant User as User
    participant API as NotificationsController
    participant Svc as NotificationService
    participant DB as PostgreSQL

    User->>API: PUT /preferences/me
    API->>Svc: UpdateMyPreferencesAsync
    Svc->>DB: Upsert NotificationUserPreference
    Note over Svc: On dispatch, enabled channels + quiet hours + digest mode applied
```

## 4. Inbox Operations

```mermaid
sequenceDiagram
    participant UI as Inbox UI
    participant API as NotificationsController
    participant Svc as NotificationService

    UI->>API: GET /inbox?inboxState=Unread
    API->>Svc: SearchInboxAsync
    UI->>API: POST /inbox/{id}/read
    API->>Svc: MarkInboxReadAsync
    UI->>API: POST /inbox/{id}/snooze
    API->>Svc: SnoozeInboxItemAsync
```

## 5. Scheduled & Retry Delivery

```mermaid
sequenceDiagram
    participant Svc as NotificationService
    participant Engine as NotificationDeliveryEngine
    participant HF as Hangfire
    participant Proc as NotificationBackgroundJobProcessor

    Svc->>Engine: Schedule delayed delivery
    Engine->>HF: ScheduleOneTimeAsync(notification.*)
    HF-->>Proc: Execute at scheduled time
    alt Failure
        Proc->>Svc: MarkFailed + retry if attempts remain
        Svc->>HF: Re-queue with backoff
    else Success
        Proc->>Svc: MarkDelivered
    end
```

## 6. Stub External Channels

```mermaid
sequenceDiagram
    participant Proc as NotificationBackgroundJobProcessor
    participant Svc as NotificationService
    participant Stub as StubEmail/Teams/SMS/Webhook/Push

    Proc->>Svc: ProcessDeliveryAsync
    Svc->>Stub: Send (NotImplemented / log only)
    Note over Stub: Provider integration deferred — abstraction ready
```
