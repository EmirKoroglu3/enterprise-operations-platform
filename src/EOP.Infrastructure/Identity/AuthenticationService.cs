using EOP.Application.Identity.Interfaces;
using EOP.Application.Identity.Models;
using EOP.BuildingBlocks.Authorization;
using EOP.BuildingBlocks.Time;
using EOP.Domain.Administration.Entities;
using EOP.Domain.Identity.Entities;
using EOP.Domain.Platform.Enums;
using EOP.Domain.Platform.Repositories;
using EOP.Infrastructure.Identity.Entities;
using EOP.Infrastructure.Persistence;
using EOP.SharedKernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Security.Claims;

namespace EOP.Infrastructure.Identity;

internal sealed class AuthenticationService : IAuthenticationService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ApplicationDbContext _dbContext;
    private readonly ITenantRepository _tenantRepository;
    private readonly IPermissionService _permissionService;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IConfiguration _configuration;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDateTimeProvider _dateTimeProvider;

    public AuthenticationService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ApplicationDbContext dbContext,
        ITenantRepository tenantRepository,
        IPermissionService permissionService,
        IJwtTokenService jwtTokenService,
        IConfiguration configuration,
        IHttpContextAccessor httpContextAccessor,
        IDateTimeProvider dateTimeProvider)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _dbContext = dbContext;
        _tenantRepository = tenantRepository;
        _permissionService = permissionService;
        _jwtTokenService = jwtTokenService;
        _configuration = configuration;
        _httpContextAccessor = httpContextAccessor;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<Result<AuthTokenResponse>> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var tenantId = await ResolveTenantIdAsync(request.TenantId, request.TenantSlug, cancellationToken);

        if (!tenantId.HasValue)
        {
            return Result.Failure<AuthTokenResponse>(
                Error.Validation("Auth.TenantRequired", "TenantId or TenantSlug is required."));
        }

        var user = await _userManager.FindByEmailAsync(request.Email.Trim().ToLowerInvariant());

        if (user is null)
        {
            await RecordLoginHistoryAsync(tenantId.Value, null, false, "Invalid email or password.", cancellationToken);
            return Result.Failure<AuthTokenResponse>(
                Error.Validation("Auth.InvalidCredentials", "Invalid email or password."));
        }

        var signInResult = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);

        if (!signInResult.Succeeded)
        {
            await RecordLoginHistoryAsync(tenantId.Value, user.Id, false, "Invalid email or password.", cancellationToken);
            return Result.Failure<AuthTokenResponse>(
                Error.Validation("Auth.InvalidCredentials", "Invalid email or password."));
        }

        if (!await HasTenantMembershipAsync(user.Id, tenantId.Value, cancellationToken))
        {
            await RecordLoginHistoryAsync(tenantId.Value, user.Id, false, "Tenant access denied.", cancellationToken);
            return Result.Failure<AuthTokenResponse>(
                Error.Forbidden("Auth.TenantAccessDenied", "User is not a member of the specified tenant."));
        }

        user.LastLoginAt = _dateTimeProvider.UtcNow;
        await _userManager.UpdateAsync(user);
        await RecordLoginHistoryAsync(tenantId.Value, user.Id, true, null, cancellationToken);
        await CreateUserSessionAsync(user.Id, tenantId.Value, cancellationToken);

        return await IssueTokenPairAsync(user, tenantId.Value, cancellationToken);
    }

    public async Task<Result<AuthTokenResponse>> RefreshTokenAsync(
        RefreshTokenRequest request,
        CancellationToken cancellationToken = default)
    {
        var tokenHash = _jwtTokenService.HashToken(request.RefreshToken);

        var storedToken = await _dbContext.RefreshTokens
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(token => token.TokenHash == tokenHash, cancellationToken);

        if (storedToken is null || !storedToken.IsActive)
        {
            return Result.Failure<AuthTokenResponse>(
                Error.Validation("Auth.InvalidRefreshToken", "Invalid or expired refresh token."));
        }

        if (request.TenantId.HasValue && request.TenantId.Value != storedToken.TenantId)
        {
            return Result.Failure<AuthTokenResponse>(
                Error.Forbidden("Auth.TenantAccessDenied", "Refresh token tenant mismatch."));
        }

        var tenantId = storedToken.TenantId;
        var user = await _userManager.FindByIdAsync(storedToken.UserId.ToString());

        if (user is null)
        {
            return Result.Failure<AuthTokenResponse>(
                Error.Validation("Auth.InvalidRefreshToken", "Invalid or expired refresh token."));
        }

        if (!await HasTenantMembershipAsync(user.Id, tenantId, cancellationToken))
        {
            return Result.Failure<AuthTokenResponse>(
                Error.Forbidden("Auth.TenantAccessDenied", "User is not a member of the specified tenant."));
        }

        var newRefreshTokenValue = _jwtTokenService.GenerateRefreshToken();
        storedToken.Revoke(_jwtTokenService.HashToken(newRefreshTokenValue));

        var refreshTokenDays = _configuration.GetValue("Jwt:RefreshTokenDays", 7);
        var refreshTokenEntity = RefreshToken.Create(
            user.Id,
            tenantId,
            _jwtTokenService.HashToken(newRefreshTokenValue),
            DateTimeOffset.UtcNow.AddDays(refreshTokenDays));

        _dbContext.RefreshTokens.Add(refreshTokenEntity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var tokenResponse = await BuildAuthResponseAsync(user, tenantId, newRefreshTokenValue, cancellationToken);
        return Result.Success(tokenResponse);
    }

    public async Task<Result> LogoutAsync(
        LogoutRequest request,
        CancellationToken cancellationToken = default)
    {
        var tokenHash = _jwtTokenService.HashToken(request.RefreshToken);

        var storedToken = await _dbContext.RefreshTokens
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(token => token.TokenHash == tokenHash, cancellationToken);

        if (storedToken is null)
        {
            return Result.Success();
        }

        var currentUserId = ResolveAuthenticatedUserId();
        if (!currentUserId.HasValue)
        {
            return Result.Failure(Error.Forbidden("Auth.Unauthorized", "Authenticated user is required to logout."));
        }

        if (storedToken.UserId != currentUserId.Value)
        {
            return Result.Failure(
                Error.Forbidden("Auth.TokenOwnershipDenied", "Refresh token does not belong to the current user."));
        }

        if (storedToken.IsActive)
        {
            storedToken.Revoke();
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        return Result.Success();
    }

    private Guid? ResolveAuthenticatedUserId()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        if (user is null || user.Identity?.IsAuthenticated != true)
        {
            return null;
        }

        var idValue = user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? user.FindFirstValue(ClaimTypes.Name)
            ?? user.FindFirstValue("sub");

        return Guid.TryParse(idValue, out var userId) ? userId : null;
    }

    private async Task<Result<AuthTokenResponse>> IssueTokenPairAsync(
        ApplicationUser user,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        var refreshTokenValue = _jwtTokenService.GenerateRefreshToken();
        var refreshTokenDays = _configuration.GetValue("Jwt:RefreshTokenDays", 7);

        var refreshTokenEntity = RefreshToken.Create(
            user.Id,
            tenantId,
            _jwtTokenService.HashToken(refreshTokenValue),
            DateTimeOffset.UtcNow.AddDays(refreshTokenDays));

        await _dbContext.RefreshTokens.AddAsync(refreshTokenEntity, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var response = await BuildAuthResponseAsync(user, tenantId, refreshTokenValue, cancellationToken);
        return Result.Success(response);
    }

    private async Task<AuthTokenResponse> BuildAuthResponseAsync(
        ApplicationUser user,
        Guid tenantId,
        string refreshTokenValue,
        CancellationToken cancellationToken)
    {
        var roles = await GetUserRolesAsync(user.Id, tenantId, cancellationToken);
        var permissions = await _permissionService.GetUserPermissionsAsync(user.Id, tenantId, cancellationToken);
        var accessTokenMinutes = _configuration.GetValue("Jwt:AccessTokenMinutes", 15);
        var accessTokenExpiresAt = DateTimeOffset.UtcNow.AddMinutes(accessTokenMinutes);

        var accessToken = _jwtTokenService.GenerateAccessToken(
            user.Id,
            user.Email!,
            tenantId,
            roles,
            permissions);

        return new AuthTokenResponse(
            accessToken,
            refreshTokenValue,
            accessTokenExpiresAt,
            user.Id,
            tenantId,
            user.Email!,
            roles,
            permissions);
    }

    private async Task<List<string>> GetUserRolesAsync(
        Guid userId,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.UserRoleAssignments
            .IgnoreQueryFilters()
            .Where(assignment => assignment.UserId == userId && assignment.TenantId == tenantId)
            .Join(
                _dbContext.AuthorizationRoles.IgnoreQueryFilters(),
                assignment => assignment.RoleId,
                role => role.Id,
                (_, role) => role.Name)
            .Distinct()
            .ToListAsync(cancellationToken);
    }

    private async Task<bool> HasTenantMembershipAsync(
        Guid userId,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.UserTenantMemberships
            .IgnoreQueryFilters()
            .AnyAsync(
                membership => membership.UserId == userId && membership.TenantId == tenantId,
                cancellationToken);
    }

    private async Task<Guid?> ResolveTenantIdAsync(
        Guid? tenantId,
        string? tenantSlug,
        CancellationToken cancellationToken)
    {
        if (tenantId.HasValue)
        {
            var isActive = await _tenantRepository.IsActiveAsync(tenantId.Value, cancellationToken);
            return isActive ? tenantId : null;
        }

        if (!string.IsNullOrWhiteSpace(tenantSlug))
        {
            var tenant = await _tenantRepository.GetBySlugAsync(tenantSlug, cancellationToken);
            return tenant?.Status == TenantStatus.Active ? tenant.Id : null;
        }

        return null;
    }

    private async Task RecordLoginHistoryAsync(
        Guid tenantId,
        Guid? userId,
        bool succeeded,
        string? failureReason,
        CancellationToken cancellationToken)
    {
        if (!userId.HasValue)
        {
            return;
        }

        var history = UserLoginHistory.Create(
            tenantId,
            userId.Value,
            succeeded,
            _dateTimeProvider.UtcNow,
            GetClientIpAddress(),
            GetUserAgent(),
            failureReason);

        await _dbContext.UserLoginHistories.AddAsync(history, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task CreateUserSessionAsync(Guid userId, Guid tenantId, CancellationToken cancellationToken)
    {
        var refreshTokenDays = _configuration.GetValue("Jwt:RefreshTokenDays", 7);
        var sessionToken = _jwtTokenService.GenerateRefreshToken();
        var session = UserSession.Create(
            tenantId,
            userId,
            _jwtTokenService.HashToken(sessionToken),
            _dateTimeProvider.UtcNow,
            _dateTimeProvider.UtcNow.AddDays(refreshTokenDays),
            GetClientIpAddress(),
            GetUserAgent());

        await _dbContext.UserSessions.AddAsync(session, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private string? GetClientIpAddress() =>
        _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();

    private string? GetUserAgent() =>
        _httpContextAccessor.HttpContext?.Request.Headers.UserAgent.ToString();
}
