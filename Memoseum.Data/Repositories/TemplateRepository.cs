using Memoseum.Data;
using Memoseum.Models;
using Microsoft.EntityFrameworkCore;

public interface ITemplateRepository
{
    Task<List<Template>> GetAllAsync(bool includeArchived = false);
    Task<Template?> GetByIdAsync(Guid id);
    Task AddAsync(Template template);
    Task UpdateAsync(Template template);
    Task ArchiveAsync(Guid id);
}

public class EfTemplateRepository : ITemplateRepository
{
    private readonly IDbContextFactory<MemoseumDb> _factory;
    public EfTemplateRepository(IDbContextFactory<MemoseumDb> factory)
    {
        _factory = factory;
    }
    public async Task<List<Template>> GetAllAsync(bool includeArchived = false) 
    {
        await using var db = await _factory.CreateDbContextAsync();
        if (includeArchived)
        {
            return await db.Templates.AsNoTracking().ToListAsync();
        }
        return await db.Templates.AsNoTracking().Where(t => t.IsArchived == false).ToListAsync();
    }
    public async Task<Template?> GetByIdAsync(Guid id) 
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Templates.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);

    }
    public async Task AddAsync(Template template) 
    {
        await using var db = await _factory.CreateDbContextAsync();
        var existing = await db.Templates.FirstOrDefaultAsync(t => t.Id == template.Id);
        if (existing is not null)
        {
            return;
        }
        db.Templates.Add(template);
        await db.SaveChangesAsync();
    }
    public async Task UpdateAsync(Template template) 
    {
        await using var db = await _factory.CreateDbContextAsync();
        var existing = await db.Templates.FirstOrDefaultAsync(t => t.Id == template.Id);
        if (existing is null)
        {
            return;
        }
        existing = template;
        await db.SaveChangesAsync();
    }
    public async Task ArchiveAsync(Guid id) 
    {
        await using var db = await _factory.CreateDbContextAsync();
        var existing = await db.Templates.FirstOrDefaultAsync(t => t.Id == id);
        if (existing is null)
        {
            return;
        }
        existing.IsArchived = true;
        await db.SaveChangesAsync();
    }
}