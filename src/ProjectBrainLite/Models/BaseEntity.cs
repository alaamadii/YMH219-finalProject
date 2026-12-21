namespace ProjectBrainLite.Models;

/// <summary>
/// Base class for all persistent domain entities in Project Brain Lite.
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// Gets or sets the unique primary key identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the UTC creation timestamp of the entity.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Validates and normalizes entity state before persistence.
    /// </summary>
    /// <exception cref="System.ComponentModel.DataAnnotations.ValidationException">
    /// Thrown when the entity violates business validation rules.
    /// </exception>
    public abstract void Validate();

    /// <summary>
    /// Ensures <see cref="CreatedAt"/> is initialized and stored in UTC.
    /// </summary>
    protected void EnsureUtcCreatedAt()
    {
        if (CreatedAt == default)
        {
            CreatedAt = DateTime.UtcNow;
            return;
        }

        CreatedAt = CreatedAt.Kind switch
        {
            DateTimeKind.Utc => CreatedAt,
            DateTimeKind.Local => CreatedAt.ToUniversalTime(),
            _ => DateTime.SpecifyKind(CreatedAt, DateTimeKind.Utc)
        };
    }
}
