using CipherVault.Data;
using CipherVault.Interfaces.Repositories;
using CipherVault.Models;
using Microsoft.EntityFrameworkCore;

namespace CipherVault.Repositories
{
    public class ActivityLogRepository : IActivityLogRepository
    {
        private readonly ApplicationDbContext _context;

        public ActivityLogRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ActivityLog>> GetAllLogsAsync()
        {
            return await _context.ActivityLogs
                                 .Include(a => a.User)
                                 .ToListAsync();
        }

        public async Task AddLogAsync(ActivityLog log)
        {
            await _context.ActivityLogs.AddAsync(log);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}