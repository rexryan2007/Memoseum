using Memoseum.Data;
using Memoseum.Models;
using Microsoft.EntityFrameworkCore;

public interface IEntryRepository
{
    Task<List<Entry>> GetAllAsync();
    Task<List<Entry>> GetTaggedAsync(List<Guid> tagIds, bool matchAll);
    Task AddAsync(Entry entry);
    Task AppendTagsAsync(Guid entryId, List<Guid> tagIds);
}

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
        return await db.Entries.AsNoTracking().Include(e => e.Tags).OrderByDescending(e => e.CreatedAtUtc).ToListAsync();
    }
    public async Task<List<Entry>> GetTaggedAsync(List<Guid> tagIds, bool matchAll)
    {
        await using var db = await _factory.CreateDbContextAsync();
        if (tagIds.Count == 0)
        {
            return await db.Entries.AsNoTracking().Include(e => e.Tags).OrderByDescending(e => e.CreatedAtUtc).ToListAsync();
        }
        if (matchAll)
        {
            return await db.Entries.AsNoTracking().Include(e => e.Tags).OrderByDescending(e => e.CreatedAtUtc).Where(e => tagIds.All(id => e.Tags.Any(t => t.Id == id))).ToListAsync();
        }
        return await db.Entries.AsNoTracking().Include(e => e.Tags).OrderByDescending(e => e.CreatedAtUtc).Where(e => e.Tags.Any(t => tagIds.Contains(t.Id))).ToListAsync();
    }
    public async Task AddAsync(Entry entry)
    {
        await using var db = await _factory.CreateDbContextAsync();
        db.Entries.Add(entry);
        await db.SaveChangesAsync();
    }
    public async Task AppendTagsAsync(Guid entryId, List<Guid> tagIds)
    {
        if (tagIds.Count == 0)
        {
            return;
        }
        await using var db = await _factory.CreateDbContextAsync();
        var entry = await db.Entries.Include(e => e.Tags).FirstOrDefaultAsync(e => e.Id == entryId) ?? throw new InvalidOperationException("Entry not found");
        //sortve a naive query
        var tags = await db.Tags.Where(t => tagIds.Contains(t.Id) && !t.Entries.Any(e => e.Id == entryId)).ToListAsync();
        if (tags.Count == 0)
        {
            return;
        }
        foreach (var tag in tags)
        {
            entry.Tags.Add(tag);
        }
        await db.SaveChangesAsync();
    }
}