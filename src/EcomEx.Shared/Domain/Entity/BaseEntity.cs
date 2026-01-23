namespace EcomEx.Shared.Domain.Entity;

public abstract class BaseEntity<TId>(TId id)
{
    public TId Id { get; protected set; } = id;

    // Audit fields (CreatedDate, LastModifiedDate, etc.) are removed.
    // They will be handled as Shadow Properties by EF Core.
}