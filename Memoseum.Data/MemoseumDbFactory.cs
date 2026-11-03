using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Memoseum.Data;

public class MemoseumDbFactory : IDesignTimeDbContextFactory<MemoseumDb>
{
    public MemoseumDb CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<MemoseumDb>()
            .UseSqlite("Data Source=design-time.db")
            .Options;

        return new MemoseumDb(options);
    }
}