using System.Collections.Generic;
using System.Linq;
using Curs.Data.Repositories.Interfaces;
using Curs.Models;

namespace Curs.Data.Repositories
{
    public class GuestRepository : IGuestRepository
    {
        private readonly HotelDbContext _context;

        public GuestRepository(HotelDbContext context)
        {
            _context = context;
        }

        public Guest GetByUserId(int userId)
        {
            return _context.Guests.FirstOrDefault(g => g.UserId == userId);
        }

        public List<Guest> GetAll()
        {
            return _context.Guests.ToList();
        }

        public List<Guest> GetLinkedGuests()
        {
            return _context.Guests.Where(g => g.UserId != null).ToList();
        }

        public List<Guest> GetUnlinkedGuests()
        {
            return _context.Guests.Where(g => g.UserId == null).ToList();
        }

        public void Add(Guest guest)
        {
            _context.Guests.Add(guest);
        }
    }
}
