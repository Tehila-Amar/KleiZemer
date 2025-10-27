using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.IRepository
{ 
    public interface IOrderRepository
    {
        Task<List<Order>> GetAll();
        Task<Order?> GetById(int id);
        Task<Order> Add(Order order);
        Task<int> Update(Order order);
        Task<int> Delete(int id);
    }
}
