using System.Collections.Generic;
using Curs.Models;

namespace Curs.Data.Repositories.Interfaces
{
    public interface IUserRepository
    {
        User GetByCredentials(string login, string password);
        bool LoginExists(string login);
        List<User> GetAll();
        void Add(User user);
    }
}
