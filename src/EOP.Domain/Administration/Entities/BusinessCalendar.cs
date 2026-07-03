using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Administration.Entities;

public class BusinessCalendar : TenantEntity
{
    private BusinessCalendar()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public string TimeZone { get; private set; } = "UTC";

    public string WorkingDays { get; private set; } = "1,2,3,4,5";

    public TimeOnly WorkDayStart { get; private set; } = new(9, 0);

    public TimeOnly WorkDayEnd { get; private set; } = new(18, 0);

    public bool IsDefault { get; private set; }

    public static BusinessCalendar Create(
        Guid tenantId,
        string name,
        string timeZone,
        Guid createdById,
        DateTimeOffset createdAt,
        bool isDefault = false)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Calendar name is required.");
        }

        var calendar = new BusinessCalendar
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            TimeZone = string.IsNullOrWhiteSpace(timeZone) ? "UTC" : timeZone.Trim(),
            IsDefault = isDefault
        };

        calendar.AssignTenant(tenantId);
        calendar.MarkAsCreated(createdById, createdAt);

        return calendar;
    }

    public void UpdateSchedule(
        string timeZone,
        string workingDays,
        TimeOnly workDayStart,
        TimeOnly workDayEnd,
        Guid userId,
        DateTimeOffset timestamp)
    {
        TimeZone = timeZone.Trim();
        WorkingDays = workingDays.Trim();
        WorkDayStart = workDayStart;
        WorkDayEnd = workDayEnd;
        MarkAsUpdated(userId, timestamp);
    }
}
