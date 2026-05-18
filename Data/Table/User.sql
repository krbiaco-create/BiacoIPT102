CREATE TABLE [dbo].[User]
(
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(100) NOT NULL,
    LastName  NVARCHAR(100) NOT NULL,
    Age       INT NOT NULL,
    Role      NVARCHAR(100) NOT NULL
);
