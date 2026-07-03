namespace EOP.SharedKernel.Entities;

public interface IAuditableEntity
{
    DateTimeOffset CreatedAt { get; }

    Guid CreatedById { get; }

    DateTimeOffset UpdatedAt { get; }

    Guid UpdatedById { get; }
}
