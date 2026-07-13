using CipherVault.Data;
using CipherVault.Interfaces.Repositories;
using CipherVault.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace CipherVault.Repositories
{
    public class PasswordRepository : IPasswordRepository
    {
        private readonly ApplicationDbContext _context;

        public PasswordRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> GetPasswordCountByUserIdAsync(int userId)
        {
            return await _context.PasswordEntries.CountAsync(p => p.UserId == userId);
        }

        public async Task<IEnumerable<PasswordEntry>> GetPasswordsByUserIdAsync(int userId)
        {
            return await _context.PasswordEntries
                .Include(p => p.Category)
                .Where(p => p.UserId == userId)
                .ToListAsync();
        }

        public async Task<PasswordEntry?> GetPasswordByIdAsync(int id)
        {
            return await _context.PasswordEntries.FindAsync(id);
        }

        public async Task AddPasswordAsync(PasswordEntry password)
        {
            await _context.PasswordEntries.AddAsync(password);
        }

        public Task UpdatePasswordAsync(PasswordEntry password)
        {
            _context.PasswordEntries.Update(password);
            return Task.CompletedTask;
        }

        public Task DeletePasswordAsync(PasswordEntry password)
        {
            _context.PasswordEntries.Remove(password);
            return Task.CompletedTask;
        }

        public async Task<List<PasswordEntry>> GetRecentPasswordsAsync(int userId)
        {
            return await _context.PasswordEntries
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.EntryId)
                .Take(5)
                .ToListAsync();
        }


        //since it was already there we use that only..

        //public async Task<List<PasswordEntry>> GetPasswordsByUserIdAsync(int userId)
        //{
        //    return await _context.PasswordEntries
        //        .Where(p => p.UserId == userId)
        //        .ToListAsync();
        //}

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}