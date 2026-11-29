using Repository.DB;

namespace Services
{
    public interface ICategoryService
    {
        Task<List<Category>> GetAsync();
    }
}