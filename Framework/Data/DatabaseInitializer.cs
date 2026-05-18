using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Framework.Data
{
    public class DatabaseInitializer
    {
        private readonly string _connectionString;
        private readonly string _dbName;

        public DatabaseInitializer(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
            var builder = new SqlConnectionStringBuilder(_connectionString);
            _dbName = builder.InitialCatalog;
        }

        public void Initialize()
        {
            EnsureDatabaseExists();
            EnsureTableExists();
            EnsureStoredProceduresExist();
        }

        private void EnsureDatabaseExists()
        {
            var builder = new SqlConnectionStringBuilder(_connectionString)
            {
                InitialCatalog = "master"
            };
            using var conn = new SqlConnection(builder.ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = $@"
                IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = '{_dbName}')
                BEGIN
                    CREATE DATABASE [{_dbName}]
                END";
            cmd.ExecuteNonQuery();
        }

        private void EnsureTableExists()
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = conn.CreateCommand();

            // If table exists with old schema (has Name column), drop and recreate
            cmd.CommandText = @"
                IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA='dbo' AND TABLE_NAME='User')
                AND EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='User' AND COLUMN_NAME='Name')
                BEGIN
                    DROP TABLE [dbo].[User]
                END";
            cmd.ExecuteNonQuery();

            // Create table fresh if not exists
            cmd.CommandText = @"
                IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA='dbo' AND TABLE_NAME='User')
                BEGIN
                    CREATE TABLE [dbo].[User]
                    (
                        Id        INT IDENTITY(1,1) PRIMARY KEY,
                        FirstName NVARCHAR(100) NOT NULL,
                        LastName  NVARCHAR(100) NOT NULL,
                        Age       INT NOT NULL,
                        Role      NVARCHAR(100) NOT NULL
                    )
                END";
            cmd.ExecuteNonQuery();

            // Add any missing columns for forward compatibility
            var columns = new[]
            {
                ("FirstName", "NVARCHAR(100) NOT NULL DEFAULT ''"),
                ("LastName",  "NVARCHAR(100) NOT NULL DEFAULT ''"),
                ("Age",       "INT NOT NULL DEFAULT 0"),
                ("Role",      "NVARCHAR(100) NOT NULL DEFAULT ''"),
            };
            foreach (var (col, def) in columns)
            {
                cmd.CommandText = $@"
                    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='User' AND COLUMN_NAME='{col}')
                    BEGIN ALTER TABLE [dbo].[User] ADD [{col}] {def} END";
                cmd.ExecuteNonQuery();
            }
        }

        private void EnsureStoredProceduresExist()
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            foreach (var (name, sql) in GetStoredProcedures())
            {
                var cmd = conn.CreateCommand();
                cmd.CommandText = $@"
                    IF EXISTS (SELECT 1 FROM sys.objects WHERE type='P' AND name='{name}')
                        DROP PROCEDURE [dbo].[{name}]";
                cmd.ExecuteNonQuery();
                cmd.CommandText = sql;
                cmd.ExecuteNonQuery();
            }
        }

        private static IEnumerable<(string Name, string Sql)> GetStoredProcedures()
        {
            yield return ("GetAllUsers", @"
                CREATE PROCEDURE [dbo].[GetAllUsers]
                AS BEGIN
                    SELECT * FROM [User] ORDER BY Id DESC
                END");

            yield return ("AddUser", @"
                CREATE PROCEDURE [dbo].[AddUser]
                    @FirstName NVARCHAR(100),
                    @LastName  NVARCHAR(100),
                    @Age       INT,
                    @Role      NVARCHAR(100)
                AS BEGIN
                    INSERT INTO [User] (FirstName, LastName, Age, Role)
                    VALUES (@FirstName, @LastName, @Age, @Role)
                END");

            yield return ("UpdateUser", @"
                CREATE PROCEDURE [dbo].[UpdateUser]
                    @Id        INT,
                    @FirstName NVARCHAR(100),
                    @LastName  NVARCHAR(100),
                    @Age       INT,
                    @Role      NVARCHAR(100)
                AS BEGIN
                    UPDATE [User]
                    SET FirstName = @FirstName,
                        LastName  = @LastName,
                        Age       = @Age,
                        Role      = @Role
                    WHERE Id = @Id
                END");

            yield return ("DeleteUser", @"
                CREATE PROCEDURE [dbo].[DeleteUser]
                    @Id INT
                AS BEGIN
                    DELETE FROM [User] WHERE Id = @Id
                END");

            yield return ("SearchUser", @"
                CREATE PROCEDURE [dbo].[SearchUser]
                    @Keyword NVARCHAR(100)
                AS BEGIN
                    SELECT * FROM [User]
                    WHERE FirstName LIKE '%' + @Keyword + '%'
                       OR LastName  LIKE '%' + @Keyword + '%'
                       OR Role      LIKE '%' + @Keyword + '%'
                    ORDER BY Id DESC
                END");
        }
    }
}
