namespace dotnetbackendsql.Infrastructure.Persistence;

/// <summary>
/// Entity Framework Core database context owning write persistence and schema configuration.
/// </summary>
public sealed class ApplicationDbContext : DbContext, IApplicationDbContext
{
    /// <summary>
    /// Initializes a new instance of <see cref="ApplicationDbContext"/> with the supplied options.
    /// </summary>
    /// <param name="options">The options configuring the database provider and behavior.</param>
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    #region Properties

    /// <summary>
    /// Gets the <see cref="DbSet{TEntity}"/> for <see cref="SampleItem"/> entities.
    /// </summary>
    public DbSet<SampleItem> SampleItems => Set<SampleItem>();

    #endregion

    #region Public Methods

    /// <inheritdoc />
    public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        ApplyAuditTimestamps();
        return await base.SaveChangesAsync(ct).ConfigureAwait(false);
    }

    #endregion

    #region Private Helpers

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

    private void ApplyAuditTimestamps()
    {
        var utcNow = DateTimeOffset.UtcNow;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State is EntityState.Added && entry.Entity.CreatedAtUtc == default)
            {
                entry.Property(e => e.CreatedAtUtc).CurrentValue = utcNow;
            }
            else if (entry.State is EntityState.Modified)
            {
                entry.Property(e => e.UpdatedAtUtc).CurrentValue = utcNow;
            }
        }
    }

    #endregion
}
