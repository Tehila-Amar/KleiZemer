using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.IRepository
{
    public interface IManufacturerRepository
    {
        Task<List<Manufacturer>> GetAll();
        Task<Manufacturer> GetById(int id);

    }
}
