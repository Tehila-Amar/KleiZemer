using Core.Entities;
using Core.IRepository;
using Data.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Data.DataRepository
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAll()
        {
            return await _context.Products.ToListAsync();
        }

        public async Task<Product?> GetById(int id)
        {
            return await _context.Products.FirstOrDefaultAsync(x => x.Id == id);
        }


        public async Task<int> Add(Product product)
        {
            _context.Products.Add(product);
            return await _context.SaveChangesAsync();
        }

        public async Task<int> Update(Product product)
        {
            _context.Products.Update(product);
            return await _context.SaveChangesAsync();
        }
        public async Task<List<Product>> GetByCategoryId(int categoryId)
        {
            return await _context.Products
                                 .Where(p => p.CategoryId == categoryId)
                                 .ToListAsync();
        }

        public async Task<List<Product>> FilterProducts(
        decimal? minPrice = null,
        decimal? maxPrice = null,
        int? productStatusId = null,
        int? manufacturerId = null)
        {
            var query = _context.Products.AsQueryable();

            if (minPrice.HasValue && minPrice!=0 )
                query = query.Where(p => p.Price >= minPrice.Value);

            if (maxPrice.HasValue && maxPrice!=0)
                query = query.Where(p => p.Price <= maxPrice.Value);

            if (productStatusId.HasValue && productStatusId!=0)
                query = query.Where(p => p.ProductStatusId == productStatusId.Value);

            if (manufacturerId.HasValue && manufacturerId != 0)
                query = query.Where(p => p.ManufacturerId == manufacturerId.Value);

            return await query.ToListAsync();
        }

        public async Task<int> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return 0;

            _context.Products.Remove(product);
            return await _context.SaveChangesAsync();
        }
    }
}
