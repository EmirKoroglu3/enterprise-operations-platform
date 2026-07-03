using EOP.Application.Administration.Common;
using EOP.Application.Administration.Users.Models;
using EOP.Application.Common.Models;
using EOP.SharedKernel.Results;

namespace EOP.Application.Administration.Users;

public interface IUserAdministrationService
{
    Task<Result<PaginatedList<UserListItemDto>>> GetUsersAsync(
        PaginationRequest pagination,
        string? search,
        CancellationToken cancellationToken = default);

    Task<Result<UserDetailDto>> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default);

    Task<Result> UpdateUserAsync(Guid userId, UpdateUserRequest request, CancellationToken cancellationToken = default);

    Task<Result> DeleteUserAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<Result> ResetPasswordAsync(Guid userId, string newPassword, CancellationToken cancellationToken = default);

    Task<Result> ForcePasswordChangeAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<Result<PaginatedList<UserLoginHistoryDto>>> GetLoginHistoryAsync(
        Guid userId,
        PaginationRequest pagination,
        CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<UserSessionDto>>> GetSessionsAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<Result> RevokeSessionAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken = default);
}
