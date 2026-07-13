//using System.Data.Entity;
using CipherVault.Models;
using Microsoft.EntityFrameworkCore;

namespace CipherVault.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<PasswordEntry> PasswordEntries { get; set; }

        public DbSet<ActivityLog> ActivityLogs { get; set; }
    }
}
