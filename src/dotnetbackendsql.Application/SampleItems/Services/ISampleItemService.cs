namespace dotnetbackendsql.Application.SampleItems.Services;

/// <summary>
/// Defines application use cases for querying and creating sample items.
/// </summary>
public interface ISampleItemService
{
    #region Contract

    /// <summary>
    /// Retrieves a single sample item by identifier or throws <see cref="NotFoundException"/> if missing.
    /// </summary>
    /// <param name="id">The unique sample item identifier.</param>
    /// <param name="ct">A token to monitor for cancellation requests.</param>
    /// <returns>The matching <see cref="SampleItemResponse"/>.</returns>
    Task<SampleItemResponse> GetByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// Retrieves all sample items.
    /// </summary>
    /// <param name="ct">A token to monitor for cancellation requests.</param>
    /// <returns>A read-only list of <see cref="SampleItemResponse"/> items.</returns>
    Task<IReadOnlyList<SampleItemResponse>> GetAllAsync(CancellationToken ct = default);

    /// <summary>
    /// Creates and persists a new sample item from the supplied request.
    /// </summary>
    /// <param name="request">The creation request payload.</param>
    /// <param name="ct">A token to monitor for cancellation requests.</param>
    /// <returns>The newly created <see cref="SampleItemResponse"/>.</returns>
    Task<SampleItemResponse> CreateAsync(CreateSampleItemRequest request, CancellationToken ct = default);

    #endregion
}
