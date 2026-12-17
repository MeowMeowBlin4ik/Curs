using System;
using System.Collections.Generic;
using System.Linq;
using Curs.Models;
using Curs.Data.Repositories;
using Curs.Data.Repositories.Interfaces;

namespace Curs.Data
{
    public partial class HotelDatabaseService
    {
        public List<Room> GetRooms(DateTime checkIn, DateTime checkOut)
        {
            if (checkOut.Date <= checkIn.Date)
                throw new ArgumentException("Дата выезда должна быть позже даты заезда.");

            using (var db = new HotelDbContext())
            {
                IRoomRepository rooms = new RoomRepository(db);
                return rooms.GetAll(checkIn.Date, checkOut.Date);
            }
        }

        public List<Room> GetAvailableRooms(DateTime checkIn, DateTime checkOut)
        {
            if (checkOut.Date <= checkIn.Date)
                return new List<Room>();

            using (var db = new HotelDbContext())
            {
                IRoomRepository rooms = new RoomRepository(db);
                return rooms.GetAvailable(checkIn.Date, checkOut.Date);
            }
        }

        public List<RoomType> GetRoomTypes()
        {
            using (var db = new HotelDbContext())
            {
                IRoomRepository rooms = new RoomRepository(db);
                return rooms.GetAllRoomTypes();
            }
        }

        public void CreateRoom(int number, int floor, int roomTypeId)
        {
            ValidateRoom(number, floor, roomTypeId);

            using (var db = new HotelDbContext())
            {
                IRoomRepository rooms = new RoomRepository(db);
                if (!db.RoomTypes.Any(rt => rt.Id == roomTypeId))
                    throw new InvalidOperationException("Выбранный тип номера не найден.");
                if (rooms.GetAll().Any(r => r.Number == number))
                    throw new InvalidOperationException("Номер с таким номером уже существует.");

                rooms.Add(new Room
                {
                    Number = number,
                    Floor = floor,
                    RoomTypeId = roomTypeId
                });
                db.SaveChanges();
            }
        }

        public void UpdateRoom(int id, int number, int floor, int roomTypeId)
        {
            ValidateRoom(number, floor, roomTypeId);

            using (var db = new HotelDbContext())
            {
                IRoomRepository rooms = new RoomRepository(db);
                var room = rooms.GetById(id);
                if (room == null)
                    throw new InvalidOperationException("Номер не найден.");
                if (!db.RoomTypes.Any(rt => rt.Id == roomTypeId))
                    throw new InvalidOperationException("Выбранный тип номера не найден.");
                if (rooms.GetAll().Any(r => r.Id != id && r.Number == number))
                    throw new InvalidOperationException("Номер с таким номером уже существует.");

                rooms.Update(new Room
                {
                    Id = id,
                    Number = number,
                    Floor = floor,
                    RoomTypeId = roomTypeId
                });
                db.SaveChanges();
            }
        }

        public void DeleteRoom(int id)
        {
            using (var db = new HotelDbContext())
            {
                IRoomRepository rooms = new RoomRepository(db);
                var room = rooms.GetById(id);
                if (room == null)
                    throw new InvalidOperationException("Номер не найден.");
                if (db.Bookings.Any(b => b.RoomId == id &&
                    (b.BookingStatusText == "Reserved" || b.BookingStatusText == "Settled") &&
                    b.CheckOutDate > DateTime.Today))
                    throw new InvalidOperationException("Нельзя удалить номер с действующим или будущим бронированием.");

                if (db.Bookings.Any(b => b.RoomId == id))
                    throw new InvalidOperationException("Нельзя удалить номер, по которому сохранена история бронирований.");

                rooms.Delete(room);
                db.SaveChanges();
            }
        }

        private static void ValidateRoom(int number, int floor, int roomTypeId)
        {
            if (number <= 0)
                throw new ArgumentException("Номер комнаты должен быть положительным.");
            if (floor <= 0)
                throw new ArgumentException("Этаж должен быть положительным.");
            if (roomTypeId <= 0)
                throw new ArgumentException("Выберите тип номера.");
        }
    }
}
