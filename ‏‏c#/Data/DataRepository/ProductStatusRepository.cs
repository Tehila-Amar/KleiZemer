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
    public class ProductStatusRepository : IProductStatusRepository
    {
        private readonly AppDbContext _context;
        public ProductStatusRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductStatus>> GetAll()
        {
            return await _context.ProductStatuses.ToListAsync();
        }

        public async Task<ProductStatus?> GetById(int id)
        {
            return await _context.ProductStatuses.FirstOrDefaultAsync(p=>p.Id==id);
        }
    }
}
