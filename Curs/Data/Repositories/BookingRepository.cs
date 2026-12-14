using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Curs.Data.Repositories.Interfaces;
using Curs.Models;

namespace Curs.Data.Repositories
{
    public class BookingRepository : IBookingRepository
    {
        private readonly HotelDbContext _context;

        public BookingRepository(HotelDbContext context)
        {
            _context = context;
        }

        public List<Booking> GetAll(int? guestId = null)
        {
            var query = _context.Bookings
                .Include(b => b.Guest)
                .Include(b => b.Room)
                .Include(b => b.Room.RoomType)
                .Include(b => b.ServiceDetails.Select(sd => sd.AddService))
                .AsQueryable();

            if (guestId.HasValue)
                query = query.Where(b => b.GuestId == guestId.Value);

            return query.OrderByDescending(b => b.Id).ToList();
        }

        public Booking GetById(int id)
        {
            return _context.Bookings.FirstOrDefault(b => b.Id == id);
        }

        public Booking GetByIdWithRoom(int id)
        {
            return _context.Bookings
                .Include(b => b.Room)
                .FirstOrDefault(b => b.Id == id);
        }

        public Booking GetByIdWithRoomAndServices(int id)
        {
            return _context.Bookings
                .Include(b => b.Room.RoomType)
                .Include(b => b.ServiceDetails)
                .FirstOrDefault(b => b.Id == id);
        }

        public void Add(Booking booking)
        {
            _context.Bookings.Add(booking);
        }
    }
}
