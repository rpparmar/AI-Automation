namespace dotnetbackendsql.Application.SampleItems.DTOs;

/// <summary>
/// Represents a read-only projection of a <see cref="SampleItem"/> returned by the application layer.
/// </summary>
public sealed record SampleItemResponse
{
    /// <summary>
    /// Gets the unique identifier of the sample item.
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// Gets the display name of the sample item.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the optional description of the sample item.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets a value indicating whether the sample item is active.
    /// </summary>
    public required bool IsActive { get; init; }

    /// <summary>
    /// Gets the UTC timestamp when the sample item was created.
    /// </summary>
    public required DateTimeOffset CreatedAtUtc { get; init; }

    /// <summary>
    /// Gets the UTC timestamp when the sample item was last updated, if any.
    /// </summary>
    public DateTimeOffset? UpdatedAtUtc { get; init; }

    /// <summary>
    /// Maps a <see cref="SampleItem"/> domain entity into a <see cref="SampleItemResponse"/> DTO.
    /// </summary>
    /// <param name="item">The domain entity to map.</param>
    /// <returns>A populated <see cref="SampleItemResponse"/> instance.</returns>
    public static SampleItemResponse From(SampleItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        return new SampleItemResponse
        {
            Id = item.Id,
            Name = item.Name,
            Description = item.Description,
            IsActive = item.IsActive,
            CreatedAtUtc = item.CreatedAtUtc,
            UpdatedAtUtc = item.UpdatedAtUtc
        };
    }
}
