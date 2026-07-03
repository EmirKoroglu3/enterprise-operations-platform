using EOP.BuildingBlocks.Authorization;
using Microsoft.AspNetCore.Authorization;

namespace EOP.Api.Authorization;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class RequirePermissionAttribute : AuthorizeAttribute
{
    public RequirePermissionAttribute(string permissionCode)
    {
        Policy = $"{EopPolicies.PermissionPrefix}{permissionCode}";
    }
}
