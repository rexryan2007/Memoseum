using Memoseum.Data;
using Memoseum.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Diagnostics;

public interface ITagRepository
{
    Task<List<Tag>> GetAllAsync();
    Task<List<Tag>> SearchAsync(string prefix);
    Task<Tag> GetOrAddAsync(string name);
    Task RenameAsync(Guid id, string newName);
    Tag? GetDivisiveTag(List<Entry> entries, ObservableCollection<Tag> tags);
}

public class EfTagRepository : ITagRepository
{
    private readonly IDbContextFactory<MemoseumDb> _factory;
    public EfTagRepository(IDbContextFactory<MemoseumDb> factory)
    {
        _factory = factory;
    }

    public async Task<List<Tag>> GetAllAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Tags.AsNoTracking().Include(t => t.Entries).OrderBy(t => t.Name).ToListAsync();
    }
    public async Task<List<Tag>> SearchAsync(string prefix)
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Tags.AsNoTracking().Where(t => t.Name.Contains(prefix)).ToListAsync();
    }
    //checks if a tag with the specified name exists in the database.
    //if it does, it returns it. if not, it creates it.
    public async Task<Tag> GetOrAddAsync(string name)
    {
        name = name.Trim();
        await using var db = await _factory.CreateDbContextAsync();
        var existing = await db.Tags.FirstOrDefaultAsync(t => t.Name.Equals(name));
        if (existing is not null)
        {
            return existing;
        }
        Tag tag = new Tag
        {
            Name = name
        };
        db.Tags.Add(tag);
        await db.SaveChangesAsync();
        return tag;
    }
    //renames an existing tag within the database.
    //throws errors if the name is empty, the tag does not exist, or another tag already has the specified name.
    //simply returns if the new name is the same as the previous.
    public async Task RenameAsync(Guid id, string newName)
    {
        newName = newName.Trim();
        if (newName.Length == 0)
        {
            throw new ArgumentException("Tag name cannot be empty.", nameof(newName));
        }
        await using var db = await _factory.CreateDbContextAsync();
        var tag = await db.Tags.FirstOrDefaultAsync(t => t.Id == id) ?? throw new InvalidOperationException("Tag not found.");
        if (tag.Name.Equals(newName))
        {
            return;
        }
        bool taken = await db.Tags.AnyAsync(t => t.Name.Equals(newName));
        if (taken)
        {
            throw new InvalidOperationException("A tag with that name already exists.");
        }
        tag.Name = newName;
        await db.SaveChangesAsync();
    }

    public Tag? GetDivisiveTag(List<Entry> entries, ObservableCollection<Tag> tags)
    {
        if (tags.Count == 0 || entries.Count == 0)
        {
            return null;
        }
        if (tags.Count == 1)
        {
            return tags[0];
        }
        List<Guid> entryIds = entries.Select(t => t.Id).ToList();
        Tag presentedTag = tags[0];
        double minimumDifference = Math.Abs(presentedTag.Entries.Count/entries.Count - 0.5);

        foreach (Tag tag in tags)
        {
            List<Entry> filteredEntries = tag.Entries.Where(t => entryIds.Contains(t.Id)).ToList();
            if (Math.Abs((double)filteredEntries.Count/entries.Count - 0.5) < minimumDifference)
            {
                minimumDifference = Math.Abs((double)filteredEntries.Count/entries.Count - 0.5);
                presentedTag = tag;
            }
        }
        return presentedTag;
    }
}