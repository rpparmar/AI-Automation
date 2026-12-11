CREATE OR ALTER PROCEDURE dbo.sp_GetSampleItemById
    @Id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id,
        Name,
        Description,
        IsActive,
        CreatedAtUtc,
        UpdatedAtUtc
    FROM dbo.SampleItems
    WHERE Id = @Id;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetAllSampleItems
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id,
        Name,
        Description,
        IsActive,
        CreatedAtUtc,
        UpdatedAtUtc
    FROM dbo.SampleItems
    ORDER BY CreatedAtUtc DESC;
END;
GO
