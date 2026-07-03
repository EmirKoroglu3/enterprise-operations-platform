using EOP.BuildingBlocks.Authorization;
using EOP.BuildingBlocks.Context;
using EOP.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
namespace EOP.Infrastructure.Identity.Authorization;

public sealed class PermissionRequirement : IAuthorizationRequirement
{
    public PermissionRequirement(string permissionCode)
    {
        PermissionCode = permissionCode;
    }

    public string PermissionCode { get; }
}

public sealed class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    private readonly IPermissionService _permissionService;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly ITenantContext _tenantContext;

    public PermissionAuthorizationHandler(
        IPermissionService permissionService,
        ICurrentUserContext currentUserContext,
        ITenantContext tenantContext)
    {
        _permissionService = permissionService;
        _currentUserContext = currentUserContext;
        _tenantContext = tenantContext;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        if (!_currentUserContext.IsAuthenticated ||
            !_currentUserContext.UserId.HasValue ||
            !_tenantContext.HasTenant)
        {
            return;
        }

        var hasPermission = await _permissionService.HasPermissionAsync(
            _currentUserContext.UserId.Value,
            _tenantContext.TenantId!.Value,
            requirement.PermissionCode);

        if (hasPermission)
        {
            context.Succeed(requirement);
        }
    }
}

public sealed class TenantMembershipRequirement : IAuthorizationRequirement;

public sealed class TenantMembershipAuthorizationHandler : AuthorizationHandler<TenantMembershipRequirement>
{
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly ApplicationDbContext _dbContext;

    public TenantMembershipAuthorizationHandler(
        ITenantContext tenantContext,
        ICurrentUserContext currentUserContext,
        ApplicationDbContext dbContext)
    {
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
        _dbContext = dbContext;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        TenantMembershipRequirement requirement)
    {
        if (!_currentUserContext.IsAuthenticated
            || !_currentUserContext.UserId.HasValue
            || !_tenantContext.HasTenant)
        {
            return;
        }

        var isMember = await _dbContext.UserTenantMemberships
            .IgnoreQueryFilters()
            .AnyAsync(membership =>
                membership.UserId == _currentUserContext.UserId.Value
                && membership.TenantId == _tenantContext.TenantId!.Value);

        if (isMember)
        {
            context.Succeed(requirement);
        }
    }
}
