using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Entities;

namespace Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly OnlineStoreDbContext _dbContext;
        public ProductRepository(OnlineStoreDbContext onlineStoreDbContext)
        {
            this._dbContext = onlineStoreDbContext;
        }

        public async Task<(List<Product> products, int total)> GetAsync(string? description, 
            int? minPrice, int? maxPrice, int[]? categoryIds, int pageNumber, int pageSize)
        {
            var query = _dbContext.Products
                .Where(product =>
                (description == null || product.Description.Contains(description)) &&
               (minPrice == null || product.Price >= minPrice) &&
               (maxPrice == null || product.Price <= maxPrice) &&
               (categoryIds == null || categoryIds.Length == 0 || categoryIds.Contains(product.CategoryId.Value)))
               .OrderBy(product => product.Price)
               .ThenBy(product => product.Id);

            int total = await query.CountAsync();

            List<Product> products = await query
                         .Include(p => p.Category)
                         .Skip((pageNumber - 1) * pageSize)
                         .Take(pageSize)
                         .ToListAsync();

            return (products, total);
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _dbContext.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p=> p.Id == id);
        }
    }
}
