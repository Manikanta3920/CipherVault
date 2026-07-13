using CipherVault.Data;
using CipherVault.Models;
using Microsoft.EntityFrameworkCore;
using CipherVault.Interfaces.Repositories;
namespace CipherVault.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public UserRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<User? > GetUserByEmailAsync(string email)
        {
            return await _dbContext.
                Users.FirstOrDefaultAsync(x=>x.Email == email);
        }
        public async Task AddUserAsync(User user)
        {
            await _dbContext.Users.AddAsync(user);
        }
        public async Task SaveChangesAsync()
        {
            await _dbContext.SaveChangesAsync();
        }
    }
}
