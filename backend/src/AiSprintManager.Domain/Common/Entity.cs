namespace AiSprintManager.Domain.Common;

/// <summary>
/// Base type for entities with a surrogate Guid key and creation timestamp.
/// </summary>
public abstract class Entity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
