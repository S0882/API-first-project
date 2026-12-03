using System.Text.Json;
using Entities;
using Repository.DB;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System;
//This using isn't used in this file: you can remove it
using Microsoft.VisualBasic;

namespace Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly OnlineStoreDbContext _DbContext;
        public UserRepository(OnlineStoreDbContext onlineStoreDbContext)
        {
            this._DbContext = onlineStoreDbContext;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _DbContext.Users.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<User> AddAsync(User user)
        {
            await _DbContext.Users.AddAsync(user);
            await _DbContext.SaveChangesAsync();
            return user;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _DbContext.Users.FirstOrDefaultAsync(x => x.Email == email);
        }

        public async Task<User?> UpdateAsync(int id, User userToUpdate)
        {
           var existingUser = await _DbContext.Users.FindAsync(id);
            if (existingUser == null)
            {
                return null;
            }
            userToUpdate.Id = id;
            _DbContext.Entry(existingUser).CurrentValues.SetValues(userToUpdate);
            await _DbContext.SaveChangesAsync();
            return existingUser;
        }
    }
}
