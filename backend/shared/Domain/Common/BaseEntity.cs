namespace ProjectEclipse.Domain.Common;

/// <summary>Base class for all persistent entities.</summary>
public abstract class BaseEntity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAt { get; protected set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; protected set; }

    /// <summary>Marks the entity as modified now. Called by persistence on update.</summary>
    public void Touch() => UpdatedAt = DateTimeOffset.UtcNow;
}
