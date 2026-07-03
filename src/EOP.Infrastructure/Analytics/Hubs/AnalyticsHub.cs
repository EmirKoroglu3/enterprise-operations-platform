using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using EOP.BuildingBlocks.Authorization;
using EOP.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Analytics.Hubs;

public static class AnalyticsHubGroups
{
    public static string User(Guid userId) => $"analytics:user:{userId}";
    public static string Tenant(Guid tenantId) => $"analytics:tenant:{tenantId}";
}

[Authorize]
public sealed class AnalyticsHub : Hub
{
    private readonly ApplicationDbContext _dbContext;

    public AnalyticsHub(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public override async Task OnConnectedAsync()
    {
        var userIdValue = Context.User?.FindFirstValue(JwtRegisteredClaimNames.Sub);
        if (!string.IsNullOrWhiteSpace(userIdValue) && Guid.TryParse(userIdValue, out var userId))
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, AnalyticsHubGroups.User(userId));
        }

        var tenantIdValue = Context.User?.FindFirstValue(EopClaimTypes.TenantId);
        if (!string.IsNullOrWhiteSpace(tenantIdValue)
            && Guid.TryParse(tenantIdValue, out var tenantId)
            && Guid.TryParse(userIdValue, out var tenantUserId)
            && await HasTenantMembershipAsync(tenantUserId, tenantId))
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, AnalyticsHubGroups.Tenant(tenantId));
        }

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userIdValue = Context.User?.FindFirstValue(JwtRegisteredClaimNames.Sub);
        if (!string.IsNullOrWhiteSpace(userIdValue) && Guid.TryParse(userIdValue, out var userId))
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, AnalyticsHubGroups.User(userId));
        }

        var tenantIdValue = Context.User?.FindFirstValue(EopClaimTypes.TenantId);
        if (!string.IsNullOrWhiteSpace(tenantIdValue) && Guid.TryParse(tenantIdValue, out var tenantId))
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, AnalyticsHubGroups.Tenant(tenantId));
        }

        await base.OnDisconnectedAsync(exception);
    }

    private Task<bool> HasTenantMembershipAsync(Guid userId, Guid tenantId) =>
        _dbContext.UserTenantMemberships
            .IgnoreQueryFilters()
            .AnyAsync(membership => membership.UserId == userId && membership.TenantId == tenantId);
}
