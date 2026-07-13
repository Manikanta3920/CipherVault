using CipherVault.Models;

namespace CipherVault.Interfaces.Repositories
{
    public interface IPasswordRepository
    {
        Task<int> GetPasswordCountByUserIdAsync(int userId);
        Task<IEnumerable<PasswordEntry>> GetPasswordsByUserIdAsync(int userId);

        Task<PasswordEntry?> GetPasswordByIdAsync(int id);

        Task AddPasswordAsync(PasswordEntry password);

        Task UpdatePasswordAsync(PasswordEntry password);

        Task DeletePasswordAsync(PasswordEntry password);

        Task<List<PasswordEntry>> GetRecentPasswordsAsync(int userId);

        //Task<List<PasswordEntry>> GetPasswordsByUserIdAsync(int userId);

        Task SaveChangesAsync();
    }
}