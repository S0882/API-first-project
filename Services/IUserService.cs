using Entities;
using Repository.DB;

namespace Services
{
    public interface IUserService
    {
        Task<User?> GetByIdAsync(int id);
        Task<User> RegisterAsync(User user);
        Task<User?> LoginAsync(UserLogin loginUser);
        Task<User?> UpdateAsync(int id, User userToUpdate);
    }
}