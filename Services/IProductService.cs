using Entities;

namespace Services
{
    public interface IProductService
    {
        Task<(List<Product> products, int total)> GetAsync(string? description,
           int? minPrice, int? maxPrice, int[]? categoryIds, int pageNumber, int pageSize);
            Task<Product?> GetByIdAsync(int id);
    }
}