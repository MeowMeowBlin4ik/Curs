using System.Collections.Generic;
using Curs.Models;

namespace Curs.Data.Repositories.Interfaces
{
    public interface IRoomRepository
    {
        List<Room> GetAll();
        List<RoomType> GetAllRoomTypes();
        Room GetById(int id);
        void Add(Room room);
        void Update(Room room);
        void Delete(Room room);
    }
}
