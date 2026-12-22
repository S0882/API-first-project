using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository;
using Entities;

namespace Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<(List<Product> products, int total)> GetAsync(string? description, 
            int? minPrice, int? maxPrice, int[]? categoryIds, int pageNumber, int pageSize)
        {
            return await _productRepository.GetAsync(description, minPrice, maxPrice, categoryIds, pageNumber, pageSize);
        }
        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _productRepository.GetByIdAsync(id);
        }
    }
}
