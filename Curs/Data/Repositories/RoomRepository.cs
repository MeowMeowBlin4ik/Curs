using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Curs.Data.Repositories.Interfaces;
using Curs.Models;

namespace Curs.Data.Repositories
{
    public class RoomRepository : IRoomRepository
    {
        private readonly HotelDbContext _context;

        public RoomRepository(HotelDbContext context)
        {
            _context = context;
        }

        public List<Room> GetAll()
        {
            return _context.Rooms
                .Include(r => r.RoomType)
                .OrderBy(r => r.Number)
                .ToList();
        }

        public List<RoomType> GetAllRoomTypes()
        {
            return _context.RoomTypes.OrderBy(rt => rt.Id).ToList();
        }

        public Room GetById(int id)
        {
            return _context.Rooms
                .Include(r => r.RoomType)
                .FirstOrDefault(r => r.Id == id);
        }

        public void Add(Room room)
        {
            _context.Rooms.Add(room);
        }

        public void Update(Room room)
        {
            var existing = _context.Rooms.Find(room.Id);
            if (existing == null)
                return;

            existing.Number = room.Number;
            existing.Floor = room.Floor;
            existing.RoomTypeId = room.RoomTypeId;
        }

        public void Delete(Room room)
        {
            var existing = _context.Rooms.Find(room.Id);
            if (existing != null)
                _context.Rooms.Remove(existing);
        }
    }
}
