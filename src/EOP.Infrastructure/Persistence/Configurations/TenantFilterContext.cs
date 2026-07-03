namespace EOP.Infrastructure.Persistence.Configurations;

internal static class TenantFilterContext
{
    private static readonly AsyncLocal<Guid?> Current = new();

    public static Guid? CurrentTenantId
    {
        get => Current.Value;
        set => Current.Value = value;
    }
}
