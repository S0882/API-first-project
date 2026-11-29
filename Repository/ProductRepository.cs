using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Repository.DB;

namespace Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly OnlineStoreDbContext _DbContext;
        public ProductRepository(OnlineStoreDbContext onlineStoreDbContext)
        {
            this._DbContext = onlineStoreDbContext;
        }

        public async Task<List<Product>> GetAsync()
        {
            return await _DbContext.Products.ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _DbContext.FindAsync<Product>(id);
        }
    }
}
