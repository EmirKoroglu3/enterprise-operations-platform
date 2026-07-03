using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;

namespace EOP.Infrastructure.Analytics;

internal interface IAnalyticsCache
{
    Task<T?> GetAsync<T>(string key, CancellationToken ct = default);
    Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken ct = default);
    Task RemoveTenantAsync(Guid tenantId, CancellationToken ct = default);
}

internal sealed class AnalyticsCacheService : IAnalyticsCache
{
    private static readonly TimeSpan DefaultTtl = TimeSpan.FromMinutes(3);
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    private readonly IDistributedCache _distributedCache;
    private readonly IMemoryCache _memoryCache;

    public AnalyticsCacheService(IDistributedCache distributedCache, IMemoryCache memoryCache)
    {
        _distributedCache = distributedCache;
        _memoryCache = memoryCache;
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken ct = default)
    {
        if (_memoryCache.TryGetValue(key, out T? cached))
        {
            return cached;
        }

        var bytes = await _distributedCache.GetAsync(key, ct);
        if (bytes is null || bytes.Length == 0)
        {
            return default;
        }

        var value = JsonSerializer.Deserialize<T>(bytes, JsonOptions);
        if (value is not null)
        {
            _memoryCache.Set(key, value, DefaultTtl);
        }

        return value;
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken ct = default)
    {
        var bytes = JsonSerializer.SerializeToUtf8Bytes(value, JsonOptions);
        await _distributedCache.SetAsync(key, bytes, new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = ttl }, ct);
        _memoryCache.Set(key, value, ttl);
    }

    public Task RemoveTenantAsync(Guid tenantId, CancellationToken ct = default) => Task.CompletedTask;

    public static string ExecutiveKey(Guid tenantId) => $"analytics:{tenantId}:executive";
    public static string PersonalKey(Guid tenantId, Guid userId) => $"analytics:{tenantId}:personal:{userId}";
    public static string DepartmentKey(Guid tenantId, Guid departmentId) => $"analytics:{tenantId}:department:{departmentId}";
}
