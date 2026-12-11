namespace dotnetbackendsql.Application.SampleItems.Services;

/// <summary>
/// Coordinates sample item use cases using the domain model and repository contract.
/// </summary>
public sealed class SampleItemService : ISampleItemService
{
    private readonly ISampleItemRepository _sampleItemRepository;

    /// <summary>
    /// Initializes a new <see cref="SampleItemService"/> with the required repository dependency.
    /// </summary>
    /// <param name="sampleItemRepository">The repository used to load and persist sample items.</param>
    public SampleItemService(ISampleItemRepository sampleItemRepository)
    {
        _sampleItemRepository = sampleItemRepository ?? throw new ArgumentNullException(nameof(sampleItemRepository));
    }

    #region Public Methods

    /// <inheritdoc />
    public async Task<SampleItemResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var item = await _sampleItemRepository.GetByIdAsync(id, ct).ConfigureAwait(false)
            ?? throw new NotFoundException(SampleItemDomainConstants.SampleItemEntityName, id);

        return SampleItemResponse.From(item);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<SampleItemResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var items = await _sampleItemRepository.GetAllAsync(ct).ConfigureAwait(false);
        return items.Select(SampleItemResponse.From).ToList();
    }

    /// <inheritdoc />
    public async Task<SampleItemResponse> CreateAsync(CreateSampleItemRequest request, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var item = SampleItem.Create(request.Name, request.Description);
        await _sampleItemRepository.AddAsync(item, ct).ConfigureAwait(false);

        return SampleItemResponse.From(item);
    }

    #endregion
}
