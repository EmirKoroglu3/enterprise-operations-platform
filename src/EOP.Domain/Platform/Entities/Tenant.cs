using EOP.Domain.Platform.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Platform.Entities;

public class Tenant : AuditableEntity
{
    private readonly List<TenantConfigurationEntry> _configurationEntries = [];

    private Tenant()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public string Slug { get; private set; } = string.Empty;

    public TenantStatus Status { get; private set; }

    public TenantPlanType PlanType { get; private set; }

    public Guid? ParentTenantId { get; private set; }

    public IReadOnlyCollection<TenantConfigurationEntry> ConfigurationEntries =>
        _configurationEntries.AsReadOnly();

    public static Tenant Create(
        string name,
        string slug,
        TenantPlanType planType,
        Guid createdById,
        DateTimeOffset createdAt,
        Guid? parentTenantId = null)
    {
        ValidateName(name);
        ValidateSlug(slug);

        if (parentTenantId == Guid.Empty)
        {
            throw new DomainException("ParentTenantId cannot be empty.");
        }

        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Slug = NormalizeSlug(slug),
            Status = TenantStatus.Provisioning,
            PlanType = planType,
            ParentTenantId = parentTenantId
        };

        tenant.MarkAsCreated(createdById, createdAt);

        return tenant;
    }

    public void Activate(Guid userId, DateTimeOffset timestamp)
    {
        EnsureNotPurged();

        if (Status == TenantStatus.Active)
        {
            return;
        }

        if (Status is not (TenantStatus.Provisioning or TenantStatus.Suspended))
        {
            throw new DomainException($"Tenant cannot be activated from status '{Status}'.");
        }

        Status = TenantStatus.Active;
        MarkAsUpdated(userId, timestamp);
    }

    public void Suspend(Guid userId, DateTimeOffset timestamp)
    {
        EnsureNotPurged();

        if (Status != TenantStatus.Active)
        {
            throw new DomainException("Only active tenants can be suspended.");
        }

        Status = TenantStatus.Suspended;
        MarkAsUpdated(userId, timestamp);
    }

    public void Deactivate(Guid userId, DateTimeOffset timestamp)
    {
        EnsureNotPurged();

        if (Status is TenantStatus.Deactivated or TenantStatus.Purged)
        {
            return;
        }

        Status = TenantStatus.Deactivated;
        SoftDelete(userId, timestamp);
    }

    public TenantConfigurationEntry SetConfiguration(
        string key,
        string value,
        Guid userId,
        DateTimeOffset timestamp)
    {
        EnsureMutable();

        if (string.IsNullOrWhiteSpace(key))
        {
            throw new DomainException("Configuration key is required.");
        }

        var normalizedKey = key.Trim().ToLowerInvariant();
        var existing = _configurationEntries.FirstOrDefault(entry =>
            entry.Key.Equals(normalizedKey, StringComparison.Ordinal));

        if (existing is not null)
        {
            existing.UpdateValue(value, userId, timestamp);
            MarkAsUpdated(userId, timestamp);
            return existing;
        }

        var entry = TenantConfigurationEntry.Create(Id, normalizedKey, value, userId, timestamp);
        _configurationEntries.Add(entry);
        MarkAsUpdated(userId, timestamp);

        return entry;
    }

    public void Rename(string name, Guid userId, DateTimeOffset timestamp)
    {
        EnsureMutable();
        ValidateName(name);
        Name = name.Trim();
        MarkAsUpdated(userId, timestamp);
    }

    private void EnsureMutable()
    {
        if (Status is TenantStatus.Deactivated or TenantStatus.Purged)
        {
            throw new DomainException("Tenant is read-only in its current status.");
        }
    }

    private void EnsureNotPurged()
    {
        if (Status == TenantStatus.Purged)
        {
            throw new DomainException("Purged tenant cannot be modified.");
        }
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Tenant name is required.");
        }

        if (name.Trim().Length is < 2 or > 200)
        {
            throw new DomainException("Tenant name must be between 2 and 200 characters.");
        }
    }

    private static void ValidateSlug(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            throw new DomainException("Tenant slug is required.");
        }

        var normalized = NormalizeSlug(slug);

        if (normalized.Length is < 3 or > 50)
        {
            throw new DomainException("Tenant slug must be between 3 and 50 characters.");
        }

        if (!normalized.All(character => char.IsLetterOrDigit(character) || character == '-'))
        {
            throw new DomainException("Tenant slug may only contain lowercase letters, numbers, and hyphens.");
        }
    }

    private static string NormalizeSlug(string slug) => slug.Trim().ToLowerInvariant();
}
