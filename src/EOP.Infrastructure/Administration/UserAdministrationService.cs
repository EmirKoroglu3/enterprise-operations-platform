using EOP.Application.Administration.Common;
using EOP.Application.Administration.Users;
using EOP.Application.Administration.Users.Models;
using EOP.Application.Common.Models;
using EOP.BuildingBlocks.Context;
using EOP.BuildingBlocks.Persistence;
using EOP.BuildingBlocks.Time;
using EOP.Domain.Administration.Entities;
using EOP.Domain.Identity.Entities;
using EOP.Domain.Identity.Enums;
using EOP.Infrastructure.Identity.Entities;
using EOP.Infrastructure.Persistence;
using EOP.SharedKernel.Results;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Administration;

internal sealed class UserAdministrationService : IUserAdministrationService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public UserAdministrationService(
        ApplicationDbContext dbContext,
        UserManager<ApplicationUser> userManager,
        ITenantContext tenantContext,
        ICurrentUserContext currentUserContext,
        IDateTimeProvider dateTimeProvider,
        IUnitOfWork unitOfWork)
    {
        _dbContext = dbContext;
        _userManager = userManager;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
        _dateTimeProvider = dateTimeProvider;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<PaginatedList<UserListItemDto>>> GetUsersAsync(
        PaginationRequest pagination,
        string? search,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetTenantId(out var tenantId, out var tenantError))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<UserListItemDto>>();
        }

        var query = _dbContext.UserTenantMemberships
            .Where(membership => membership.TenantId == tenantId)
            .Join(_dbContext.Users, membership => membership.UserId, user => user.Id, (_, user) => user);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(user =>
                user.Email!.ToLower().Contains(term) ||
                user.FirstName.ToLower().Contains(term) ||
                user.LastName.ToLower().Contains(term));
        }

        var projected = query
            .OrderBy(user => user.Email)
            .Select(user => new UserListItemDto(
                user.Id,
                user.Email!,
                user.FirstName,
                user.LastName,
                user.Status,
                user.LastLoginAt,
                user.PreferredLanguage,
                user.TimeZone));

        var page = await projected.ToPaginatedListAsync(pagination, cancellationToken);
        return Result.Success(page);
    }

    public async Task<Result<UserDetailDto>> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        if (!TryGetTenantId(out var tenantId, out _))
        {
            return AdministrationQueryExtensions.TenantFailure<UserDetailDto>();
        }

        if (!await HasTenantMembershipAsync(userId, tenantId, cancellationToken))
        {
            return Result.Failure<UserDetailDto>(Error.NotFound("Admin.Users.NotFound", "User was not found."));
        }

        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            return Result.Failure<UserDetailDto>(Error.NotFound("Admin.Users.NotFound", "User was not found."));
        }

        var roles = await GetUserRoleNamesAsync(userId, tenantId, cancellationToken);
        return Result.Success(MapDetail(user, roles));
    }

    public async Task<Result<Guid>> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetTenantId(out var tenantId, out _))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        var email = request.Email.Trim().ToLowerInvariant();
        if (await _userManager.FindByEmailAsync(email) is not null)
        {
            return Result.Failure<Guid>(Error.Conflict("Admin.Users.Conflict", "A user with this email already exists."));
        }

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = email,
            UserName = email,
            NormalizedEmail = email.ToUpperInvariant(),
            NormalizedUserName = email.ToUpperInvariant(),
            EmailConfirmed = true,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Status = request.Status
        };

        var createResult = await _userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            var message = string.Join("; ", createResult.Errors.Select(error => error.Description));
            return Result.Failure<Guid>(Error.Validation("Admin.Users.Validation", message));
        }

        await _dbContext.UserTenantMemberships.AddAsync(
            UserTenantMembership.Create(user.Id, tenantId, true, _dateTimeProvider.UtcNow),
            cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(user.Id);
    }

    public async Task<Result> UpdateUserAsync(Guid userId, UpdateUserRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetTenantId(out var tenantId, out _))
        {
            return Result.Failure(Error.Validation("Admin.TenantRequired", "Tenant context is required."));
        }

        var user = await FindTenantUserAsync(userId, tenantId, cancellationToken);
        if (user is null)
        {
            return Result.Failure(Error.NotFound("Admin.Users.NotFound", "User was not found."));
        }

        user.FirstName = request.FirstName.Trim();
        user.LastName = request.LastName.Trim();
        user.Status = request.Status;
        user.PreferredLanguage = request.PreferredLanguage.Trim();
        user.TimeZone = request.TimeZone.Trim();
        user.AvatarUrl = request.AvatarUrl?.Trim();

        await _userManager.UpdateAsync(user);
        return Result.Success();
    }

    public async Task<Result> DeleteUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        if (!TryGetTenantId(out var tenantId, out _))
        {
            return Result.Failure(Error.Validation("Admin.TenantRequired", "Tenant context is required."));
        }

        var user = await FindTenantUserAsync(userId, tenantId, cancellationToken);
        if (user is null)
        {
            return Result.Failure(Error.NotFound("Admin.Users.NotFound", "User was not found."));
        }

        user.Status = UserStatus.Deactivated;
        await _userManager.UpdateAsync(user);

        var membership = await _dbContext.UserTenantMemberships
            .FirstOrDefaultAsync(m => m.UserId == userId && m.TenantId == tenantId, cancellationToken);
        if (membership is not null)
        {
            _dbContext.UserTenantMemberships.Remove(membership);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return Result.Success();
    }

    public async Task<Result> ResetPasswordAsync(Guid userId, string newPassword, CancellationToken cancellationToken = default)
    {
        if (!TryGetTenantId(out var tenantId, out _))
        {
            return Result.Failure(Error.Validation("Admin.TenantRequired", "Tenant context is required."));
        }

        var user = await FindTenantUserAsync(userId, tenantId, cancellationToken);
        if (user is null)
        {
            return Result.Failure(Error.NotFound("Admin.Users.NotFound", "User was not found."));
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, token, newPassword);
        if (!result.Succeeded)
        {
            var message = string.Join("; ", result.Errors.Select(error => error.Description));
            return Result.Failure(Error.Validation("Admin.Users.Validation", message));
        }

        user.MustChangePassword = false;
        await _userManager.UpdateAsync(user);
        return Result.Success();
    }

    public async Task<Result> ForcePasswordChangeAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        if (!TryGetTenantId(out var tenantId, out _))
        {
            return Result.Failure(Error.Validation("Admin.TenantRequired", "Tenant context is required."));
        }

        var user = await FindTenantUserAsync(userId, tenantId, cancellationToken);
        if (user is null)
        {
            return Result.Failure(Error.NotFound("Admin.Users.NotFound", "User was not found."));
        }

        user.MustChangePassword = true;
        await _userManager.UpdateAsync(user);
        return Result.Success();
    }

    public async Task<Result<PaginatedList<UserLoginHistoryDto>>> GetLoginHistoryAsync(
        Guid userId,
        PaginationRequest pagination,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetTenantId(out var tenantId, out _))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<UserLoginHistoryDto>>();
        }

        if (!await HasTenantMembershipAsync(userId, tenantId, cancellationToken))
        {
            return Result.Failure<PaginatedList<UserLoginHistoryDto>>(Error.NotFound("Admin.Users.NotFound", "User was not found."));
        }

        var query = _dbContext.UserLoginHistories
            .Where(entry => entry.UserId == userId)
            .OrderByDescending(entry => entry.OccurredAt)
            .Select(entry => new UserLoginHistoryDto(
                entry.Id,
                entry.Succeeded,
                entry.IpAddress,
                entry.FailureReason,
                entry.OccurredAt));

        var page = await query.ToPaginatedListAsync(pagination, cancellationToken);
        return Result.Success(page);
    }

    public async Task<Result<IReadOnlyList<UserSessionDto>>> GetSessionsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetTenantId(out var tenantId, out _))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<UserSessionDto>>();
        }

        if (!await HasTenantMembershipAsync(userId, tenantId, cancellationToken))
        {
            return Result.Failure<IReadOnlyList<UserSessionDto>>(Error.NotFound("Admin.Users.NotFound", "User was not found."));
        }

        var sessions = await _dbContext.UserSessions
            .Where(session => session.UserId == userId)
            .OrderByDescending(session => session.StartedAt)
            .Select(session => new UserSessionDto(
                session.Id,
                session.IpAddress,
                session.UserAgent,
                session.StartedAt,
                session.ExpiresAt,
                session.RevokedAt == null && session.ExpiresAt > _dateTimeProvider.UtcNow))
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<UserSessionDto>>(sessions);
    }

    public async Task<Result> RevokeSessionAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken = default)
    {
        if (!TryGetTenantId(out var tenantId, out _))
        {
            return Result.Failure(Error.Validation("Admin.TenantRequired", "Tenant context is required."));
        }

        var session = await _dbContext.UserSessions
            .FirstOrDefaultAsync(s => s.Id == sessionId && s.UserId == userId, cancellationToken);

        if (session is null)
        {
            return Result.Failure(Error.NotFound("Admin.Sessions.NotFound", "Session was not found."));
        }

        session.Revoke();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    private bool TryGetTenantId(out Guid tenantId, out Result error)
    {
        if (_tenantContext.HasTenant && _tenantContext.TenantId.HasValue)
        {
            tenantId = _tenantContext.TenantId.Value;
            error = Result.Success();
            return true;
        }

        tenantId = Guid.Empty;
        error = Result.Failure(Error.Validation("Admin.TenantRequired", "Tenant context is required."));
        return false;
    }

    private async Task<bool> HasTenantMembershipAsync(Guid userId, Guid tenantId, CancellationToken cancellationToken) =>
        await _dbContext.UserTenantMemberships.AnyAsync(
            membership => membership.UserId == userId && membership.TenantId == tenantId,
            cancellationToken);

    private async Task<ApplicationUser?> FindTenantUserAsync(Guid userId, Guid tenantId, CancellationToken cancellationToken)
    {
        if (!await HasTenantMembershipAsync(userId, tenantId, cancellationToken))
        {
            return null;
        }

        return await _userManager.FindByIdAsync(userId.ToString());
    }

    private async Task<IReadOnlyCollection<string>> GetUserRoleNamesAsync(
        Guid userId,
        Guid tenantId,
        CancellationToken cancellationToken) =>
        await _dbContext.UserRoleAssignments
            .Where(assignment => assignment.UserId == userId && assignment.TenantId == tenantId)
            .Join(
                _dbContext.AuthorizationRoles,
                assignment => assignment.RoleId,
                role => role.Id,
                (_, role) => role.Name)
            .Distinct()
            .ToListAsync(cancellationToken);

    private static UserDetailDto MapDetail(ApplicationUser user, IReadOnlyCollection<string> roles) =>
        new(
            user.Id,
            user.Email!,
            user.FirstName,
            user.LastName,
            user.Status,
            user.AvatarUrl,
            user.PreferredLanguage,
            user.TimeZone,
            user.LastLoginAt,
            user.MustChangePassword,
            roles);
}
