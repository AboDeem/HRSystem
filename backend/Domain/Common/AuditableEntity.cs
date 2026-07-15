namespace SMIT.HR.Domain.Common;

public abstract class AuditableEntity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();

    public DateTime CreatedAtUtc { get; protected set; } = DateTime.UtcNow;

    public DateTime? ModifiedAtUtc { get; protected set; }

    public void MarkCreated(DateTime utcNow)
    {
        CreatedAtUtc = utcNow;
        ModifiedAtUtc = null;
    }

    public void MarkModified(DateTime utcNow)
    {
        ModifiedAtUtc = utcNow;
    }
}
