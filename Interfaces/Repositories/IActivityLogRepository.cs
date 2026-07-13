using CipherVault.Models;

namespace CipherVault.Interfaces.Repositories
{
    public interface IActivityLogRepository
    {
        Task<IEnumerable<ActivityLog>> GetAllLogsAsync();

        Task AddLogAsync(ActivityLog log);

        Task SaveChangesAsync();
    }
}