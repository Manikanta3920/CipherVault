using CipherVault.Interfaces;
using CipherVault.Interfaces.Repositories;
using CipherVault.Interfaces.Services;
using CipherVault.Models;

namespace CipherVault.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            return await _categoryRepository.GetAllCategoriesAsync();
        }
    }
}