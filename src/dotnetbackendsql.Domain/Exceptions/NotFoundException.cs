using System.Globalization;

namespace dotnetbackendsql.Domain.Exceptions;

/// <summary>
/// Represents an error raised when a requested domain entity does not exist.
/// </summary>
public sealed class NotFoundException : DomainException
{
    /// <summary>
    /// Initializes a new <see cref="NotFoundException"/> for the specified entity and identifier.
    /// </summary>
    /// <param name="entityName">The logical name of the missing entity.</param>
    /// <param name="id">The identifier that could not be resolved.</param>
    public NotFoundException(string entityName, Guid id)
        : base(string.Format(CultureInfo.InvariantCulture, SampleItemDomainConstants.EntityNotFoundMessageFormat, entityName, id))
    {
        EntityName = entityName;
        EntityId = id;
    }

    #region Properties

    /// <summary>
    /// Gets the name of the entity that was not found.
    /// </summary>
    public string EntityName { get; }

    /// <summary>
    /// Gets the identifier that could not be found.
    /// </summary>
    public Guid EntityId { get; }

    #endregion
}
