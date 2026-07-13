using CipherVault.ViewModels;

namespace CipherVault.Interfaces.Services
{
    public interface IAuthenticationService
    {
        Task<bool> RegisterAsync(RegisterViewModel viewModel);

        Task<bool> LoginAsync(LoginViewModel viewModel);

        Task LogoutAsync();
    }
}
