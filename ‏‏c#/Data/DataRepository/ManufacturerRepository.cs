using Core.Entities;
using Core.IRepository;
using Data.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.DataRepository
{
    public class ManufacturerRepository : IManufacturerRepository
    {
        private readonly AppDbContext _context;
        public ManufacturerRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Manufacturer>> GetAll()
        {
            return await _context.Manufacturers.ToListAsync();
        }

        public async Task<Manufacturer?> GetById(int id)
        {
            return await _context.Manufacturers.FirstOrDefaultAsync(m => m.Id == id);
        }

    }
}
