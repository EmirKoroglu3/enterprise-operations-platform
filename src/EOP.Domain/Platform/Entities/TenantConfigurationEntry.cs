using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Platform.Entities;

public class TenantConfigurationEntry : BaseEntity
{
    private TenantConfigurationEntry()
    {
    }

    public Guid TenantId { get; private set; }

    public string Key { get; private set; } = string.Empty;

    public string Value { get; private set; } = string.Empty;

    public DateTimeOffset UpdatedAt { get; private set; }

    public Guid UpdatedById { get; private set; }

    public static TenantConfigurationEntry Create(
        Guid tenantId,
        string key,
        string value,
        Guid userId,
        DateTimeOffset timestamp)
    {
        if (tenantId == Guid.Empty)
        {
            throw new DomainException("TenantId is required.");
        }

        return new TenantConfigurationEntry
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Key = key,
            Value = value,
            UpdatedAt = timestamp,
            UpdatedById = userId
        };
    }

    public void UpdateValue(string value, Guid userId, DateTimeOffset timestamp)
    {
        Value = value;
        UpdatedAt = timestamp;
        UpdatedById = userId;
    }
}
