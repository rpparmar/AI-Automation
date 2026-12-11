namespace dotnetbackendsql.Application.Constants;

/// <summary>
/// Centralizes validation and application-level message constants for sample items.
/// </summary>
public static class SampleItemMessages
{
    #region Fields & Constants

    /// <summary>
    /// Validation message when the request name is missing or empty.
    /// </summary>
    public const string NameRequired = "Name is required.";

    /// <summary>
    /// Validation message when the request name exceeds the maximum length.
    /// </summary>
    public const string NameMaxLength = "Name must not exceed 200 characters.";

    /// <summary>
    /// Validation message when the request description exceeds the maximum length.
    /// </summary>
    public const string DescriptionMaxLength = "Description must not exceed 1000 characters.";

    #endregion
}
