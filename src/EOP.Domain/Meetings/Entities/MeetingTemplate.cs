using EOP.Domain.Meetings.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Meetings.Entities;

public class MeetingTemplate : TenantEntity
{
    private MeetingTemplate()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public Guid? MeetingTypeId { get; private set; }

    public Guid? CategoryId { get; private set; }

    public MeetingFormat DefaultFormat { get; private set; } = MeetingFormat.Online;

    public MeetingScope DefaultScope { get; private set; } = MeetingScope.Internal;

    public MeetingPriority DefaultPriority { get; private set; } = MeetingPriority.Medium;

    public int DefaultDurationMinutes { get; private set; } = 60;

    public bool IsActive { get; private set; } = true;

    public static MeetingTemplate Create(
        Guid tenantId,
        string name,
        Guid createdById,
        DateTimeOffset createdAt,
        string? description = null,
        Guid? meetingTypeId = null,
        Guid? categoryId = null,
        MeetingFormat defaultFormat = MeetingFormat.Online,
        MeetingScope defaultScope = MeetingScope.Internal,
        MeetingPriority defaultPriority = MeetingPriority.Medium,
        int defaultDurationMinutes = 60)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Template name is required.");
        }

        var template = new MeetingTemplate
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Description = description?.Trim(),
            MeetingTypeId = meetingTypeId,
            CategoryId = categoryId,
            DefaultFormat = defaultFormat,
            DefaultScope = defaultScope,
            DefaultPriority = defaultPriority,
            DefaultDurationMinutes = defaultDurationMinutes
        };

        template.AssignTenant(tenantId);
        template.MarkAsCreated(createdById, createdAt);

        return template;
    }

    public void Update(
        string name,
        string? description,
        Guid? meetingTypeId,
        Guid? categoryId,
        MeetingFormat defaultFormat,
        MeetingScope defaultScope,
        MeetingPriority defaultPriority,
        int defaultDurationMinutes,
        bool isActive,
        Guid userId,
        DateTimeOffset timestamp)
    {
        Name = name.Trim();
        Description = description?.Trim();
        MeetingTypeId = meetingTypeId;
        CategoryId = categoryId;
        DefaultFormat = defaultFormat;
        DefaultScope = defaultScope;
        DefaultPriority = defaultPriority;
        DefaultDurationMinutes = defaultDurationMinutes;
        IsActive = isActive;
        MarkAsUpdated(userId, timestamp);
    }
}

public class MeetingRoom : TenantEntity
{
    private MeetingRoom()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public string Code { get; private set; } = string.Empty;

    public string? Location { get; private set; }

    public int Capacity { get; private set; }

    public bool IsActive { get; private set; } = true;

    public static MeetingRoom Create(
        Guid tenantId,
        string name,
        string code,
        int capacity,
        Guid createdById,
        DateTimeOffset createdAt,
        string? location = null)
    {
        if (capacity < 1)
        {
            throw new DomainException("Room capacity must be at least 1.");
        }

        var room = new MeetingRoom
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Code = code.Trim().ToUpperInvariant(),
            Location = location?.Trim(),
            Capacity = capacity
        };

        room.AssignTenant(tenantId);
        room.MarkAsCreated(createdById, createdAt);

        return room;
    }

    public void Update(string name, string? location, int capacity, bool isActive, Guid userId, DateTimeOffset timestamp)
    {
        if (capacity < 1)
        {
            throw new DomainException("Room capacity must be at least 1.");
        }

        Name = name.Trim();
        Location = location?.Trim();
        Capacity = capacity;
        IsActive = isActive;
        MarkAsUpdated(userId, timestamp);
    }
}
