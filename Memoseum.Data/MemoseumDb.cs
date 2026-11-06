using Microsoft.EntityFrameworkCore;
using Memoseum.Models;

namespace Memoseum.Data;
//boilerplate for setting up efcore database functionality
public class MemoseumDb : DbContext
{
    public MemoseumDb(DbContextOptions<MemoseumDb> options) : base(options)
    {
    }
    public DbSet<Entry> Entries => Set<Entry>();
    public DbSet<Tag> Tags => Set<Tag>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Entry>().HasIndex(e => e.CreatedAtUtc);
        mb.Entity<Tag>().HasIndex(t => t.Name).IsUnique();
    }
}