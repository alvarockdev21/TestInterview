USE [BicycleStore]
GO

/****** Object:  StoredProcedure [dbo].[usp_InsertBicycle]    Script Date: 6/22/2026 12:24:52 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[usp_InsertBicycle]
    @Id INT,
    @Name NVARCHAR(100),
    @Price DECIMAL,
    @Brand NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Bicycle (Id, Name, Price, Brand)
    VALUES (@Id, @Name, @Price, @Brand);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;
END;
GO


