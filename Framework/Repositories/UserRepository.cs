using System.Collections.Generic;
using System.Data;
using Dapper;
using Domain.Models;
using Framework.Data;

namespace Framework.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<User> GetAll()
        {
            using var connection = _context.CreateConnection();
            return connection.Query<User>(
                "GetAllUsers",
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<User> Search(string keyword)
        {
            using var connection = _context.CreateConnection();
            return connection.Query<User>(
                "SearchUser",
                new { Keyword = keyword },
                commandType: CommandType.StoredProcedure);
        }

        public void Add(User user)
        {
            using var connection = _context.CreateConnection();
            connection.Execute(
                "AddUser",
                new
                {
                    user.FirstName,
                    user.LastName,
                    user.Age,
                    user.Role
                },
                commandType: CommandType.StoredProcedure);
        }

        public void Update(User user)
        {
            using var connection = _context.CreateConnection();
            connection.Execute(
                "UpdateUser",
                new
                {
                    user.Id,
                    user.FirstName,
                    user.LastName,
                    user.Age,
                    user.Role
                },
                commandType: CommandType.StoredProcedure);
        }

        public void Delete(int id)
        {
            using var connection = _context.CreateConnection();
            connection.Execute(
                "DeleteUser",
                new { Id = id },
                commandType: CommandType.StoredProcedure);
        }
    }
}
