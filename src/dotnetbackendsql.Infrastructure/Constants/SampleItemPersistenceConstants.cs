namespace dotnetbackendsql.Infrastructure.Constants;

/// <summary>
/// Centralizes database schema, stored procedure, and configuration key constants for sample item persistence.
/// </summary>
public static class SampleItemPersistenceConstants
{
    #region Fields & Constants

    /// <summary>
    /// Configuration connection string key name.
    /// </summary>
    public const string DefaultConnectionName = "DefaultConnection";

    /// <summary>
    /// Default SQL Server schema name.
    /// </summary>
    public const string SchemaName = "dbo";

    /// <summary>
    /// SQL Server table name for <see cref="SampleItem"/> records.
    /// </summary>
    public const string TableName = "SampleItems";

    /// <summary>
    /// Column name for the entity primary key.
    /// </summary>
    public const string IdColumn = "Id";

    /// <summary>
    /// Column name for the sample item name.
    /// </summary>
    public const string NameColumn = "Name";

    /// <summary>
    /// Column name for the sample item description.
    /// </summary>
    public const string DescriptionColumn = "Description";

    /// <summary>
    /// Column name for the active state flag.
    /// </summary>
    public const string IsActiveColumn = "IsActive";

    /// <summary>
    /// Column name for the UTC creation timestamp.
    /// </summary>
    public const string CreatedAtUtcColumn = "CreatedAtUtc";

    /// <summary>
    /// Column name for the UTC modification timestamp.
    /// </summary>
    public const string UpdatedAtUtcColumn = "UpdatedAtUtc";

    /// <summary>
    /// Stored procedure invoked by Dapper to fetch a single sample item by identifier.
    /// </summary>
    public const string GetSampleItemByIdProcedure = "dbo.sp_GetSampleItemById";

    /// <summary>
    /// Stored procedure invoked by Dapper to fetch all sample items.
    /// </summary>
    public const string GetAllSampleItemsProcedure = "dbo.sp_GetAllSampleItems";

    /// <summary>
    /// Exception message raised when the default SQL Server connection string is missing.
    /// </summary>
    public const string MissingConnectionStringMessage = "Connection string 'DefaultConnection' is not configured.";

    #endregion
}
