using EOP.BuildingBlocks.Context;
using EOP.BuildingBlocks.Platform;
using Microsoft.AspNetCore.Authorization;

namespace EOP.Api.Middleware;

public sealed class TenantMiddleware
{
    private static readonly PathString[] TenantExemptPrefixes =
    [
        new("/api/auth"),
        new("/health"),
        new("/swagger"),
        new("/hangfire")
    ];

    private readonly RequestDelegate _next;

    public TenantMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        ITenantResolver tenantResolver,
        ITenantContext tenantContext)
    {
        var resolutionContext = new TenantResolutionContext(
            context.Request.Headers[TenantHeaders.TenantId].FirstOrDefault(),
            context.Request.Headers[TenantHeaders.TenantSlug].FirstOrDefault(),
            context.User.FindFirst(TenantHeaders.TenantClaim)?.Value);

        var tenantId = await tenantResolver.ResolveAsync(resolutionContext, context.RequestAborted);

        if (tenantId.HasValue)
        {
            tenantContext.SetTenant(tenantId.Value);
            context.Items["TenantId"] = tenantId.Value;
            context.Response.Headers[TenantHeaders.TenantId] = tenantId.Value.ToString();
        }
        else if (RequiresTenant(context))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(new
            {
                title = "Tenant context required.",
                status = 403,
                code = "Auth.TenantRequired"
            });
            return;
        }

        try
        {
            await _next(context);
        }
        finally
        {
            tenantContext.Clear();
        }
    }

    private static bool RequiresTenant(HttpContext context)
    {
        if (HttpMethods.IsOptions(context.Request.Method))
        {
            return false;
        }

        if (TenantExemptPrefixes.Any(prefix => context.Request.Path.StartsWithSegments(prefix)))
        {
            return false;
        }

        var endpoint = context.GetEndpoint();
        if (endpoint?.Metadata.GetMetadata<IAllowAnonymous>() is not null)
        {
            return false;
        }

        return context.User.Identity?.IsAuthenticated == true;
    }
}
