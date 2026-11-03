using Microsoft.EntityFrameworkCore;

namespace Memoseum.Data;
//boilerplate for setting up efcore database functionality
public class MemoseumDb : DbContext
{
    public MemoseumDb(DbContextOptions<MemoseumDb> options) : base(options)
    {
    }
    public DbSet<Models.Entry> Entries => Set<Models.Entry>();
}