using System;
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
            return GetAll(DateTime.Today, DateTime.Today.AddDays(1));
        }

        public List<Room> GetAll(DateTime checkIn, DateTime checkOut)
        {
            var rooms = _context.Rooms
                .Include(r => r.RoomType)
                .OrderBy(r => r.Number)
                .ToList();

            SetAvailability(rooms, checkIn.Date, checkOut.Date);
            return rooms;
        }

        public List<Room> GetAvailable(DateTime checkIn, DateTime checkOut)
        {
            var rooms = _context.Rooms
                .Include(r => r.RoomType)
                .OrderBy(r => r.Number)
                .ToList();

            SetAvailability(rooms, checkIn.Date, checkOut.Date);
            return rooms.Where(r => r.Status == RoomStatus.Available).ToList();
        }

        private void SetAvailability(List<Room> rooms, DateTime checkIn, DateTime checkOut)
        {
            var roomIds = rooms.Select(r => r.Id).ToList();
            var occupiedIds = _context.Bookings
                .Where(b => roomIds.Contains(b.RoomId)
                    && (b.BookingStatusText == "Reserved" || b.BookingStatusText == "Settled")
                    && b.CheckInDate < checkOut
                    && b.CheckOutDate > checkIn)
                .Select(b => b.RoomId)
                .Distinct()
                .ToList();

            foreach (var room in rooms)
                room.Status = occupiedIds.Contains(room.Id) ? RoomStatus.Occupied : RoomStatus.Available;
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
