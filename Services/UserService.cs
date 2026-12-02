using Entities;
using Repository;
using Repository.DB;
using System.Text.Json;


namespace Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _userRepository.GetByIdAsync(id);
        }

        public async Task<User> RegisterAsync(User user)
        {
            return await _userRepository.AddAsync(user);
        }

        //The assignment asks to write a log message with ILogger when a user logs in: receive ILogger<UserService> in the constructor and call it here
        public async Task<User?> LoginAsync(UserLogin loginUser)
        {
            return await _userRepository.GetByEmailAsync(loginUser.UserLogEmail);
        }

        public async Task<User?> UpdateAsync(int id, User userToUpdate)
        {
            return await _userRepository.UpdateAsync(id, userToUpdate);
        }
    }
}
