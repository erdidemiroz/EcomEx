namespace EcomEx.Shared.Domain.Entity;

public abstract class BaseEntity
{
    public Guid Id { get; protected set; }

    public DateTime CreatedDate { get; protected set; } = DateTime.UtcNow;

    public DateTime? LastModifiedDate{ get; protected set; }

    public bool IsDeleted { get; protected set; }

    public DateTime? DeletedDate { get; protected set; }

    public virtual void MarkAsDeleted()
    {
        IsDeleted = true;
        DeletedDate = DateTime.UtcNow;
        LastModifiedDate = DateTime.UtcNow;
    }

    protected void SetLastModified()
    {
        LastModifiedDate = DateTime.UtcNow;
    }
}