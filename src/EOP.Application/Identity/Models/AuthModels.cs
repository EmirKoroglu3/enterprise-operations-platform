namespace EOP.Application.Identity.Models;

public sealed record AuthTokenResponse(
    string AccessToken,
    string RefreshToken,
    DateTimeOffset AccessTokenExpiresAt,
    Guid UserId,
    Guid TenantId,
    string Email,
    IReadOnlyCollection<string> Roles,
    IReadOnlyCollection<string> Permissions);

public sealed record LoginRequest(string Email, string Password, Guid? TenantId, string? TenantSlug);

public sealed record RefreshTokenRequest(string RefreshToken, Guid? TenantId);

public sealed record LogoutRequest(string RefreshToken);
