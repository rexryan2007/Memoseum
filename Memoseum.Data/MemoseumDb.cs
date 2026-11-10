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
    public DbSet<Template> Templates => Set<Template>();
    public DbSet<TemplateField> TemplateFields => Set<TemplateField>();
    public DbSet<EntryAnswer> EntryAnswers => Set<EntryAnswer>();
    public DbSet<UserSettings> UserSettings => Set<UserSettings>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Entry>().HasIndex(e => e.CreatedAtUtc);
        mb.Entity<Entry>().HasIndex(e => e.EntryDate);
        mb.Entity<Tag>().HasIndex(t => t.Name).IsUnique();

        mb.Entity<Entry>().HasMany(e => e.Cites).WithMany(e => e.CitedBy);
        mb.Entity<EntryAnswer>().HasOne(ea => ea.TemplateField).WithMany().OnDelete(DeleteBehavior.SetNull);
        //allegedly this is good practice
        mb.Entity<UserSettings>().HasData(new UserSettings
        {
            Id = 1,
            PointsPerWord = 0.1,
            DailyPointQuota = 100
        });
    }
}