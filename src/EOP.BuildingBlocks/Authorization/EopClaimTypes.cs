namespace EOP.BuildingBlocks.Authorization;

public static class EopClaimTypes
{
    public const string TenantId = "tenant_id";

    public const string Permission = "permission";

    public const string Role = "role";

    public const string DepartmentId = "department_id";
}

public static class EopPolicies
{
    public const string PermissionPrefix = "Permission:";
}
