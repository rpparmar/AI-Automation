namespace dotnetbackendsql.Domain.Common;

/// <summary>
/// Provides shared identity and audit timestamp properties for domain entities.
/// </summary>
public abstract class BaseEntity
{
    #region Constructor

    /// <summary>
    /// Initializes a new entity instance for ORM materialization.
    /// </summary>
    protected BaseEntity()
    {
    }

    /// <summary>
    /// Initializes an entity instance with persisted identity and audit values.
    /// </summary>
    /// <param name="id">The unique entity identifier.</param>
    /// <param name="createdAtUtc">The UTC creation timestamp.</param>
    /// <param name="updatedAtUtc">The optional UTC last-updated timestamp.</param>
    protected BaseEntity(Guid id, DateTimeOffset createdAtUtc, DateTimeOffset? updatedAtUtc)
    {
        Id = id;
        CreatedAtUtc = createdAtUtc;
        UpdatedAtUtc = updatedAtUtc;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the immutable unique identifier of the entity.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Gets the immutable UTC timestamp when the entity was created.
    /// </summary>
    public DateTimeOffset CreatedAtUtc { get; init; }

    /// <summary>
    /// Gets the UTC timestamp when the entity was last modified, if any.
    /// </summary>
    public DateTimeOffset? UpdatedAtUtc { get; protected set; }

    #endregion
}
