namespace dotnetbackendsql.UnitTests.SampleItems;

/// <summary>
/// Unit tests covering <see cref="SampleItemService"/>, domain invariants, and request validation.
/// </summary>
public sealed class SampleItemServiceTests
{
    private readonly InMemorySampleItemRepository _repository;
    private readonly SampleItemService _sut;

    /// <summary>
    /// Initializes test dependencies with an isolated in-memory repository.
    /// </summary>
    public SampleItemServiceTests()
    {
        _repository = new InMemorySampleItemRepository();
        _sut = new SampleItemService(_repository);
    }

    #region Public Methods

    /// <summary>
    /// Verifies that creating a valid sample item persists it and returns an active response DTO.
    /// </summary>
    [Fact]
    public async Task CreateAsync_WithValidRequest_PersistsAndReturnsActiveItem()
    {
        var request = new CreateSampleItemRequest
        {
            Name = "  Widget Alpha  ",
            Description = "  Primary test item  "
        };

        var result = await _sut.CreateAsync(request, CancellationToken.None);

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal("Widget Alpha", result.Name);
        Assert.Equal("Primary test item", result.Description);
        Assert.True(result.IsActive);
        Assert.Null(result.UpdatedAtUtc);

        var stored = await _repository.GetByIdAsync(result.Id, CancellationToken.None);
        Assert.NotNull(stored);
        Assert.Equal(result.Name, stored.Name);
    }

    /// <summary>
    /// Verifies that creating a sample item with an empty name throws a <see cref="DomainException"/>.
    /// </summary>
    [Fact]
    public async Task CreateAsync_WithWhitespaceName_ThrowsDomainException()
    {
        var request = new CreateSampleItemRequest
        {
            Name = "   ",
            Description = "Ignored"
        };

        var exception = await Assert.ThrowsAsync<DomainException>(
            () => _sut.CreateAsync(request, CancellationToken.None));

        Assert.Equal(SampleItemDomainConstants.NameRequiredMessage, exception.Message);
    }

    /// <summary>
    /// Verifies that querying an existing sample item by identifier returns the mapped DTO.
    /// </summary>
    [Fact]
    public async Task GetByIdAsync_WhenItemExists_ReturnsSampleItemResponse()
    {
        var existing = SampleItem.Create("Existing Item", "Stored description");
        await _repository.AddAsync(existing, CancellationToken.None);

        var result = await _sut.GetByIdAsync(existing.Id, CancellationToken.None);

        Assert.Equal(existing.Id, result.Id);
        Assert.Equal("Existing Item", result.Name);
        Assert.Equal("Stored description", result.Description);
        Assert.True(result.IsActive);
    }

    /// <summary>
    /// Verifies that querying a non-existent identifier throws <see cref="NotFoundException"/>.
    /// </summary>
    [Fact]
    public async Task GetByIdAsync_WhenItemDoesNotExist_ThrowsNotFoundException()
    {
        var missingId = Guid.NewGuid();

        var exception = await Assert.ThrowsAsync<NotFoundException>(
            () => _sut.GetByIdAsync(missingId, CancellationToken.None));

        Assert.Equal(SampleItemDomainConstants.SampleItemEntityName, exception.EntityName);
        Assert.Equal(missingId, exception.EntityId);
    }

    /// <summary>
    /// Verifies that retrieving all items returns every persisted item mapped to responses.
    /// </summary>
    [Fact]
    public async Task GetAllAsync_WhenItemsExist_ReturnsAllMappedItems()
    {
        var first = SampleItem.Create("Item One", null);
        var second = SampleItem.Create("Item Two", "Second description");
        await _repository.AddAsync(first, CancellationToken.None);
        await _repository.AddAsync(second, CancellationToken.None);

        var results = await _sut.GetAllAsync(CancellationToken.None);

        Assert.Equal(2, results.Count);
        Assert.Contains(results, x => x.Id == first.Id && x.Name == "Item One");
        Assert.Contains(results, x => x.Id == second.Id && x.Name == "Item Two");
    }

    /// <summary>
    /// Verifies that deactivating a sample item marks it inactive and records the modification timestamp.
    /// </summary>
    [Fact]
    public void Deactivate_WhenActive_SetsInactiveAndUpdatedTimestamp()
    {
        var item = SampleItem.Create("Active Item", null);

        item.Deactivate();

        Assert.False(item.IsActive);
        Assert.NotNull(item.UpdatedAtUtc);
    }

    /// <summary>
    /// Verifies that <see cref="CreateSampleItemRequestValidator"/> rejects empty names and over-length values.
    /// </summary>
    [Fact]
    public async Task Validator_WithInvalidFields_ProducesExpectedValidationErrors()
    {
        var validator = new CreateSampleItemRequestValidator();
        var invalidRequest = new CreateSampleItemRequest
        {
            Name = string.Empty,
            Description = new string('x', SampleItemDomainConstants.DescriptionMaxLength + 1)
        };

        var result = await validator.ValidateAsync(invalidRequest, CancellationToken.None);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.ErrorMessage == SampleItemMessages.NameRequired);
        Assert.Contains(result.Errors, e => e.ErrorMessage == SampleItemMessages.DescriptionMaxLength);
    }

    #endregion

    #region Private Helpers

    private sealed class InMemorySampleItemRepository : ISampleItemRepository
    {
        private readonly Dictionary<Guid, SampleItem> _items = [];

        public Task<SampleItem?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            _items.TryGetValue(id, out var item);
            return Task.FromResult(item);
        }

        public Task<IReadOnlyList<SampleItem>> GetAllAsync(CancellationToken ct = default)
        {
            IReadOnlyList<SampleItem> list = _items.Values.ToList();
            return Task.FromResult(list);
        }

        public Task AddAsync(SampleItem item, CancellationToken ct = default)
        {
            _items[item.Id] = item;
            return Task.CompletedTask;
        }

        public Task UpdateAsync(SampleItem item, CancellationToken ct = default)
        {
            if (!_items.ContainsKey(item.Id))
            {
                throw new NotFoundException(SampleItemDomainConstants.SampleItemEntityName, item.Id);
            }

            _items[item.Id] = item;
            return Task.CompletedTask;
        }
    }

    #endregion
}
