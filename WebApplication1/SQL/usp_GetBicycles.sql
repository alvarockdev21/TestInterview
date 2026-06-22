USE [BicycleStore]
GO

/****** Object:  StoredProcedure [dbo].[usp_GetBicycles]    Script Date: 6/22/2026 12:23:29 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[usp_GetBicycles]
    
AS
BEGIN
    -- SQL statements to be executed
    SELECT * FROM Bicycle 
END;
GO


