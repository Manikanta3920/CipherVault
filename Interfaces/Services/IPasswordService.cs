using CipherVault.ViewModels;

namespace CipherVault.Interfaces.Services
{
    public interface IPasswordService
    {
        Task<IEnumerable<PasswordViewModel>> GetAllPasswordsAsync();

        Task<PasswordViewModel?> GetPasswordByIdAsync(int id);

        Task AddPasswordAsync(PasswordViewModel model);

        Task UpdatePasswordAsync(PasswordViewModel model);

        Task DeletePasswordAsync(int id);
    }
}