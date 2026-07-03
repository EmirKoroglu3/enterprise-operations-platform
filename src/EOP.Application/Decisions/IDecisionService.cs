using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Application.Decisions.Models;
using EOP.SharedKernel.Results;

namespace EOP.Application.Decisions;

public interface IDecisionService
{
    Task<Result<PaginatedList<DecisionListItemDto>>> SearchAsync(
        PaginationRequest pagination,
        DecisionSearchFilter filter,
        CancellationToken ct = default);

    Task<Result<DecisionDetailDto>> GetByIdAsync(Guid decisionId, CancellationToken ct = default);

    Task<Result<Guid>> CreateAsync(CreateDecisionRequest request, CancellationToken ct = default);

    Task<Result> UpdateAsync(Guid decisionId, UpdateDecisionRequest request, CancellationToken ct = default);

    Task<Result> DeleteAsync(Guid decisionId, CancellationToken ct = default);

    Task<Result<Guid>> ConvertPendingDecisionAsync(Guid pendingDecisionId, CancellationToken ct = default);

    Task<Result> ConfigureApprovalAsync(Guid decisionId, ConfigureDecisionApprovalRequest request, CancellationToken ct = default);

    Task<Result> ProposeAsync(Guid decisionId, CancellationToken ct = default);

    Task<Result> ApproveAsync(Guid decisionId, string? note, CancellationToken ct = default);

    Task<Result> RejectAsync(Guid decisionId, string reason, CancellationToken ct = default);

    Task<Result> CancelAsync(Guid decisionId, string reason, CancellationToken ct = default);

    Task<Result> ArchiveAsync(Guid decisionId, CancellationToken ct = default);

    Task<Result> AddStakeholderAsync(Guid decisionId, Guid stakeholderUserId, CancellationToken ct = default);

    Task<Result> RemoveStakeholderAsync(Guid decisionId, Guid stakeholderUserId, CancellationToken ct = default);

    Task<Result> LinkMeetingDocumentAsync(Guid decisionId, Guid meetingDocumentId, CancellationToken ct = default);

    Task<Result> LinkObjectAsync(Guid decisionId, string objectType, Guid objectId, CancellationToken ct = default);

    Task<Result> UnlinkObjectAsync(Guid decisionId, string objectType, Guid objectId, CancellationToken ct = default);

    Task<Result<Guid>> CreatePendingActionItemAsync(
        Guid decisionId,
        string title,
        string? description,
        Guid? responsibleUserId,
        DateTimeOffset? dueDate,
        Domain.Meetings.Enums.MeetingPriority priority,
        CancellationToken ct = default);

    Task<Result<DecisionDashboardDto>> GetDashboardAsync(CancellationToken ct = default);

    Task<Result<IReadOnlyList<DecisionTypeDto>>> GetTypesAsync(CancellationToken ct = default);
    Task<Result<Guid>> CreateTypeAsync(string name, string code, CancellationToken ct = default);
    Task<Result> UpdateTypeAsync(Guid typeId, string name, string code, bool isActive, CancellationToken ct = default);
    Task<Result> DeleteTypeAsync(Guid typeId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<DecisionCategoryDto>>> GetCategoriesAsync(CancellationToken ct = default);
    Task<Result<Guid>> CreateCategoryAsync(string name, string code, string? color, CancellationToken ct = default);
    Task<Result> UpdateCategoryAsync(Guid categoryId, string name, string code, string? color, bool isActive, CancellationToken ct = default);
    Task<Result> DeleteCategoryAsync(Guid categoryId, CancellationToken ct = default);
}

