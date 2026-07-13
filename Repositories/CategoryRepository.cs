using CipherVault.Models;
using CipherVault.Data;
//using System.Data.Entity;
using Microsoft.EntityFrameworkCore;
using CipherVault.Interfaces.Repositories;

namespace CipherVault.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public CategoryRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> GetCategoryCountAsync()
        {
            return await _dbContext.Categories.CountAsync();
        }
        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            return await _dbContext.Categories.ToListAsync();
        }
        public async Task<Category?> GetCategoryByIdAsync(int id)
        {
            return await _dbContext.Categories.FindAsync(id);
        }

        public Task AddCategoryAsync(Category category)
        {
            return _dbContext.Categories.AddAsync(category).AsTask();
        }

        public Task UpdateCategoryAsync(Category category)
        {
            _dbContext.Categories.Update(category);
            return Task.CompletedTask;
        }

        public Task DeleteCategoryAsync(Category category)
        {
            _dbContext.Categories.Remove(category);
            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _dbContext.SaveChangesAsync();
        }

    }
}
