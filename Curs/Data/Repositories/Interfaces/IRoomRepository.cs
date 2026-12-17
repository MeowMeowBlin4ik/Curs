using System;
using System.Collections.Generic;
using Curs.Models;

namespace Curs.Data.Repositories.Interfaces
{
    public interface IRoomRepository
    {
        List<Room> GetAll();
        List<Room> GetAll(DateTime checkIn, DateTime checkOut);
        List<Room> GetAvailable(DateTime checkIn, DateTime checkOut);
        List<RoomType> GetAllRoomTypes();
        Room GetById(int id);
        void Add(Room room);
        void Update(Room room);
        void Delete(Room room);
    }
}
