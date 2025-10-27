using Core.Dto;
using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.IService
{
    public interface IOrderItemService
    {
        Task<List<OrderItemDto>> GetAll();
        Task<OrderItemDto?> GetById(int id);
        Task<int> Add(OrderItemDto orderItem);
        Task<int> Delete(int id);
    }
}
