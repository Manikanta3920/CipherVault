using CipherVault.Interfaces.Repositories;
using CipherVault.Models;
using CipherVault.Utilities;
using System.Text;

namespace CipherVault.Services
{
    public class ExportService : IExportService
    {
        private readonly IPasswordRepository _passwordRepository;
        private readonly EncryptionService _encryptionService;

        public ExportService(IPasswordRepository passwordRepository, EncryptionService encryptionService)
        {
            _passwordRepository = passwordRepository;
            _encryptionService = encryptionService;
        }

        public async Task<byte[] > ExportPasswordAsync(int userId)
        {
            var passwords = await _passwordRepository.GetPasswordsByUserIdAsync(userId);

            StringBuilder csv = new StringBuilder();

            csv.AppendLine("Website,Username,Password,Category,Notes");

            foreach (var password in passwords)
            {
                csv.AppendLine(
                $"{password.Website}," +
                $"{password.Username}," +
                $"{_encryptionService.Decrypt(password.EncryptedPassword)}," +
                $"{password.Category?.CategoryName}," +
                $"{password.Notes}");
            }

            return Encoding.UTF8.GetBytes(csv.ToString());
        }


    }
}
