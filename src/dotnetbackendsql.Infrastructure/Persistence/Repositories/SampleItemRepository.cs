namespace dotnetbackendsql.Infrastructure.Persistence.Repositories;

/// <summary>
/// Hybrid repository using EF Core for writes and Dapper stored procedures for reads.
/// </summary>
public sealed class SampleItemRepository : ISampleItemRepository
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IDbConnectionFactory _connectionFactory;

    /// <summary>
    /// Initializes a new <see cref="SampleItemRepository"/> with EF Core and Dapper dependencies.
    /// </summary>
    /// <param name="dbContext">The EF Core context handling writes.</param>
    /// <param name="connectionFactory">The connection factory handling Dapper reads.</param>
    public SampleItemRepository(
        ApplicationDbContext dbContext,
        IDbConnectionFactory connectionFactory)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    #region Public Methods

    /// <inheritdoc />
    public async Task<SampleItem?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        using var connection = await _connectionFactory.CreateOpenConnectionAsync(ct).ConfigureAwait(false);

        var command = new CommandDefinition(
            SampleItemPersistenceConstants.GetSampleItemByIdProcedure,
            new { Id = id },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct);

        var row = await connection.QuerySingleOrDefaultAsync<SampleItemRow>(command).ConfigureAwait(false);
        return row is null ? null : MapToEntity(row);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<SampleItem>> GetAllAsync(CancellationToken ct = default)
    {
        using var connection = await _connectionFactory.CreateOpenConnectionAsync(ct).ConfigureAwait(false);

        var command = new CommandDefinition(
            SampleItemPersistenceConstants.GetAllSampleItemsProcedure,
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct);

        var rows = await connection.QueryAsync<SampleItemRow>(command).ConfigureAwait(false);
        return rows.Select(MapToEntity).ToList();
    }

    /// <inheritdoc />
    public async Task AddAsync(SampleItem item, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(item);

        await _dbContext.SampleItems.AddAsync(item, ct).ConfigureAwait(false);
        await _dbContext.SaveChangesAsync(ct).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task UpdateAsync(SampleItem item, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(item);

        var existing = await _dbContext.SampleItems.FindAsync([item.Id], ct).ConfigureAwait(false)
            ?? throw new NotFoundException(SampleItemDomainConstants.SampleItemEntityName, item.Id);

        existing.ApplyChanges(item);
        await _dbContext.SaveChangesAsync(ct).ConfigureAwait(false);
    }

    #endregion

    #region Private Helpers

    private static SampleItem MapToEntity(SampleItemRow row) =>
        SampleItem.Rehydrate(
            row.Id,
            row.Name,
            row.Description,
            row.IsActive,
            row.CreatedAtUtc,
            row.UpdatedAtUtc);

    private sealed record SampleItemRow(
        Guid Id,
        string Name,
        string? Description,
        bool IsActive,
        DateTimeOffset CreatedAtUtc,
        DateTimeOffset? UpdatedAtUtc);

    #endregion
}
