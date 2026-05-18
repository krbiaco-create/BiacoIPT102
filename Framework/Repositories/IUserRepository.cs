using System.Collections.Generic;
using Domain.Models;

namespace Framework.Repositories
{
    public interface IUserRepository
    {
        IEnumerable<User> GetAll();
        IEnumerable<User> Search(string keyword);
        void Add(User user);
        void Update(User user);
        void Delete(int id);
    }
}
