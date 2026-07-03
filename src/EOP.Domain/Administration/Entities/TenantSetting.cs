using EOP.Domain.Administration.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Administration.Entities;

public class TenantSetting : TenantEntity
{
    private TenantSetting()
    {
    }

    public SettingCategory Category { get; private set; }

    public string Key { get; private set; } = string.Empty;

    public string Value { get; private set; } = string.Empty;

    public static TenantSetting Create(
        Guid tenantId,
        SettingCategory category,
        string key,
        string value,
        Guid createdById,
        DateTimeOffset createdAt)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            throw new DomainException("Setting key is required.");
        }

        var setting = new TenantSetting
        {
            Id = Guid.NewGuid(),
            Category = category,
            Key = key.Trim().ToLowerInvariant(),
            Value = value
        };

        setting.AssignTenant(tenantId);
        setting.MarkAsCreated(createdById, createdAt);

        return setting;
    }

    public void UpdateValue(string value, Guid userId, DateTimeOffset timestamp)
    {
        Value = value;
        MarkAsUpdated(userId, timestamp);
    }
}
