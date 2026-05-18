using System.Collections.Generic;
using Domain.Models;

namespace Framework.Services
{
    public interface IUserService
    {
        IEnumerable<User> GetAll();
        IEnumerable<User> Search(string keyword);
        void Create(User user);
        void Edit(User user);
        void Remove(int id);
    }
}
