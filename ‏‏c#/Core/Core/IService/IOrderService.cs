using Core.Dto;
using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.IService
{
    public interface IOrderService
    {
        Task<List<OrderDto>> GetAll();
        Task<OrderDto?> GetById(int id);
        Task<OrderDto> Add(OrderDto order);
        Task<int> Update(OrderDto order);
        Task<int> Delete(int id);
    }
}
