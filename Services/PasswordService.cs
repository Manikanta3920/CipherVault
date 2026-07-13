using CipherVault.Interfaces.Repositories;
using CipherVault.Interfaces.Services;
using CipherVault.Models;
using CipherVault.ViewModels;
using CipherVault.Utilities;

namespace CipherVault.Services
{
    public class PasswordService : IPasswordService
    {
        private readonly IPasswordRepository _passwordRepository;
        private readonly EncryptionService _encryptionService;
        private readonly ICurrentUserService _currentUserService;

        public PasswordService(IPasswordRepository passwordRepository, EncryptionService encryptionService, ICurrentUserService currentUserService  )
        {
            _passwordRepository = passwordRepository;
            _encryptionService = encryptionService;
            _currentUserService = currentUserService;
        }

        public async Task<IEnumerable<PasswordViewModel>> GetAllPasswordsAsync()
        {
            var passwords = await _passwordRepository
                .GetPasswordsByUserIdAsync(_currentUserService.UserId);

            return passwords.Select(p => new PasswordViewModel
            {
                EntryId = p.EntryId,
                Website = p.Website,
                Username = p.Username,
                Password = _encryptionService.Decrypt(p.EncryptedPassword),
                Notes = p.Notes,
                CategoryId = p.CategoryId
            });
        }

        public async Task<PasswordViewModel?> GetPasswordByIdAsync(int id)
        {
            var password = await _passwordRepository.GetPasswordByIdAsync(id);

            if (password == null)
                return null;

            return new PasswordViewModel
            {
                EntryId = password.EntryId,
                Website = password.Website,
                Username = password.Username,
                Password = _encryptionService.Decrypt(password.EncryptedPassword),
                Notes = password.Notes,
                CategoryId = password.CategoryId
            };
        }

        public async Task AddPasswordAsync(PasswordViewModel model)
        {
            PasswordEntry entry = new PasswordEntry
            {
                UserId = _currentUserService.UserId, // Temporary
                Website = model.Website,
                Username = model.Username,
                EncryptedPassword = _encryptionService.Encrypt(model.Password),
                Notes = model.Notes,
                CategoryId = model.CategoryId
            };

            await _passwordRepository.AddPasswordAsync(entry);

            await _passwordRepository.SaveChangesAsync();
        }

        public async Task UpdatePasswordAsync(PasswordViewModel model)
        {
            var entry = await _passwordRepository.GetPasswordByIdAsync(model.EntryId);

            if (entry == null)
                return;

            entry.Website = model.Website;
            entry.Username = model.Username;
            entry.EncryptedPassword = _encryptionService.Encrypt(model.Password);
            entry.Notes = model.Notes;
            entry.CategoryId = model.CategoryId;

            await _passwordRepository.UpdatePasswordAsync(entry);

            await _passwordRepository.SaveChangesAsync();
        }

        public async Task DeletePasswordAsync(int id)
        {
            var entry = await _passwordRepository.GetPasswordByIdAsync(id);

            if (entry == null)
                return;

            await _passwordRepository.DeletePasswordAsync(entry);

            await _passwordRepository.SaveChangesAsync();
        }
    }
}