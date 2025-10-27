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
    public class OrderItemRepository:IOrderItemRepository
    {
        private readonly AppDbContext _context;
        public OrderItemRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> Add(OrderItem orderItem)
        {
            _context.OrderItems.Add(orderItem);
            return await _context.SaveChangesAsync();
        }

        public async Task<int> Delete(int id)
        {
            var entity = await _context.OrderItems.FirstAsync(x => x.Id == id);
            if (entity == null)
            {
                return 0;
            }
            _context.OrderItems.Remove(entity);
            return await _context.SaveChangesAsync();

        }

        public async Task<List<OrderItem>> GetAll()
        {
            return await _context.OrderItems.ToListAsync();
        }

        public async Task<OrderItem?> GetById(int id)
        {
            return await _context.OrderItems.Where(x => x.Id == id).FirstOrDefaultAsync();
        }
    }
}
