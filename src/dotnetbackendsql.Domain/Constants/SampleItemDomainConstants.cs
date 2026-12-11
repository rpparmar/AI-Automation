namespace dotnetbackendsql.Domain.Constants;

/// <summary>
/// Centralizes domain constraints and error message constants for <see cref="SampleItem"/>.
/// </summary>
public static class SampleItemDomainConstants
{
    #region Fields & Constants

    /// <summary>
    /// Maximum permitted character length for a sample item name.
    /// </summary>
    public const int NameMaxLength = 200;

    /// <summary>
    /// Maximum permitted character length for a sample item description.
    /// </summary>
    public const int DescriptionMaxLength = 1000;

    /// <summary>
    /// Canonical entity name used in domain and not-found error messages.
    /// </summary>
    public const string SampleItemEntityName = nameof(SampleItem);

    /// <summary>
    /// Error message thrown when a sample item name is missing or whitespace.
    /// </summary>
    public const string NameRequiredMessage = "Sample item name cannot be empty.";

    /// <summary>
    /// Error message thrown when a sample item name exceeds <see cref="NameMaxLength"/>.
    /// </summary>
    public const string NameTooLongMessage = "Sample item name cannot exceed 200 characters.";

    /// <summary>
    /// Error message thrown when a sample item description exceeds <see cref="DescriptionMaxLength"/>.
    /// </summary>
    public const string DescriptionTooLongMessage = "Sample item description cannot exceed 1000 characters.";

    /// <summary>
    /// Error message format used when a requested entity cannot be located.
    /// </summary>
    public const string EntityNotFoundMessageFormat = "{0} with id '{1}' was not found.";

    #endregion
}
