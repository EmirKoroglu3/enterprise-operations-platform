namespace EOP.BuildingBlocks.Context;

public interface ICurrentUserContext
{
    Guid? UserId { get; }

    bool IsAuthenticated { get; }
}
