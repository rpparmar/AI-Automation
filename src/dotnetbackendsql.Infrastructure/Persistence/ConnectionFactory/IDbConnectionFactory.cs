namespace dotnetbackendsql.Infrastructure.Persistence.ConnectionFactory;

/// <summary>
/// Abstracts creation of open database connections for Dapper read queries.
/// </summary>
public interface IDbConnectionFactory
{
    #region Contract

    /// <summary>
    /// Creates and returns an open database connection.
    /// </summary>
    /// <param name="ct">A token to monitor for cancellation requests.</param>
    /// <returns>An open <see cref="IDbConnection"/> ready for query execution.</returns>
    Task<IDbConnection> CreateOpenConnectionAsync(CancellationToken ct = default);

    #endregion
}
