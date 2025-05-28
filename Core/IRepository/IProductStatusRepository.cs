using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.IRepository
{
    public interface IProductStatusRepository
    {
        Task<List<ProductStatus>> GetAll();
        Task<ProductStatus> GetById(int id);
        //Task<ProductStatus> Add(ProductStatus productStatus);
        //int Delete(int id);
    }
}
