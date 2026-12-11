namespace dotnetbackendsql.Application.SampleItems.DTOs;

/// <summary>
/// Represents the input payload required to create a new sample item.
/// </summary>
public sealed record CreateSampleItemRequest
{
    /// <summary>
    /// Gets the name of the sample item to create.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Gets an optional description for the sample item.
    /// </summary>
    public string? Description { get; init; }
}
