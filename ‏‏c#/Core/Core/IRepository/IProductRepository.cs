using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.IRepository
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAll();
        Task<Product> GetById(int id);
        Task<List<Product>> GetByCategoryId(int categoryId);
        Task<List<Product>> FilterProducts(
        decimal? minPrice = null,
        decimal? maxPrice = null,
        int? productStatusId = null,
        int? manufacturerId = null);
        Task<int> Add(Product product);
        Task<int> Update(Product product);
        Task<int> Delete(int id);
     
    }
}
