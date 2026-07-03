using System.Net.Http.Headers;
using System.Text.Json;
using EOP.BuildingBlocks.Microsoft;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Graph;
using Microsoft.Kiota.Abstractions.Authentication;

namespace EOP.Infrastructure.Microsoft.Providers;

internal sealed class MicrosoftGraphProvider : IMicrosoftGraphProvider
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly Microsoft365Options _options;
    private readonly ILogger<MicrosoftGraphProvider> _logger;

    public MicrosoftGraphProvider(
        IHttpClientFactory httpClientFactory,
        IOptions<Microsoft365Options> options,
        ILogger<MicrosoftGraphProvider> logger)
    {
        _httpClientFactory = httpClientFactory;
        _options = options.Value;
        _logger = logger;
    }

    public Task<MicrosoftAuthorizationUrlResult> GetAuthorizationUrlAsync(
        MicrosoftAuthorizationRequest request, CancellationToken cancellationToken = default)
    {
        var tenantConfig = request.State; // state carries serialized context from service layer
        var scopes = request.AdditionalScopes is { Count: > 0 }
            ? string.Join(' ', request.AdditionalScopes)
            : "openid profile offline_access User.Read Calendars.ReadWrite Mail.Send Files.ReadWrite.All Sites.ReadWrite.All ChannelMessage.Send";
        var url =
            $"{_options.Authority}/common/oauth2/v2.0/authorize" +
            $"?client_id={{CLIENT_ID}}&response_type=code&redirect_uri={{REDIRECT}}&response_mode=query&scope={Uri.EscapeDataString(scopes)}&state={Uri.EscapeDataString(request.State)}";
        return Task.FromResult(new MicrosoftAuthorizationUrlResult(url, request.State));
    }

    public Task<MicrosoftTokenSet> RefreshTokenAsync(
        string refreshToken, CancellationToken cancellationToken = default) =>
        throw new InvalidOperationException("Use RefreshTokenWithCredentialsAsync.");

    public Task<MicrosoftTokenSet> RefreshTokenWithCredentialsAsync(
        MicrosoftClientCredentialsRequest credentials,
        string refreshToken,
        CancellationToken cancellationToken = default) =>
        RequestTokenAsync(
            credentials.MicrosoftTenantId,
            credentials.ClientId,
            credentials.ClientSecret,
            new Dictionary<string, string>
            {
                ["grant_type"] = "refresh_token",
                ["refresh_token"] = refreshToken,
                ["scope"] = string.Join(' ', credentials.Scopes)
            },
            cancellationToken);

    public Task<MicrosoftTokenSet> ExchangeAuthorizationCodeWithCredentialsAsync(
        MicrosoftClientCredentialsRequest credentials,
        MicrosoftTokenExchangeRequest request,
        CancellationToken cancellationToken = default) =>
        RequestTokenAsync(
            credentials.MicrosoftTenantId,
            credentials.ClientId,
            credentials.ClientSecret,
            new Dictionary<string, string>
            {
                ["grant_type"] = "authorization_code",
                ["code"] = request.AuthorizationCode,
                ["redirect_uri"] = request.RedirectUri,
                ["scope"] = string.Join(' ', credentials.Scopes)
            },
            cancellationToken);

    public Task<MicrosoftTokenSet> ExchangeAuthorizationCodeAsync(
        MicrosoftTokenExchangeRequest request, CancellationToken cancellationToken = default) =>
        throw new InvalidOperationException("Use ExchangeAuthorizationCodeWithCredentialsAsync.");

    public async Task<MicrosoftTokenSet> GetClientCredentialsTokenAsync(
        MicrosoftClientCredentialsRequest request, CancellationToken cancellationToken = default)
    {
        return await RequestTokenAsync(
            request.MicrosoftTenantId,
            request.ClientId,
            request.ClientSecret,
            new Dictionary<string, string>
            {
                ["grant_type"] = "client_credentials",
                ["scope"] = string.Join(' ', request.Scopes)
            },
            cancellationToken);
    }

    public async Task<MicrosoftGraphHealthResult> CheckHealthAsync(
        MicrosoftGraphAuthMode authMode,
        string accessToken,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var client = CreateGraphClient(accessToken);
            await client.Me.GetAsync(cancellationToken: cancellationToken);
            return new MicrosoftGraphHealthResult(true, "Graph API reachable.", DateTimeOffset.UtcNow);
        }
        catch (Exception)
        {
            try
            {
                var client = CreateGraphClient(accessToken);
                await client.Organization.GetAsync(cancellationToken: cancellationToken);
                return new MicrosoftGraphHealthResult(true, "Graph API reachable (application).", DateTimeOffset.UtcNow);
            }
            catch (Exception inner)
            {
                _logger.LogWarning(inner, "Microsoft Graph health check failed.");
                return new MicrosoftGraphHealthResult(false, inner.Message, DateTimeOffset.UtcNow);
            }
        }
    }

    public async Task<string> GetUserProfileAsync(string accessToken, CancellationToken cancellationToken = default)
    {
        var client = CreateGraphClient(accessToken);
        var me = await client.Me.GetAsync(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("User profile not found.");
        return me.Id ?? throw new InvalidOperationException("User id missing.");
    }

    internal static GraphServiceClient CreateGraphClient(string accessToken)
    {
        var provider = new BaseBearerTokenAuthenticationProvider(new StaticAccessTokenProvider(accessToken));
        return new GraphServiceClient(provider);
    }

    internal async Task<MicrosoftTokenSet> RequestTokenAsync(
        string microsoftTenantId,
        string clientId,
        string clientSecret,
        Dictionary<string, string> form,
        CancellationToken cancellationToken)
    {
        form["client_id"] = clientId;
        form["client_secret"] = clientSecret;
        var client = _httpClientFactory.CreateClient("MicrosoftOAuth");
        using var content = new FormUrlEncodedContent(form);
        var response = await client.PostAsync(
            $"{_options.Authority}/{microsoftTenantId}/oauth2/v2.0/token",
            content,
            cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"Token request failed: {body}");

        using var doc = JsonDocument.Parse(body);
        var root = doc.RootElement;
        var accessToken = root.GetProperty("access_token").GetString()!;
        var refreshToken = root.TryGetProperty("refresh_token", out var rt) ? rt.GetString() : null;
        var expiresIn = root.GetProperty("expires_in").GetInt32();
        var scope = root.TryGetProperty("scope", out var sc) ? sc.GetString() : null;
        return new MicrosoftTokenSet(accessToken, refreshToken, DateTimeOffset.UtcNow.AddSeconds(expiresIn), scope);
    }

    internal async Task<MicrosoftTokenSet> RefreshTokenWithCredentialsAsync(
        string microsoftTenantId,
        string clientId,
        string clientSecret,
        string refreshToken,
        string scopes,
        CancellationToken cancellationToken)
    {
        return await RequestTokenAsync(
            microsoftTenantId, clientId, clientSecret,
            new Dictionary<string, string>
            {
                ["grant_type"] = "refresh_token",
                ["refresh_token"] = refreshToken,
                ["scope"] = scopes
            },
            cancellationToken);
    }

    private sealed class StaticAccessTokenProvider(string accessToken) : IAccessTokenProvider
    {
        public AllowedHostsValidator AllowedHostsValidator { get; } = new();

        public Task<string> GetAuthorizationTokenAsync(
            Uri uri,
            Dictionary<string, object>? additionalAuthenticationContext = null,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(accessToken);
    }
}
