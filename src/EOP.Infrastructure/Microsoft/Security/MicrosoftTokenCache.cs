using System.Collections.Concurrent;
using EOP.BuildingBlocks.Microsoft;

namespace EOP.Infrastructure.Microsoft.Security;

internal sealed class MicrosoftTokenCache : IMicrosoftTokenCache
{
    private readonly ConcurrentDictionary<Guid, MicrosoftTokenSet> _applicationTokens = new();
    private readonly ConcurrentDictionary<string, (Guid TenantId, Guid UserId)> _oauthStates = new();

    public Task<MicrosoftTokenSet?> GetApplicationTokenAsync(Guid eopTenantId, CancellationToken cancellationToken = default) =>
        Task.FromResult(_applicationTokens.TryGetValue(eopTenantId, out var token) ? token : null);

    public Task SetApplicationTokenAsync(Guid eopTenantId, MicrosoftTokenSet token, CancellationToken cancellationToken = default)
    {
        _applicationTokens[eopTenantId] = token;
        return Task.CompletedTask;
    }

    public Task InvalidateApplicationTokenAsync(Guid eopTenantId, CancellationToken cancellationToken = default)
    {
        _applicationTokens.TryRemove(eopTenantId, out _);
        return Task.CompletedTask;
    }

    public Task StoreOAuthStateAsync(
        string nonce,
        Guid eopTenantId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        _oauthStates[nonce] = (eopTenantId, userId);
        return Task.CompletedTask;
    }

    public Task<bool> TryConsumeOAuthStateAsync(
        string nonce,
        Guid eopTenantId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (!_oauthStates.TryRemove(nonce, out var state))
        {
            return Task.FromResult(false);
        }

        return Task.FromResult(state.TenantId == eopTenantId && state.UserId == userId);
    }
}
