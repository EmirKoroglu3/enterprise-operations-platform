namespace EOP.SharedKernel.Entities;

public interface ISoftDeletable
{
    bool IsDeleted { get; }

    DateTimeOffset? DeletedAt { get; }

    Guid? DeletedById { get; }
}
