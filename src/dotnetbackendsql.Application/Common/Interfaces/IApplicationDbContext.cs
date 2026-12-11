namespace dotnetbackendsql.Application.Common.Interfaces;

/// <summary>
/// Exposes unit-of-work persistence confirmation without coupling the application layer to EF Core.
/// </summary>
public interface IApplicationDbContext
{
    #region Contract

    /// <summary>
    /// Persists all pending changes to the underlying database.
    /// </summary>
    /// <param name="ct">A token to monitor for cancellation requests.</param>
    /// <returns>The number of state entries written to the database.</returns>
    Task<int> SaveChangesAsync(CancellationToken ct = default);

    #endregion
}
