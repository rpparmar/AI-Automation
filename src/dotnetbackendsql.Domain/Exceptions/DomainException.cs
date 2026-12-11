namespace dotnetbackendsql.Domain.Exceptions;

/// <summary>
/// Represents a business rule or invariant violation within the domain layer.
/// </summary>
public class DomainException : Exception
{
    /// <summary>
    /// Initializes a new <see cref="DomainException"/> with a descriptive error message.
    /// </summary>
    /// <param name="message">The domain validation or invariant failure message.</param>
    public DomainException(string message)
        : base(message)
    {
    }
}
