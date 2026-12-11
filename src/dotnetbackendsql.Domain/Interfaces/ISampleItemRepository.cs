namespace dotnetbackendsql.Domain.Interfaces;

/// <summary>
/// Defines persistence operations for <see cref="SampleItem"/> aggregates independent of storage technology.
/// </summary>
public interface ISampleItemRepository
{
    #region Contract

    /// <summary>
    /// Retrieves a sample item by its unique identifier, or <see langword="null"/> if not found.
    /// </summary>
    /// <param name="id">The unique sample item identifier.</param>
    /// <param name="ct">A token to monitor for cancellation requests.</param>
    /// <returns>The matching <see cref="SampleItem"/> or <see langword="null"/>.</returns>
    Task<SampleItem?> GetByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// Retrieves all persisted sample items as a read-only list.
    /// </summary>
    /// <param name="ct">A token to monitor for cancellation requests.</param>
    /// <returns>A read-only list of all <see cref="SampleItem"/> records.</returns>
    Task<IReadOnlyList<SampleItem>> GetAllAsync(CancellationToken ct = default);

    /// <summary>
    /// Persists a newly created sample item.
    /// </summary>
    /// <param name="item">The sample item to add.</param>
    /// <param name="ct">A token to monitor for cancellation requests.</param>
    Task AddAsync(SampleItem item, CancellationToken ct = default);

    /// <summary>
    /// Persists state changes made to an existing sample item.
    /// </summary>
    /// <param name="item">The sample item carrying updated state.</param>
    /// <param name="ct">A token to monitor for cancellation requests.</param>
    Task UpdateAsync(SampleItem item, CancellationToken ct = default);

    #endregion
}
