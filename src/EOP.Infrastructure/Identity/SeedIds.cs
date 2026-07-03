namespace EOP.Infrastructure.Identity;

public static class SeedIds
{
    public static readonly Guid DefaultTenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public static readonly Guid AdminUserId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public static readonly Guid SuperAdminRoleId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    public static readonly Guid DefaultCompanyId = Guid.Parse("44444444-4444-4444-4444-444444444444");

    public static readonly Guid DefaultBranchId = Guid.Parse("55555555-5555-5555-5555-555555555555");

    public static readonly Guid DefaultDepartmentId = Guid.Parse("66666666-6666-6666-6666-666666666666");

    public const string DefaultTenantSlug = "default";

    public const string AdminEmail = "admin@eop.local";

    public const string AdminPassword = "Admin123!";
}
