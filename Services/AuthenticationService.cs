using CipherVault.Interfaces.Repositories;
using CipherVault.Interfaces.Services;
using CipherVault.Models;
using CipherVault.Utilities;
using CipherVault.ViewModels;

namespace CipherVault.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IUserRepository _userRepository;
        private readonly PasswordHasher _passwordHasher;

        public AuthenticationService(
            IUserRepository userRepository,
            PasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<bool> RegisterAsync(RegisterViewModel model)
        {
            var existingUser =
                await _userRepository.GetUserByEmailAsync(model.Email);

            if (existingUser != null)
                return false;

            User user = new User
            {
                FullName = model.FullName,
                Email = model.Email,
                PasswordHash = _passwordHasher.HashPassword(model.Password)
            };

            await _userRepository.AddUserAsync(user);

            await _userRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> LoginAsync(LoginViewModel model)
        {
            var user =
                await _userRepository.GetUserByEmailAsync(model.Email);

            if (user == null)
                return false;

            return _passwordHasher.VerifyPassword(
                user.PasswordHash,
                model.Password);
        }

        public Task LogoutAsync()
        {
            return Task.CompletedTask;
        }
    }
}