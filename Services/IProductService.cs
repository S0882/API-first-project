using Repository.DB;

namespace Services
{
    public interface IProductService
    {
        Task<List<Product>> GetAsync();
        Task<Product?> GetByIdAsync(int id);
    }
}