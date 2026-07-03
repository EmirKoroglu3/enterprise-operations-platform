using EOP.Domain.Meetings.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Meetings.Entities;

public class AgendaCategory : TenantEntity
{
    private AgendaCategory()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public string? Color { get; private set; }
    public bool IsActive { get; private set; } = true;

    public static AgendaCategory Create(
        Guid tenantId, string name, string code, string? color,
        Guid createdById, DateTimeOffset createdAt)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(code))
        {
            throw new DomainException("Agenda category name and code are required.");
        }

        var entity = new AgendaCategory
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Code = code.Trim().ToLowerInvariant(),
            Color = color?.Trim()
        };
        entity.AssignTenant(tenantId);
        entity.MarkAsCreated(createdById, createdAt);
        return entity;
    }

    public void Update(string name, string? color, bool isActive, Guid userId, DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Agenda category name is required.");
        }

        Name = name.Trim();
        Color = color?.Trim();
        IsActive = isActive;
        MarkAsUpdated(userId, timestamp);
    }
}

public class AgendaTag : TenantEntity
{
    private AgendaTag()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string Color { get; private set; } = "#6366f1";

    public static AgendaTag Create(
        Guid tenantId, string name, string color,
        Guid createdById, DateTimeOffset createdAt)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Agenda tag name is required.");
        }

        var entity = new AgendaTag
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Color = string.IsNullOrWhiteSpace(color) ? "#6366f1" : color.Trim()
        };
        entity.AssignTenant(tenantId);
        entity.MarkAsCreated(createdById, createdAt);
        return entity;
    }

    public void Update(string name, string color, Guid userId, DateTimeOffset timestamp)
    {
        Name = name.Trim();
        Color = color.Trim();
        MarkAsUpdated(userId, timestamp);
    }
}

public class AgendaTemplate : TenantEntity
{
    private readonly List<AgendaTemplateItem> _items = [];

    private AgendaTemplate()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public AgendaTemplateStatus Status { get; private set; } = AgendaTemplateStatus.Active;
    public IReadOnlyCollection<AgendaTemplateItem> Items => _items.AsReadOnly();

    public static AgendaTemplate Create(
        Guid tenantId, string name, string? description,
        Guid createdById, DateTimeOffset createdAt)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Agenda template name is required.");
        }

        var entity = new AgendaTemplate
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Description = description?.Trim()
        };
        entity.AssignTenant(tenantId);
        entity.MarkAsCreated(createdById, createdAt);
        return entity;
    }

    public AgendaTemplateItem AddItem(
        string title, int orderIndex, int estimatedMinutes,
        Guid? categoryId, Guid createdById, DateTimeOffset createdAt)
    {
        var item = AgendaTemplateItem.Create(Id, TenantId, title, orderIndex, estimatedMinutes, categoryId, createdById, createdAt);
        _items.Add(item);
        MarkAsUpdated(createdById, createdAt);
        return item;
    }
}

public class AgendaTemplateItem : TenantEntity
{
    private AgendaTemplateItem()
    {
    }

    public Guid TemplateId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public int OrderIndex { get; private set; }
    public int EstimatedDurationMinutes { get; private set; }
    public Guid? CategoryId { get; private set; }

    public static AgendaTemplateItem Create(
        Guid templateId, Guid tenantId, string title, int orderIndex,
        int estimatedMinutes, Guid? categoryId,
        Guid createdById, DateTimeOffset createdAt)
    {
        var item = new AgendaTemplateItem
        {
            Id = Guid.NewGuid(),
            TemplateId = templateId,
            Title = title.Trim(),
            OrderIndex = orderIndex,
            EstimatedDurationMinutes = estimatedMinutes < 0 ? 0 : estimatedMinutes,
            CategoryId = categoryId
        };
        item.AssignTenant(tenantId);
        item.MarkAsCreated(createdById, createdAt);
        return item;
    }
}
