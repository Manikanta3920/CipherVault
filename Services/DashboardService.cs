using CipherVault.Interfaces.Repositories;
using CipherVault.Interfaces.Services;
using CipherVault.Utilities;
using CipherVault.ViewModels;

namespace CipherVault.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IPasswordRepository _passwordRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly EncryptionService _encryptionService;

        public DashboardService(
            IPasswordRepository passwordRepository,
            ICategoryRepository categoryRepository,
            ICurrentUserService currentUserService,
            EncryptionService encryptionService )
        {
            _passwordRepository = passwordRepository;
            _categoryRepository = categoryRepository;
            _currentUserService = currentUserService;
            _encryptionService = encryptionService;
        }

        public async Task<DashboardViewModel> GetDashboardDataAsync()
        {
            DashboardViewModel model = new DashboardViewModel();

            model.TotalPasswords = await _passwordRepository
                .GetPasswordCountByUserIdAsync(_currentUserService.UserId);

            model.TotalCategories = await _categoryRepository
                .GetCategoryCountAsync();

            model.UserName = _currentUserService.UserName;

            var allPasswords = await _passwordRepository
      .GetPasswordsByUserIdAsync(_currentUserService.UserId);

            model.RecentPasswords = await _passwordRepository
                .GetRecentPasswordsAsync(_currentUserService.UserId);

            foreach (var password in allPasswords)
            {
                string decryptedPassword =
                    _encryptionService.Decrypt(password.EncryptedPassword);

                bool isStrong =
                    decryptedPassword.Length >= 8 &&
                    decryptedPassword.Any(char.IsUpper) &&
                    decryptedPassword.Any(char.IsLower) &&
                    decryptedPassword.Any(char.IsDigit) &&
                    decryptedPassword.Any(ch => !char.IsLetterOrDigit(ch));

                if (isStrong)
                    model.StrongPasswords++;
                else
                    model.WeakPasswords++;
            }

            return model;
        }
    }
}