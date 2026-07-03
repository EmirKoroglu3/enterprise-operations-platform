using EOP.Domain.Decisions.Enums;

namespace EOP.Application.Decisions.Models;

public sealed record DecisionListItemDto(
    Guid Id,
    string Title,
    DecisionStatus Status,
    DecisionPriority Priority,
    Guid OwnerUserId,
    Guid? ResponsibleDepartmentId,
    Guid? RelatedMeetingId,
    DateTimeOffset? DueDate,
    DateTimeOffset? ReviewDate,
    DateTimeOffset CreatedAt);

public sealed record DecisionDetailDto(
    Guid Id,
    string Title,
    string? Summary,
    DecisionStatus Status,
    DecisionPriority Priority,
    DecisionApprovalMode ApprovalMode,
    Guid OwnerUserId,
    Guid? SponsorUserId,
    Guid? ResponsibleDepartmentId,
    Guid? CommitteeId,
    Guid? RelatedMeetingId,
    Guid? RelatedAgendaItemId,
    Guid? RelatedMinutesSectionId,
    Guid? RelatedDiscussionItemId,
    string? BusinessJustification,
    string? ExpectedBenefits,
    string? Risks,
    decimal? Cost,
    decimal? Budget,
    string? BusinessImpact,
    string? TechnicalImpact,
    DateTimeOffset? DueDate,
    DateTimeOffset? ReviewDate,
    IReadOnlyList<Guid> StakeholderUserIds,
    IReadOnlyList<DecisionApprovalStepDto> ApprovalSteps,
    IReadOnlyList<DecisionApprovalRecordDto> Approvals,
    IReadOnlyList<DecisionStateTransitionDto> Timeline,
    IReadOnlyList<DecisionDocumentLinkDto> Documents);

public sealed record DecisionApprovalStepDto(int Level, int ParallelGroup, Guid ApproverUserId);
public sealed record DecisionApprovalRecordDto(Guid ApproverUserId, bool IsApproved, string? Note, DateTimeOffset OccurredAt);
public sealed record DecisionStateTransitionDto(
    DecisionStatus FromStatus,
    DecisionStatus ToStatus,
    string Reason,
    Guid ActorUserId,
    DateTimeOffset OccurredAt);

public sealed record DecisionDocumentLinkDto(Guid MeetingDocumentId);

public sealed record CreateDecisionRequest(
    string Title,
    Guid OwnerUserId,
    DecisionPriority Priority = DecisionPriority.Medium,
    DecisionApprovalMode ApprovalMode = DecisionApprovalMode.Single,
    string? Summary = null,
    Guid? SponsorUserId = null,
    Guid? ResponsibleDepartmentId = null,
    Guid? CommitteeId = null,
    Guid? RelatedMeetingId = null,
    Guid? RelatedAgendaItemId = null,
    Guid? RelatedMinutesSectionId = null,
    Guid? RelatedDiscussionItemId = null);

public sealed record UpdateDecisionRequest(
    string Title,
    string? Summary,
    DecisionPriority Priority,
    Guid OwnerUserId,
    Guid? SponsorUserId,
    Guid? ResponsibleDepartmentId,
    Guid? CommitteeId,
    string? BusinessJustification,
    string? ExpectedBenefits,
    string? Risks,
    decimal? Cost,
    decimal? Budget,
    string? BusinessImpact,
    string? TechnicalImpact,
    DateTimeOffset? DueDate,
    DateTimeOffset? ReviewDate);

public sealed record ConfigureDecisionApprovalRequest(
    DecisionApprovalMode ApprovalMode,
    IReadOnlyList<DecisionApprovalStepDto> Steps);

public sealed record DecisionSearchFilter(
    DecisionStatus? Status = null,
    Guid? OwnerUserId = null,
    Guid? MeetingId = null,
    Guid? DepartmentId = null,
    Guid? CategoryId = null,
    DecisionPriority? Priority = null,
    DateTimeOffset? From = null,
    DateTimeOffset? To = null,
    string? Keywords = null);

public sealed record DecisionDashboardDto(
    IReadOnlyList<DecisionCountByStatusDto> ByStatus,
    IReadOnlyList<DecisionCountByDepartmentDto> ByDepartment,
    IReadOnlyList<DecisionListItemDto> UpcomingReviews,
    IReadOnlyList<DecisionListItemDto> OverdueReviews,
    IReadOnlyList<DecisionListItemDto> ApprovalQueue);

public sealed record DecisionCountByStatusDto(DecisionStatus Status, int Count);
public sealed record DecisionCountByDepartmentDto(Guid? DepartmentId, int Count);

public sealed record DecisionTypeDto(Guid Id, string Name, string Code, bool IsActive);
public sealed record DecisionCategoryDto(Guid Id, string Name, string Code, string? Color, bool IsActive);

