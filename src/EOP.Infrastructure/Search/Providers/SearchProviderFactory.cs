using EOP.BuildingBlocks.Search;
using EOP.Domain.Search.Enums;
using Microsoft.Extensions.Configuration;

namespace EOP.Infrastructure.Search.Providers;

internal sealed class SearchProviderFactory : ISearchProviderFactory
{
    private readonly IEnumerable<ISearchProvider> _providers;
    private readonly SearchProviderKind _activeKind;

    public SearchProviderFactory(IEnumerable<ISearchProvider> providers, IConfiguration configuration)
    {
        _providers = providers;
        var configured = configuration.GetValue<string>("Search:Provider") ?? "PostgreSql";
        _activeKind = Enum.TryParse<SearchProviderKind>(configured, true, out var kind)
            ? kind
            : SearchProviderKind.PostgreSql;
    }

    public ISearchProvider GetActiveProvider() => GetProvider(_activeKind);

    public ISearchProvider GetProvider(SearchProviderKind kind) =>
        _providers.First(p => p.Kind == kind);

    public IReadOnlyList<ISearchProvider> GetAllProviders() => _providers.ToList();
}
