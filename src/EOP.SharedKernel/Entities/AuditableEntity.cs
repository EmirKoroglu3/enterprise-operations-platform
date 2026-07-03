namespace EOP.SharedKernel.Entities;

public abstract class AuditableEntity : BaseEntity, ISoftDeletable, IAuditableEntity
{
    public DateTimeOffset CreatedAt { get; protected set; }

    public Guid CreatedById { get; protected set; }

    public DateTimeOffset UpdatedAt { get; protected set; }

    public Guid UpdatedById { get; protected set; }

    public bool IsDeleted { get; protected set; }

    public DateTimeOffset? DeletedAt { get; protected set; }

    public Guid? DeletedById { get; protected set; }

    protected void MarkAsCreated(Guid userId, DateTimeOffset timestamp)
    {
        CreatedAt = timestamp;
        CreatedById = userId;
        UpdatedAt = timestamp;
        UpdatedById = userId;
    }

    protected void MarkAsUpdated(Guid userId, DateTimeOffset timestamp)
    {
        UpdatedAt = timestamp;
        UpdatedById = userId;
    }

    protected void MarkAsDeleted(Guid userId, DateTimeOffset timestamp)
    {
        IsDeleted = true;
        DeletedAt = timestamp;
        DeletedById = userId;
        UpdatedAt = timestamp;
        UpdatedById = userId;
    }

    protected void MarkAsRestored(Guid userId, DateTimeOffset timestamp)
    {
        IsDeleted = false;
        DeletedAt = null;
        DeletedById = null;
        UpdatedAt = timestamp;
        UpdatedById = userId;
    }

    public void SoftDelete(Guid userId, DateTimeOffset timestamp) =>
        MarkAsDeleted(userId, timestamp);

    public void Restore(Guid userId, DateTimeOffset timestamp) =>
        MarkAsRestored(userId, timestamp);

    public void ApplyCreation(Guid userId, DateTimeOffset timestamp) =>
        MarkAsCreated(userId, timestamp);

    public void ApplyUpdate(Guid userId, DateTimeOffset timestamp) =>
        MarkAsUpdated(userId, timestamp);
}
