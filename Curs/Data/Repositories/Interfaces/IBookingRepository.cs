using System.Collections.Generic;
using Curs.Models;

namespace Curs.Data.Repositories.Interfaces
{
    public interface IBookingRepository
    {
        List<Booking> GetAll(int? guestId = null);
        Booking GetById(int id);
        Booking GetByIdWithRoom(int id);
        Booking GetByIdWithRoomAndServices(int id);
        void Add(Booking booking);
    }
}
