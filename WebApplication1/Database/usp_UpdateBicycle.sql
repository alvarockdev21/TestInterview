CREATE PROCEDURE dbo.usp_UpdateBicycle
	@Id INT,
	@Name NVARCHAR(200),
	@Price DECIMAL(18,2),
	@Brand NVARCHAR(200)
AS
BEGIN
	SET NOCOUNT ON;

	UPDATE dbo.Bicycle
	SET
		Name = @Name,
		Price = @Price,
		Brand = @Brand
	WHERE Id = @Id;

	-- Return number of rows affected
	SELECT @@ROWCOUNT AS RowsAffected;
END;
