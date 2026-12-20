namespace CareFlow.Domain.Common;

/// <summary>
/// Base entity with PostgreSQL UUID primary key generated sequentially in .NET 10 via Guid.CreateVersion7().
/// </summary>
public abstract class EntityBase
{
    public Guid Id { get; set; } = UuidV7.New();
}

/// <summary>
/// Base entity supporting CareFlow's soft-deletion policy alongside partial unique indexes (WHERE is_deleted = false).
/// </summary>
public abstract class SoftDeletableEntity : EntityBase
{
    public bool IsDeleted { get; set; }
    public DateTimeOffset? DeletedAtUtc { get; set; }
    public Guid? DeletedBy { get; set; }
}

/// <summary>
/// Deterministic .NET 10 UUIDv7 generator wrapper.
/// </summary>
public static class UuidV7
{
    public static Guid New() => Guid.CreateVersion7();

    public static Guid New(DateTimeOffset timestampUtc) => Guid.CreateVersion7(timestampUtc);
}
