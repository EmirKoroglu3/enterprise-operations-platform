using EOP.Domain.Identity.Enums;

namespace EOP.Application.Administration.Users.Models;

public sealed record UserListItemDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    UserStatus Status,
    DateTimeOffset? LastLoginAt,
    string PreferredLanguage,
    string TimeZone);

public sealed record UserDetailDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    UserStatus Status,
    string? AvatarUrl,
    string PreferredLanguage,
    string TimeZone,
    DateTimeOffset? LastLoginAt,
    bool MustChangePassword,
    IReadOnlyCollection<string> Roles);

public sealed record CreateUserRequest(
    string Email,
    string FirstName,
    string LastName,
    string Password,
    UserStatus Status = UserStatus.Active);

public sealed record UpdateUserRequest(
    string FirstName,
    string LastName,
    UserStatus Status,
    string PreferredLanguage,
    string TimeZone,
    string? AvatarUrl);

public sealed record UserLoginHistoryDto(
    Guid Id,
    bool Succeeded,
    string? IpAddress,
    string? FailureReason,
    DateTimeOffset OccurredAt);

public sealed record UserSessionDto(
    Guid Id,
    string? IpAddress,
    string? UserAgent,
    DateTimeOffset StartedAt,
    DateTimeOffset ExpiresAt,
    bool IsActive);
