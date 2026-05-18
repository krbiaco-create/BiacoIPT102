CREATE PROCEDURE [dbo].[UpdateUser]
    @Id        INT,
    @FirstName NVARCHAR(100),
    @LastName  NVARCHAR(100),
    @Age       INT,
    @Role      NVARCHAR(100)
AS
BEGIN
    UPDATE [User]
    SET FirstName = @FirstName,
        LastName  = @LastName,
        Age       = @Age,
        Role      = @Role
    WHERE Id = @Id;
END
