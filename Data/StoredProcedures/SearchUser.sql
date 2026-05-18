CREATE PROCEDURE [dbo].[SearchUser]
    @Keyword NVARCHAR(100)
AS
BEGIN
    SELECT * FROM [User]
    WHERE FirstName LIKE '%' + @Keyword + '%'
       OR LastName  LIKE '%' + @Keyword + '%'
       OR Role      LIKE '%' + @Keyword + '%'
    ORDER BY Id DESC;
END
