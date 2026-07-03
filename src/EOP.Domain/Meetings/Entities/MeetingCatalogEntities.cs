using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Meetings.Entities;

public class MeetingType : TenantEntity
{
    private MeetingType()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public string Code { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public bool IsActive { get; private set; } = true;

    public static MeetingType Create(
        Guid tenantId,
        string name,
        string code,
        string? description,
        Guid createdById,
        DateTimeOffset createdAt)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(code))
        {
            throw new DomainException("Meeting type name and code are required.");
        }

        var meetingType = new MeetingType
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Code = code.Trim().ToLowerInvariant(),
            Description = description?.Trim()
        };

        meetingType.AssignTenant(tenantId);
        meetingType.MarkAsCreated(createdById, createdAt);

        return meetingType;
    }

    public void Update(string name, string? description, bool isActive, Guid userId, DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Meeting type name is required.");
        }

        Name = name.Trim();
        Description = description?.Trim();
        IsActive = isActive;
        MarkAsUpdated(userId, timestamp);
    }
}

public class MeetingCategory : TenantEntity
{
    private MeetingCategory()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public string Code { get; private set; } = string.Empty;

    public string? Color { get; private set; }

    public bool IsActive { get; private set; } = true;

    public static MeetingCategory Create(
        Guid tenantId,
        string name,
        string code,
        string? color,
        Guid createdById,
        DateTimeOffset createdAt)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(code))
        {
            throw new DomainException("Meeting category name and code are required.");
        }

        var category = new MeetingCategory
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Code = code.Trim().ToLowerInvariant(),
            Color = color?.Trim()
        };

        category.AssignTenant(tenantId);
        category.MarkAsCreated(createdById, createdAt);

        return category;
    }

    public void Update(string name, string? color, bool isActive, Guid userId, DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Meeting category name is required.");
        }

        Name = name.Trim();
        Color = color?.Trim();
        IsActive = isActive;
        MarkAsUpdated(userId, timestamp);
    }
}

public class MeetingLabel : TenantEntity
{
    private MeetingLabel()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public string Color { get; private set; } = "#6366f1";

    public static MeetingLabel Create(
        Guid tenantId,
        string name,
        string color,
        Guid createdById,
        DateTimeOffset createdAt)
    {
        var label = new MeetingLabel
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Color = string.IsNullOrWhiteSpace(color) ? "#6366f1" : color.Trim()
        };

        label.AssignTenant(tenantId);
        label.MarkAsCreated(createdById, createdAt);

        return label;
    }

    public void Update(string name, string color, Guid userId, DateTimeOffset timestamp)
    {
        Name = name.Trim();
        Color = color.Trim();
        MarkAsUpdated(userId, timestamp);
    }
}
