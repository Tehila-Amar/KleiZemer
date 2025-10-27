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
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _context;
        public OrderRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Order> Add(Order order)
        {
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return order;
        }


        public async Task<int> Delete(int id)
        {
            var entity = await _context.Orders.FirstAsync(x => x.Id == id);
            if(entity == null)
            {
                return 0;
            }
            _context.Orders.Remove(entity);
            return await _context.SaveChangesAsync();
        }

        public async Task<List<Order>> GetAll()
        {
            return await _context.Orders.ToListAsync();
        }

        public async Task<Order?> GetById(int id)
        {
            return await _context.Orders.Where(x => x.Id == id).FirstOrDefaultAsync();
        }

        public async Task<int> Update(Order order)
        {
            var entity = await _context.Orders.FirstOrDefaultAsync(x => x.Id == order.Id);
            if (entity == null)
                return 0;

            _context.Entry(entity).CurrentValues.SetValues(order);
            return await _context.SaveChangesAsync();
            //{
            //    var entity = await _context.Orders.Where(x => x.Id == order.Id).FirstOrDefaultAsync();
            //    _context.Entry(entity).CurrentValues.SetValues(order);
            //    return await _context.SaveChangesAsync();
        }
    }
}
