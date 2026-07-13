using CipherVault.ViewModels;

namespace CipherVault.Interfaces.Services
{
    public interface IDashboardService
    {
        Task<DashboardViewModel> GetDashboardDataAsync();
    }
}
