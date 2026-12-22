using Entities;

namespace Repository
{
    public interface IProductRepository
    {
        Task<(List<Product> products, int total)> GetAsync(string? description,
            int? minPrice, int? maxPrice, int[]? categoryIds, int pageNumber, int pageSize);
        Task<Product?> GetByIdAsync(int id);
    }
}