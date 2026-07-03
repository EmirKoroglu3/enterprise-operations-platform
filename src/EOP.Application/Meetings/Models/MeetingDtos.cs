using EOP.Domain.Meetings.Enums;

namespace EOP.Application.Meetings.Models;

public sealed record MeetingListItemDto(
    Guid Id,
    string Title,
    MeetingStatus Status,
    MeetingPriority Priority,
    MeetingFormat Format,
    DateTimeOffset StartAt,
    DateTimeOffset EndAt,
    Guid OrganizerUserId,
    Guid? DepartmentId);

public sealed record MeetingDetailDto(
    Guid Id,
    string Title,
    string? Description,
    Guid OrganizerUserId,
    Guid? DepartmentId,
    Guid? CompanyId,
    Guid? MeetingTypeId,
    Guid? CategoryId,
    Guid? TemplateId,
    Guid? MeetingRoomId,
    MeetingStatus Status,
    MeetingPriority Priority,
    MeetingFormat Format,
    MeetingScope Scope,
    string TimeZone,
    DateTimeOffset StartAt,
    DateTimeOffset EndAt,
    string? OnlineMeetingUrl,
    int? Capacity,
    RecurrenceFrequency RecurrenceFrequency,
    int RecurrenceInterval,
    DateTimeOffset? RecurrenceEndDate,
    string? RecurrenceDaysOfWeek,
    Guid? RescheduledFromMeetingId,
    string? CancellationReason,
    DateTimeOffset? PublishedAt,
    DateTimeOffset? CancelledAt,
    IReadOnlyList<Guid> LabelIds);

public sealed record CreateMeetingRequest(
    string Title,
    DateTimeOffset StartAt,
    DateTimeOffset EndAt,
    string? Description = null,
    Guid? DepartmentId = null,
    Guid? CompanyId = null,
    Guid? MeetingTypeId = null,
    Guid? CategoryId = null,
    Guid? TemplateId = null,
    MeetingFormat Format = MeetingFormat.Online,
    MeetingScope Scope = MeetingScope.Internal,
    MeetingPriority Priority = MeetingPriority.Medium,
    Guid? MeetingRoomId = null,
    int? Capacity = null,
    string? OnlineMeetingUrl = null,
    string TimeZone = "UTC",
    IReadOnlyList<Guid>? LabelIds = null);

public sealed record UpdateMeetingRequest(
    string Title,
    DateTimeOffset StartAt,
    DateTimeOffset EndAt,
    string? Description,
    string TimeZone,
    MeetingFormat Format,
    MeetingScope Scope,
    MeetingPriority Priority,
    Guid? MeetingTypeId,
    Guid? CategoryId,
    Guid? MeetingRoomId,
    int? Capacity,
    string? OnlineMeetingUrl,
    Guid? DepartmentId,
    Guid? CompanyId,
    IReadOnlyList<Guid>? LabelIds = null);

public sealed record RescheduleMeetingRequest(DateTimeOffset NewStartAt, DateTimeOffset NewEndAt);

public sealed record CancelMeetingRequest(string? Reason);

public sealed record MeetingTypeListItemDto(Guid Id, string Name, string Code, bool IsActive);

public sealed record MeetingTypeDetailDto(Guid Id, string Name, string Code, string? Description, bool IsActive);

public sealed record CreateMeetingTypeRequest(string Name, string Code, string? Description);

public sealed record UpdateMeetingTypeRequest(string Name, string? Description, bool IsActive);

public sealed record MeetingCategoryListItemDto(Guid Id, string Name, string Code, string? Color, bool IsActive);

public sealed record MeetingCategoryDetailDto(Guid Id, string Name, string Code, string? Color, bool IsActive);

public sealed record CreateMeetingCategoryRequest(string Name, string Code, string? Color);

public sealed record UpdateMeetingCategoryRequest(string Name, string? Color, bool IsActive);

public sealed record MeetingLabelListItemDto(Guid Id, string Name, string Color);

public sealed record MeetingLabelDetailDto(Guid Id, string Name, string Color);

public sealed record CreateMeetingLabelRequest(string Name, string Color);

public sealed record UpdateMeetingLabelRequest(string Name, string Color);

