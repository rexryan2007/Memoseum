using Memoseum.Data;
using Memoseum.Models;
using Microsoft.EntityFrameworkCore;

public interface IUserSettingsRepository
{
    Task<UserSettings> GetAsync();
    Task SaveAsync(UserSettings settings);
}

public class EfUserSettingsRepository : IUserSettingsRepository
{
    private readonly IDbContextFactory<MemoseumDb> _factory;
    public EfUserSettingsRepository(IDbContextFactory<MemoseumDb> factory)
    {
        _factory = factory;
    }

    public async Task<UserSettings> GetAsync() 
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.UserSettings.AsNoTracking().SingleAsync();
    }
    public async Task SaveAsync(UserSettings settings) 
    {
        await using var db = await _factory.CreateDbContextAsync();
        (await db.UserSettings.SingleAsync()).PointsPerWord = settings.PointsPerWord;
        (await db.UserSettings.SingleAsync()).DailyPointQuota = settings.DailyPointQuota;
        await db.SaveChangesAsync();
    }
}