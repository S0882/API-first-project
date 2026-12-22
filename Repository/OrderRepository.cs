using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Entities;

namespace Repository
{
    public class OrderRepository : IOrderRepository
    {
        private readonly OnlineStoreDbContext _DbContext;
        public OrderRepository(OnlineStoreDbContext onlineStoreDbContext)
        {
            this._DbContext = onlineStoreDbContext;
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            return await _DbContext.Orders
                .AsNoTracking()
                .Include(o=>o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                        .ThenInclude(p => p.Category)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<Order?> AddAsync(Order order)
        {
             _DbContext.Orders.Add(order);
            await _DbContext.SaveChangesAsync();
            return await GetByIdAsync(order.Id);
        }
    }
}
