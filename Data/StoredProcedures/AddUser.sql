CREATE PROCEDURE [dbo].[AddUser]
    @FirstName NVARCHAR(100),
    @LastName  NVARCHAR(100),
    @Age       INT,
    @Role      NVARCHAR(100)
AS
BEGIN
    INSERT INTO [User] (FirstName, LastName, Age, Role)
    VALUES (@FirstName, @LastName, @Age, @Role);
END
