using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Application.Meetings.Models;
using EOP.SharedKernel.Results;

namespace EOP.Application.Meetings;

public interface IMeetingService
{
    Task<Result<PaginatedList<MeetingListItemDto>>> GetMeetingsAsync(
        PaginationRequest pagination,
        MeetingListFilter filter,
        CancellationToken cancellationToken = default);

    Task<Result<MeetingDetailDto>> GetMeetingByIdAsync(Guid meetingId, CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateMeetingAsync(CreateMeetingRequest request, CancellationToken cancellationToken = default);

    Task<Result> UpdateMeetingAsync(Guid meetingId, UpdateMeetingRequest request, CancellationToken cancellationToken = default);

    Task<Result> DeleteMeetingAsync(Guid meetingId, CancellationToken cancellationToken = default);

    Task<Result> PublishMeetingAsync(Guid meetingId, CancellationToken cancellationToken = default);

    Task<Result> CancelMeetingAsync(Guid meetingId, CancelMeetingRequest request, CancellationToken cancellationToken = default);

    Task<Result<Guid>> RescheduleMeetingAsync(Guid meetingId, RescheduleMeetingRequest request, CancellationToken cancellationToken = default);

    Task<Result<PaginatedList<MeetingTypeListItemDto>>> GetMeetingTypesAsync(
        PaginationRequest pagination,
        CancellationToken cancellationToken = default);

    Task<Result<MeetingTypeDetailDto>> GetMeetingTypeByIdAsync(Guid typeId, CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateMeetingTypeAsync(CreateMeetingTypeRequest request, CancellationToken cancellationToken = default);

    Task<Result> UpdateMeetingTypeAsync(Guid typeId, UpdateMeetingTypeRequest request, CancellationToken cancellationToken = default);

    Task<Result> DeleteMeetingTypeAsync(Guid typeId, CancellationToken cancellationToken = default);

    Task<Result<PaginatedList<MeetingCategoryListItemDto>>> GetMeetingCategoriesAsync(
        PaginationRequest pagination,
        CancellationToken cancellationToken = default);

    Task<Result<MeetingCategoryDetailDto>> GetMeetingCategoryByIdAsync(Guid categoryId, CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateMeetingCategoryAsync(CreateMeetingCategoryRequest request, CancellationToken cancellationToken = default);

    Task<Result> UpdateMeetingCategoryAsync(Guid categoryId, UpdateMeetingCategoryRequest request, CancellationToken cancellationToken = default);

    Task<Result> DeleteMeetingCategoryAsync(Guid categoryId, CancellationToken cancellationToken = default);

    Task<Result<PaginatedList<MeetingLabelListItemDto>>> GetMeetingLabelsAsync(
        PaginationRequest pagination,
        CancellationToken cancellationToken = default);

    Task<Result<MeetingLabelDetailDto>> GetMeetingLabelByIdAsync(Guid labelId, CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateMeetingLabelAsync(CreateMeetingLabelRequest request, CancellationToken cancellationToken = default);

    Task<Result> UpdateMeetingLabelAsync(Guid labelId, UpdateMeetingLabelRequest request, CancellationToken cancellationToken = default);

    Task<Result> DeleteMeetingLabelAsync(Guid labelId, CancellationToken cancellationToken = default);

    Task<Result<PaginatedList<MeetingTemplateListItemDto>>> GetMeetingTemplatesAsync(
        PaginationRequest pagination,
        CancellationToken cancellationToken = default);

    Task<Result<MeetingTemplateDetailDto>> GetMeetingTemplateByIdAsync(Guid templateId, CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateMeetingTemplateAsync(CreateMeetingTemplateRequest request, CancellationToken cancellationToken = default);

    Task<Result> UpdateMeetingTemplateAsync(Guid templateId, UpdateMeetingTemplateRequest request, CancellationToken cancellationToken = default);

    Task<Result> DeleteMeetingTemplateAsync(Guid templateId, CancellationToken cancellationToken = default);

    Task<Result<PaginatedList<MeetingRoomListItemDto>>> GetMeetingRoomsAsync(
        PaginationRequest pagination,
        CancellationToken cancellationToken = default);

    Task<Result<MeetingRoomDetailDto>> GetMeetingRoomByIdAsync(Guid roomId, CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateMeetingRoomAsync(CreateMeetingRoomRequest request, CancellationToken cancellationToken = default);

    Task<Result> UpdateMeetingRoomAsync(Guid roomId, UpdateMeetingRoomRequest request, CancellationToken cancellationToken = default);

    Task<Result> DeleteMeetingRoomAsync(Guid roomId, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<MeetingParticipantDto>>> GetParticipantsAsync(
        Guid meetingId,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> AddUserParticipantAsync(
        Guid meetingId,
        AddUserParticipantRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> AddDepartmentParticipantAsync(
        Guid meetingId,
        AddDepartmentParticipantRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> AddRoleParticipantAsync(
        Guid meetingId,
        AddRoleParticipantRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> AddExternalParticipantAsync(
        Guid meetingId,
        AddExternalParticipantRequest request,
        CancellationToken cancellationToken = default);

    Task<Result> RemoveParticipantAsync(Guid meetingId, Guid participantId, CancellationToken cancellationToken = default);

    Task<Result> RespondInvitationAsync(
        Guid meetingId,
        Guid participantId,
        RespondInvitationRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> CheckInAsync(Guid meetingId, Guid participantId, CancellationToken cancellationToken = default);

    Task<Result> JoinMeetingAsync(Guid meetingId, Guid participantId, CancellationToken cancellationToken = default);

    Task<Result> LeaveMeetingAsync(Guid meetingId, Guid participantId, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<MeetingDocumentDto>>> GetDocumentsAsync(
        Guid meetingId,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> AddDocumentAsync(
        Guid meetingId,
        AddMeetingDocumentRequest request,
        CancellationToken cancellationToken = default);

    Task<Result> RemoveDocumentAsync(Guid meetingId, Guid documentId, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<CalendarEventDto>>> GetCalendarAsync(
        CalendarQueryRequest request,
        CancellationToken cancellationToken = default);
}
