using EOP.BuildingBlocks.Correlation;

namespace EOP.Api.Middleware;

public sealed class CorrelationIdMiddleware
{
    public const string HeaderName = "X-Correlation-Id";

    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ICorrelationIdProvider correlationIdProvider)
    {
        var correlationId = context.Request.Headers.TryGetValue(HeaderName, out var headerValue)
            && Guid.TryParse(headerValue.FirstOrDefault(), out var parsedCorrelationId)
            ? parsedCorrelationId
            : Guid.NewGuid();

        correlationIdProvider.SetCorrelationId(correlationId);
        context.Items["CorrelationId"] = correlationId;
        context.Response.Headers[HeaderName] = correlationId.ToString();

        await _next(context);
    }
}
