using System.Collections.Generic;
using System.Linq;
using Curs.Data.Repositories.Interfaces;
using Curs.Models;

namespace Curs.Data.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly HotelDbContext _context;

        public UserRepository(HotelDbContext context)
        {
            _context = context;
        }

        public User GetByCredentials(string login, string password)
        {
            return _context.Users.FirstOrDefault(u => u.Login == login && u.Password == password);
        }

        public bool LoginExists(string login)
        {
            return _context.Users.Any(u => u.Login == login);
        }

        public List<User> GetAll()
        {
            return _context.Users.ToList();
        }

        public void Add(User user)
        {
            _context.Users.Add(user);
        }
    }
}
