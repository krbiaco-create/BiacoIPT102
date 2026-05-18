using System;
using System.Collections.Generic;
using Domain.Models;
using Framework.Repositories;

namespace Framework.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;

        public UserService(IUserRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<User> GetAll()
            => _repository.GetAll();

        public IEnumerable<User> Search(string keyword)
            => _repository.Search(keyword);

        public void Create(User user)
        {
            if (string.IsNullOrWhiteSpace(user.FirstName))
                throw new Exception("First name is required.");
            if (string.IsNullOrWhiteSpace(user.LastName))
                throw new Exception("Last name is required.");

            _repository.Add(user);
        }

        public void Edit(User user)
            => _repository.Update(user);

        public void Remove(int id)
            => _repository.Delete(id);
    }
}
