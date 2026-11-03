//interface for entry repository
using Memoseum.Data;
using Memoseum.Models;
using Microsoft.EntityFrameworkCore;

public interface IEntryRepository
{
    Task<List<Entry>> GetAllAsync();
    Task AddAsync(Entry entry);
}

//actual implementation of entry repository
public class EfEntryRepository : IEntryRepository
{
    private readonly IDbContextFactory<MemoseumDb> _factory;
    public EfEntryRepository(IDbContextFactory<MemoseumDb> factory)
    {
        _factory = factory;
    }

    public async Task<List<Entry>> GetAllAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Entries.AsNoTracking().OrderByDescending(e => e.CreatedAtUtc).ToListAsync();
    }
    public async Task AddAsync(Entry entry)
    {
        await using var db = await _factory.CreateDbContextAsync();
        db.Entries.Add(entry);
        await db.SaveChangesAsync();
    }
}