using System.Collections.Generic;
using System.Linq;
using Curs.Data.Repositories.Interfaces;
using Curs.Models;

namespace Curs.Data.Repositories
{
    public class AdditionalServiceRepository : IAdditionalServiceRepository
    {
        private readonly HotelDbContext _context;

        public AdditionalServiceRepository(HotelDbContext context)
        {
            _context = context;
        }

        public List<AddService> GetAll()
        {
            return _context.AddServices.OrderBy(s => s.Id).ToList();
        }

        public AddService GetById(int id)
        {
            return _context.AddServices.Find(id);
        }

        public void AddDetail(ServicesDetails detail)
        {
            _context.ServiceDetails.Add(detail);
        }
    }
}
