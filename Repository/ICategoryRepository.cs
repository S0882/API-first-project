using Repository.DB;

namespace Repository
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetAsync();
    }
}