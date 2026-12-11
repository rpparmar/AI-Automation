namespace dotnetbackendsql.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configures the EF Core relational schema mapping for <see cref="SampleItem"/>.
/// </summary>
public sealed class SampleItemConfiguration : IEntityTypeConfiguration<SampleItem>
{
    #region Public Methods

    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<SampleItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable(SampleItemPersistenceConstants.TableName, SampleItemPersistenceConstants.SchemaName);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName(SampleItemPersistenceConstants.IdColumn)
            .ValueGeneratedNever();

        builder.Property(x => x.Name)
            .HasColumnName(SampleItemPersistenceConstants.NameColumn)
            .HasMaxLength(SampleItemDomainConstants.NameMaxLength)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasColumnName(SampleItemPersistenceConstants.DescriptionColumn)
            .HasMaxLength(SampleItemDomainConstants.DescriptionMaxLength);

        builder.Property(x => x.IsActive)
            .HasColumnName(SampleItemPersistenceConstants.IsActiveColumn)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .HasColumnName(SampleItemPersistenceConstants.CreatedAtUtcColumn)
            .IsRequired();

        builder.Property(x => x.UpdatedAtUtc)
            .HasColumnName(SampleItemPersistenceConstants.UpdatedAtUtcColumn);
    }

    #endregion
}
