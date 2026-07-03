using EOP.Domain.Identity.Enums;
using Microsoft.AspNetCore.Identity;

namespace EOP.Infrastructure.Identity.Entities;

public class ApplicationUser : IdentityUser<Guid>
{
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public UserStatus Status { get; set; } = UserStatus.Active;

    public string? AvatarUrl { get; set; }

    public string PreferredLanguage { get; set; } = "en";

    public string TimeZone { get; set; } = "UTC";

    public DateTimeOffset? LastLoginAt { get; set; }

    public bool MustChangePassword { get; set; }

    public string FullName => $"{FirstName} {LastName}".Trim();
}
