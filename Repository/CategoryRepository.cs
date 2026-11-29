using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Repository.DB;

namespace Repository
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly OnlineStoreDbContext _DbContext;
        public CategoryRepository(OnlineStoreDbContext onlineStoreDbContext)
        {
            this._DbContext = onlineStoreDbContext;
        }

        public async Task<List<Category>> GetAsync()
        {
            return await _DbContext.Categories.ToListAsync();
        }

    }
}
