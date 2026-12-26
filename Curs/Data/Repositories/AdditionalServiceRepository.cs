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

        public void Add(AddService service)
        {
            _context.AddServices.Add(service);
        }

        public void Update(AddService service)
        {
            var existing = _context.AddServices.Find(service.Id);
            if (existing == null)
                throw new System.InvalidOperationException("Дополнительная услуга не найдена.");

            existing.Name = service.Name;
            existing.Description = service.Description;
            existing.PricePerDay = service.PricePerDay;
            existing.ServiceType = service.ServiceType;
        }

        public void Delete(AddService service)
        {
            _context.AddServices.Remove(service);
        }

        public void AddDetail(ServicesDetails detail)
        {
            _context.ServiceDetails.Add(detail);
        }
    }
}
