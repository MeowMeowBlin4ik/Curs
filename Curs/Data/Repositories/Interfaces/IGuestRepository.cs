using System.Collections.Generic;
using Curs.Models;

namespace Curs.Data.Repositories.Interfaces
{
    public interface IGuestRepository
    {
        Guest GetByUserId(int userId);
        List<Guest> GetAll();
        List<Guest> GetLinkedGuests();
        List<Guest> GetUnlinkedGuests();
        void Add(Guest guest);
    }
}
