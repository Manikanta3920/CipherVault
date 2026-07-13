using CipherVault.Models;

namespace CipherVault.Interfaces.Repositories
{
    public interface ICategoryRepository
    {
        Task<int> GetCategoryCountAsync();
        Task<IEnumerable<Category>> GetAllCategoriesAsync();

        Task<Category ?> GetCategoryByIdAsync(int id);

        Task AddCategoryAsync(Category category);
        
        Task UpdateCategoryAsync(Category category);

        Task DeleteCategoryAsync(Category category);

        Task SaveChangesAsync();

    }
}
