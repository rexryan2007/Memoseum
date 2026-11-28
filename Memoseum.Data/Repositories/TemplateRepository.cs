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
            return await db.Templates.AsNoTracking().Include(t => t.Fields).ToListAsync();
        }
        return await db.Templates.AsNoTracking().Include(t => t.Fields).Where(t => t.IsArchived == false).ToListAsync();
    }
    public async Task<Template?> GetByIdAsync(Guid id) 
    {
        await using var db = await _factory.CreateDbContextAsync();
        //didnt write .Include(t => t.Fields) before
        //caused massive headache where i was convinced that everything was broken as the fields were always empty
        return await db.Templates.AsNoTracking().Include(t => t.Fields).FirstOrDefaultAsync(t => t.Id == id);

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