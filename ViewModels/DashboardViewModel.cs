using CipherVault.Models;

namespace CipherVault.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalPasswords { get; set; }

        public int TotalCategories { get; set; }

        public int StrongPasswords { get; set; }

        public int WeakPasswords { get; set; }

        public string UserName { get; set; } = string.Empty;

        public List<PasswordEntry> RecentPasswords { get; set; } = new();
    }
}