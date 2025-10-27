using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.IRepository
{
    public interface IOrderItemRepository
    {
        Task<List<OrderItem>> GetAll();
        Task<OrderItem?> GetById(int id);
        Task<int> Add(OrderItem orderItem);
        Task<int> Delete(int id);
    }
}
