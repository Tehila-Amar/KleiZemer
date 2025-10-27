using Core.Dto;
using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.IService
{
    public interface IProductService
    {
        Task<List<ProductDto>> GetAll();
        Task<ProductDto> GetById(int id);
        Task<List<ProductDto>> GetByCategoryId(int categoryId);
        Task<List<ProductDto>> FilterProducts(
          decimal? minPrice = null,
          decimal? maxPrice = null,
          int? productStatusId = null,
          int? manufacturerId = null);
        Task<int> Add(ProductDto product);
        Task<int> Update(ProductDto product);
        Task<int> Delete(int id);
    }
}
