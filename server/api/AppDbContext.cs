using lab4_5.Server.api.Models;
using Microsoft.EntityFrameworkCore;

namespace lab4_5.Server.api;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Account>(e => e.HasIndex(a => a.CardNumber).IsUnique());
        b.Entity<Session>(e => e.HasIndex(s => s.Token).IsUnique());
    }
}
