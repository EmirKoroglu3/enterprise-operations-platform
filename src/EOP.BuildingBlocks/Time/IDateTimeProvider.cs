namespace EOP.BuildingBlocks.Time;

public interface IDateTimeProvider
{
    DateTimeOffset UtcNow { get; }
}
