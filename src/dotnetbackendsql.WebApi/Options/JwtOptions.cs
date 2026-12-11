namespace dotnetbackendsql.WebApi.Options;

/// <summary>
/// Represents JWT authentication configuration bound from the <c>Jwt</c> configuration section.
/// </summary>
public sealed class JwtOptions
{
    #region Fields & Constants

    /// <summary>
    /// Configuration section name for JWT settings.
    /// </summary>
    public const string SectionName = "Jwt";

    #endregion

    #region Properties

    /// <summary>
    /// Gets the symmetric signing key used to validate JWT signatures.
    /// </summary>
    public string Key { get; init; } = string.Empty;

    /// <summary>
    /// Gets the expected token issuer.
    /// </summary>
    public string Issuer { get; init; } = string.Empty;

    /// <summary>
    /// Gets the expected token audience.
    /// </summary>
    public string Audience { get; init; } = string.Empty;

    /// <summary>
    /// Gets the token lifetime in minutes.
    /// </summary>
    public int ExpiresInMinutes { get; init; } = 60;

    /// <summary>
    /// Gets the cookie name checked for an access token before falling back to the Authorization header.
    /// </summary>
    public string AccessTokenCookieName { get; init; } = "access_token";

    #endregion
}
