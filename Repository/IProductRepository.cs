using Repository.DB;

namespace Repository
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAsync();
        Task<Product?> GetByIdAsync(int id);
    }
}