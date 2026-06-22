CREATE PROCEDURE dbo.usp_DeleteBicycle
	@Id INT
AS
BEGIN
	SET NOCOUNT ON;

	DELETE FROM dbo.Bicycle
	WHERE Id = @Id;

	-- Return number of rows deleted
	SELECT @@ROWCOUNT AS RowsAffected;
END;
