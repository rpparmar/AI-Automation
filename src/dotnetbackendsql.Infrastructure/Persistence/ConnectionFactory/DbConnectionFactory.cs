namespace dotnetbackendsql.Infrastructure.Persistence.ConnectionFactory;

/// <summary>
/// Creates and opens SQL Server connections for Dapper read operations.
/// </summary>
public sealed class DbConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    /// <summary>
    /// Initializes a new <see cref="DbConnectionFactory"/> using configured connection string options.
    /// </summary>
    /// <param name="options">The bound connection string options.</param>
    public DbConnectionFactory(IOptions<ConnectionStringsOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var connectionString = options.Value.DefaultConnection;
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(SampleItemPersistenceConstants.MissingConnectionStringMessage);
        }

        _connectionString = connectionString;
    }

    #region Public Methods

    /// <inheritdoc />
    public async Task<IDbConnection> CreateOpenConnectionAsync(CancellationToken ct = default)
    {
        var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(ct).ConfigureAwait(false);
        return connection;
    }

    #endregion
}
