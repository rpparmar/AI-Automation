namespace dotnetbackendsql.Domain.Entities;

/// <summary>
/// Represents a domain sample item with invariant-enforcing creation and state transitions.
/// </summary>
public sealed class SampleItem : BaseEntity
{
    #region Constructor

    private SampleItem()
    {
        Name = string.Empty;
    }

    private SampleItem(
        Guid id,
        string name,
        string? description,
        bool isActive,
        DateTimeOffset createdAtUtc,
        DateTimeOffset? updatedAtUtc)
        : base(id, createdAtUtc, updatedAtUtc)
    {
        Name = name;
        Description = description;
        IsActive = isActive;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the display name of the sample item.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Gets the optional description of the sample item.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the sample item is currently active.
    /// </summary>
    public bool IsActive { get; private set; }

    #endregion

    #region Public Methods

    /// <summary>
    /// Creates a new active <see cref="SampleItem"/> after validating domain invariants.
    /// </summary>
    /// <param name="name">The required item name.</param>
    /// <param name="description">An optional item description.</param>
    /// <returns>A newly initialized <see cref="SampleItem"/> instance.</returns>
    /// <exception cref="DomainException">Thrown when invariants on name or description are violated.</exception>
    public static SampleItem Create(string name, string? description)
    {
        var normalizedName = ValidateName(name);
        var normalizedDescription = ValidateDescription(description);

        return new SampleItem(
            Guid.NewGuid(),
            normalizedName,
            normalizedDescription,
            isActive: true,
            DateTimeOffset.UtcNow,
            updatedAtUtc: null);
    }

    /// <summary>
    /// Marks this sample item as inactive and records the UTC modification timestamp.
    /// </summary>
    public void Deactivate()
    {
        if (!IsActive)
        {
            return;
        }

        IsActive = false;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    internal static SampleItem Rehydrate(
        Guid id,
        string name,
        string? description,
        bool isActive,
        DateTimeOffset createdAtUtc,
        DateTimeOffset? updatedAtUtc) =>
        new(id, name, description, isActive, createdAtUtc, updatedAtUtc);

    internal void ApplyChanges(SampleItem source)
    {
        ArgumentNullException.ThrowIfNull(source);

        Name = source.Name;
        Description = source.Description;
        IsActive = source.IsActive;
        UpdatedAtUtc = source.UpdatedAtUtc ?? DateTimeOffset.UtcNow;
    }

    #endregion

    #region Private Helpers

    private static string ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException(SampleItemDomainConstants.NameRequiredMessage);
        }

        var trimmed = name.Trim();
        if (trimmed.Length > SampleItemDomainConstants.NameMaxLength)
        {
            throw new DomainException(SampleItemDomainConstants.NameTooLongMessage);
        }

        return trimmed;
    }

    private static string? ValidateDescription(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            return null;
        }

        var trimmed = description.Trim();
        if (trimmed.Length > SampleItemDomainConstants.DescriptionMaxLength)
        {
            throw new DomainException(SampleItemDomainConstants.DescriptionTooLongMessage);
        }

        return trimmed;
    }

    #endregion
}
