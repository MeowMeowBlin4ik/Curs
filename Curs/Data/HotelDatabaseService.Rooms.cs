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
        public List<Room> GetRooms()
        {
            using (var db = new HotelDbContext())
            {
                IRoomRepository rooms = new RoomRepository(db);
                return rooms.GetAll();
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
                    RoomTypeId = roomTypeId,
                    Status = RoomStatus.Available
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
                if (room.Status == RoomStatus.Occupied)
                    throw new InvalidOperationException("Нельзя удалить занятый номер.");
                if (db.Bookings.Any(b => b.RoomId == id))
                    throw new InvalidOperationException("Нельзя удалить номер, по которому есть бронирования.");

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
