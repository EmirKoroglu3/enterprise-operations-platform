using EOP.Application.Meetings.AgendaMinutes.Models;
using EOP.Domain.Meetings.Enums;
using EOP.SharedKernel.Results;

namespace EOP.Application.Meetings.AgendaMinutes;

public interface IAgendaMinutesService
{
    // Agenda items
    Task<Result<IReadOnlyList<AgendaItemDto>>> GetAgendaItemsAsync(Guid meetingId, CancellationToken ct = default);
    Task<Result<AgendaItemDto>> GetAgendaItemByIdAsync(Guid meetingId, Guid itemId, CancellationToken ct = default);
    Task<Result<Guid>> CreateAgendaItemAsync(Guid meetingId, CreateAgendaItemRequest request, CancellationToken ct = default);
    Task<Result> UpdateAgendaItemAsync(Guid meetingId, Guid itemId, UpdateAgendaItemRequest request, CancellationToken ct = default);
    Task<Result> DeleteAgendaItemAsync(Guid meetingId, Guid itemId, CancellationToken ct = default);
    Task<Result> ReorderAgendaItemsAsync(Guid meetingId, ReorderAgendaItemsRequest request, CancellationToken ct = default);
    Task<Result> StartAgendaItemAsync(Guid meetingId, Guid itemId, CancellationToken ct = default);
    Task<Result> FinishAgendaItemAsync(Guid meetingId, Guid itemId, int? actualDurationMinutes, CancellationToken ct = default);
    Task<Result<Guid>> AddAgendaAttachmentAsync(Guid meetingId, Guid itemId, AttachmentKind kind, string name, string? url, string? storageKey, string? contentType, long? sizeInBytes, CancellationToken ct = default);

    // Catalog
    Task<Result<IReadOnlyList<AgendaCategoryDto>>> GetAgendaCategoriesAsync(CancellationToken ct = default);
    Task<Result<IReadOnlyList<AgendaTagDto>>> GetAgendaTagsAsync(CancellationToken ct = default);
    Task<Result<IReadOnlyList<AgendaTemplateDto>>> GetAgendaTemplatesAsync(CancellationToken ct = default);
    Task<Result<Guid>> ApplyAgendaTemplateAsync(Guid meetingId, Guid templateId, CancellationToken ct = default);

    // Session
    Task<Result<MeetingSessionDto>> GetSessionAsync(Guid meetingId, CancellationToken ct = default);
    Task<Result<Guid>> StartSessionAsync(Guid meetingId, CancellationToken ct = default);
    Task<Result> PauseSessionAsync(Guid meetingId, CancellationToken ct = default);
    Task<Result> ResumeSessionAsync(Guid meetingId, CancellationToken ct = default);
    Task<Result> FinishSessionAsync(Guid meetingId, CancellationToken ct = default);

    // Minutes
    Task<Result<MeetingMinutesDto>> GetMinutesAsync(Guid meetingId, CancellationToken ct = default);
    Task<Result<Guid>> EnsureMinutesAsync(Guid meetingId, CancellationToken ct = default);
    Task<Result<Guid>> AddMinutesSectionAsync(Guid meetingId, CreateMinutesSectionRequest request, CancellationToken ct = default);
    Task<Result> UpdateMinutesSectionAsync(Guid meetingId, Guid sectionId, UpdateMinutesSectionRequest request, CancellationToken ct = default);
    Task<Result> DeleteMinutesSectionAsync(Guid meetingId, Guid sectionId, CancellationToken ct = default);
    Task<Result> AutoSaveMinutesAsync(Guid meetingId, CancellationToken ct = default);
    Task<Result> PublishMinutesAsync(Guid meetingId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<MinutesVersionDto>>> GetMinutesVersionsAsync(Guid meetingId, CancellationToken ct = default);
    Task<Result> RestoreMinutesVersionAsync(Guid meetingId, Guid versionId, CancellationToken ct = default);
    Task<Result<Guid>> AddSpeakerNoteAsync(Guid meetingId, Guid sectionId, AddSpeakerNoteRequest request, CancellationToken ct = default);
    Task<Result<Guid>> AddMinutesCommentAsync(Guid meetingId, Guid sectionId, AddMinutesCommentRequest request, CancellationToken ct = default);

    // Discussion
    Task<Result<IReadOnlyList<DiscussionItemDto>>> GetDiscussionsAsync(Guid meetingId, CancellationToken ct = default);
    Task<Result<Guid>> CreateDiscussionAsync(Guid meetingId, CreateDiscussionRequest request, CancellationToken ct = default);
    Task<Result> UpdateDiscussionAsync(Guid meetingId, Guid discussionId, UpdateDiscussionRequest request, CancellationToken ct = default);

    // Foundation
    Task<Result<Guid>> CreatePendingDecisionAsync(Guid meetingId, CreatePendingDecisionRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<PendingDecisionDto>>> GetPendingDecisionsAsync(Guid meetingId, CancellationToken ct = default);
    Task<Result<Guid>> CreatePendingActionItemAsync(Guid meetingId, CreatePendingActionItemRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<PendingActionItemDto>>> GetPendingActionItemsAsync(Guid meetingId, CancellationToken ct = default);

    // Timeline
    Task<Result<IReadOnlyList<TimelineEventDto>>> GetTimelineAsync(Guid meetingId, CancellationToken ct = default);
}
