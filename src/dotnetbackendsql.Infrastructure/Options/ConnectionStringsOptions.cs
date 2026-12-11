namespace dotnetbackendsql.Infrastructure.Options;

/// <summary>
/// Represents strongly typed database connection string settings bound from configuration.
/// </summary>
public sealed class ConnectionStringsOptions
{
    #region Fields & Constants

    /// <summary>
    /// Configuration section name for connection strings.
    /// </summary>
    public const string SectionName = "ConnectionStrings";

    #endregion

    #region Properties

    /// <summary>
    /// Gets the primary database connection string used by EF Core and Dapper.
    /// </summary>
    public string DefaultConnection { get; init; } = string.Empty;

    #endregion
}
