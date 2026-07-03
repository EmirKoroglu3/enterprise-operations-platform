using EOP.Domain.Meetings.Enums;

namespace EOP.Application.Meetings.AgendaMinutes.Models;

// Agenda
public sealed record AgendaItemDto(
    Guid Id,
    Guid MeetingId,
    Guid? ParentAgendaItemId,
    string Title,
    string? Notes,
    AgendaItemStatus Status,
    int OrderIndex,
    int EstimatedDurationMinutes,
    int? ActualDurationMinutes,
    Guid OwnerUserId,
    Guid? DepartmentId,
    Guid? CategoryId,
    bool IsPrivate,
    DateTimeOffset? StartedAt,
    DateTimeOffset? FinishedAt,
    IReadOnlyList<Guid> TagIds,
    IReadOnlyList<Guid> PrivateViewerUserIds,
    IReadOnlyList<AgendaAttachmentDto> Attachments);

public sealed record AgendaAttachmentDto(
    Guid Id,
    AttachmentKind Kind,
    string Name,
    string? Url,
    string? StorageKey,
    string? ContentType,
    long? SizeInBytes);

public sealed record CreateAgendaItemRequest(
    string Title,
    int OrderIndex,
    string? Notes = null,
    int EstimatedDurationMinutes = 15,
    Guid? ParentAgendaItemId = null,
    Guid? DepartmentId = null,
    Guid? CategoryId = null,
    bool IsPrivate = false,
    IReadOnlyList<Guid>? TagIds = null,
    IReadOnlyList<Guid>? PrivateViewerUserIds = null);

public sealed record UpdateAgendaItemRequest(
    string Title,
    string? Notes,
    int EstimatedDurationMinutes,
    Guid OwnerUserId,
    Guid? DepartmentId,
    Guid? CategoryId,
    bool IsPrivate,
    IReadOnlyList<Guid>? TagIds = null,
    IReadOnlyList<Guid>? PrivateViewerUserIds = null);

public sealed record ReorderAgendaItemsRequest(IReadOnlyList<AgendaItemOrderEntry> Items);

public sealed record AgendaItemOrderEntry(Guid AgendaItemId, int OrderIndex);

public sealed record AgendaCategoryDto(Guid Id, string Name, string Code, string? Color, bool IsActive);
public sealed record AgendaTagDto(Guid Id, string Name, string Color);
public sealed record AgendaTemplateDto(Guid Id, string Name, string? Description, AgendaTemplateStatus Status, int ItemCount);

// Session
public sealed record MeetingSessionDto(
    Guid Id,
    Guid MeetingId,
    MeetingSessionStatus Status,
    DateTimeOffset? ActualStartAt,
    DateTimeOffset? ActualEndAt,
    int TotalDurationSeconds,
    int TotalPausedSeconds,
    Guid? CurrentAgendaItemId);

// Minutes
public sealed record MeetingMinutesDto(
    Guid Id,
    Guid MeetingId,
    MinutesStatus Status,
    DateTimeOffset? PublishedAt,
    int VersionNumber,
    IReadOnlyList<MinutesSectionDto> Sections);

public sealed record MinutesSectionDto(
    Guid Id,
    string Title,
    string ContentHtml,
    int OrderIndex,
    Guid? AgendaItemId,
    IReadOnlyList<SpeakerEntryDto> SpeakerEntries,
    IReadOnlyList<MinutesCommentDto> Comments,
    IReadOnlyList<AgendaAttachmentDto> Attachments);

public sealed record SpeakerEntryDto(Guid Id, Guid SpeakerUserId, string Note, DateTimeOffset NotedAt);
public sealed record MinutesCommentDto(Guid Id, string Content, Guid? MentionedUserId, Guid AuthorUserId, DateTimeOffset CreatedAt);

public sealed record CreateMinutesSectionRequest(string Title, string ContentHtml, int OrderIndex, Guid? AgendaItemId = null);
public sealed record UpdateMinutesSectionRequest(string Title, string ContentHtml, Guid? AgendaItemId);
public sealed record AddSpeakerNoteRequest(Guid SpeakerUserId, string Note, DateTimeOffset NotedAt);
public sealed record AddMinutesCommentRequest(string Content, Guid? MentionedUserId);
public sealed record MinutesVersionDto(Guid Id, int VersionNumber, DateTimeOffset CreatedAt);

// Discussion
public sealed record DiscussionItemDto(
    Guid Id,
    Guid MeetingId,
    Guid? AgendaItemId,
    string Title,
    string? Summary,
    DiscussionStatus Status,
    IReadOnlyList<Guid> ParticipantUserIds);

public sealed record CreateDiscussionRequest(string Title, string? Summary, Guid? AgendaItemId, IReadOnlyList<Guid>? ParticipantUserIds);
public sealed record UpdateDiscussionRequest(string Title, string? Summary, DiscussionStatus Status);

// Foundation
public sealed record PendingDecisionDto(
    Guid Id, Guid MeetingId, string Title, string? Description,
    PendingDecisionStatus Status, Guid? MinutesSectionId, Guid? DiscussionItemId);

public sealed record CreatePendingDecisionRequest(
    string Title, string? Description, Guid? MinutesSectionId, Guid? DiscussionItemId);

public sealed record PendingActionItemDto(
    Guid Id, Guid MeetingId, string Title, string? Description,
    Guid? ResponsibleUserId, DateTimeOffset? DueDate, MeetingPriority Priority,
    PendingActionItemStatus Status, Guid? MinutesSectionId);

public sealed record CreatePendingActionItemRequest(
    string Title, string? Description, Guid? ResponsibleUserId,
    DateTimeOffset? DueDate, MeetingPriority Priority, Guid? MinutesSectionId);

// Timeline
public sealed record TimelineEventDto(
    Guid Id,
    TimelineEventType EventType,
    string Description,
    DateTimeOffset OccurredAt,
    Guid? RelatedEntityId,
    Guid? ActorUserId);
