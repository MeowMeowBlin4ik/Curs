using System.Collections.Generic;
using Curs.Models;

namespace Curs.Data.Repositories.Interfaces
{
    public interface IAdditionalServiceRepository
    {
        List<AddService> GetAll();
        AddService GetById(int id);
        void Add(AddService service);
        void Update(AddService service);
        void Delete(AddService service);
        void AddDetail(ServicesDetails detail);
    }
}
