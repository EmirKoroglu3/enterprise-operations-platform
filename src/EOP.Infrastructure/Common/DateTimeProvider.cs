using EOP.BuildingBlocks.Time;

namespace EOP.Infrastructure.Common;

internal sealed class DateTimeProvider : IDateTimeProvider
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