public sealed record MeetingTemplateListItemDto(
    Guid Id,
    string Name,
    bool IsActive,
    MeetingFormat DefaultFormat,
    int DefaultDurationMinutes);

public sealed record MeetingTemplateDetailDto(
    Guid Id,
    string Name,
    string? Description,
    Guid? MeetingTypeId,
    Guid? CategoryId,
    MeetingFormat DefaultFormat,
    MeetingScope DefaultScope,
    MeetingPriority DefaultPriority,
    int DefaultDurationMinutes,
    bool IsActive);

public sealed record CreateMeetingTemplateRequest(
    string Name,
    string? Description = null,
    Guid? MeetingTypeId = null,
    Guid? CategoryId = null,
    MeetingFormat DefaultFormat = MeetingFormat.Online,
    MeetingScope DefaultScope = MeetingScope.Internal,
    MeetingPriority DefaultPriority = MeetingPriority.Medium,
    int DefaultDurationMinutes = 60);

public sealed record UpdateMeetingTemplateRequest(
    string Name,
    string? Description,
    Guid? MeetingTypeId,
    Guid? CategoryId,
    MeetingFormat DefaultFormat,
    MeetingScope DefaultScope,
    MeetingPriority DefaultPriority,
    int DefaultDurationMinutes,
    bool IsActive);

public sealed record MeetingRoomListItemDto(Guid Id, string Name, string Code, int Capacity, bool IsActive);

public sealed record MeetingRoomDetailDto(Guid Id, string Name, string Code, string? Location, int Capacity, bool IsActive);

public sealed record CreateMeetingRoomRequest(string Name, string Code, int Capacity, string? Location = null);

public sealed record UpdateMeetingRoomRequest(string Name, string? Location, int Capacity, bool IsActive);

public sealed record MeetingParticipantDto(
    Guid Id,
    ParticipantRole Role,
    ParticipantSource Source,
    AttendanceRequirement AttendanceRequirement,
    InvitationStatus InvitationStatus,
    Guid? UserId,
    Guid? DepartmentId,
    Guid? AuthorizationRoleId,
    string? ExternalEmail,
    string? ExternalName,
    DateTimeOffset? RespondedAt);

public sealed record AddUserParticipantRequest(
    Guid UserId,
    ParticipantRole Role = ParticipantRole.Participant,
    AttendanceRequirement AttendanceRequirement = AttendanceRequirement.Optional);

public sealed record AddDepartmentParticipantRequest(
    Guid DepartmentId,
    ParticipantRole Role = ParticipantRole.Participant,
    AttendanceRequirement AttendanceRequirement = AttendanceRequirement.Optional);

public sealed record AddRoleParticipantRequest(
    Guid RoleId,
    ParticipantRole Role = ParticipantRole.Participant,
    AttendanceRequirement AttendanceRequirement = AttendanceRequirement.Optional);

public sealed record AddExternalParticipantRequest(
    string Email,
    string? Name,
    ParticipantRole Role = ParticipantRole.Guest,
    AttendanceRequirement AttendanceRequirement = AttendanceRequirement.Optional);

public sealed record RespondInvitationRequest(InvitationStatus Status);

public sealed record MeetingAttendanceDto(
    Guid Id,
    Guid ParticipantId,
    DateTimeOffset? CheckedInAt,
    DateTimeOffset? JoinedAt,
    DateTimeOffset? LeftAt);

public sealed record MeetingDocumentDto(
    Guid Id,
    MeetingDocumentType DocumentType,
    string FileName,
    string ContentType,
    long SizeInBytes,
    Guid? StoredFileId);

public sealed record AddMeetingDocumentRequest(
    MeetingDocumentType DocumentType,
    string FileName,
    string ContentType,
    long SizeInBytes,
    string StorageKey,
    Guid? StoredFileId = null);

public sealed record CalendarEventDto(
    Guid Id,
    string Title,
    MeetingStatus Status,
    MeetingFormat Format,
    DateTimeOffset StartAt,
    DateTimeOffset EndAt,
    Guid OrganizerUserId,
    Guid? DepartmentId,
    string? Color);

public sealed record CalendarQueryRequest(
    CalendarScope Scope,
    CalendarView View,
    DateTimeOffset ReferenceDate);
