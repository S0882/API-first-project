using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Repository.DB;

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
            return await _DbContext.FindAsync<Order>(id);
        }

        public async Task<Order?> AddAsync(Order order)
        {
            await _DbContext.Orders.AddAsync(order);
            await _DbContext.SaveChangesAsync();
            return order;
        }
    }
}
