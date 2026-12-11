namespace dotnetbackendsql.WebApi.Options;

/// <summary>
/// Represents CORS configuration bound from the <c>Cors</c> configuration section.
/// </summary>
public sealed class CorsOptions
{
    #region Fields & Constants

    /// <summary>
    /// Configuration section name for CORS settings.
    /// </summary>
    public const string SectionName = "Cors";

    #endregion

    #region Properties

    /// <summary>
    /// Gets the explicitly permitted cross-origin request origins.
    /// </summary>
    public string[] AllowedOrigins { get; init; } = [];

    #endregion
}
