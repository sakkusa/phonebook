using Microsoft.EntityFrameworkCore;
using Phonebook.Server.Models;

namespace Phonebook.Server.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Contact> Contacts => Set<Contact>();
    public DbSet<HistoryEntry> History => Set<HistoryEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
        modelBuilder.Entity<Contact>().HasIndex(c => c.UserId);
        modelBuilder.Entity<HistoryEntry>().HasIndex(h => h.UserId);
    }
}