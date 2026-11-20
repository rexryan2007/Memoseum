using Memoseum.Data;
using Memoseum.Models;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

public record StreakInfo(int Current, int Longest, DateOnly? LastEntryDate);
public interface IStatsService
{
    Task<StreakInfo> GetStreakAsync();
    Task<int> GetPointsForDateAsync(DateOnly date);
    Task<int> GetTotalPointsAsync();
}

public class EfStatsService : IStatsService
{
    private readonly IDbContextFactory<MemoseumDb> _factory;
    public EfStatsService(IDbContextFactory<MemoseumDb> factory)
    {
        _factory = factory;
    }
    public async Task<StreakInfo> GetStreakAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        int quota = (await db.UserSettings.SingleAsync()).DailyPointQuota;

        var days = await db.Entries.GroupBy(e => e.EntryDate).Select(g => new { Date = g.Key, Points = g.Sum(e => e.PointsEarned) }).Where(x => x.Points >= quota).OrderBy(x => x.Date).Select(x => x.Date).ToListAsync();

        if (days.Count == 0)
        {
            return new StreakInfo(0, 0, null);
        }
        int longest = 1;
        int run = 1;

        for (int i = 1; i < days.Count; i++)
        {
            if (days[i] == days[i - 1].AddDays(1))
            {
                run++;
            }
            else
            {
                run = 1;
            }
            longest = Math.Max(longest, run);
        }

        var today = DateOnly.FromDateTime(DateTime.Now);
        var last = days[days.Count - 1];
        int current = 0;
        if (last == today || last == today.AddDays(-1))
        {
            current = run;
        }
        return new StreakInfo(current, longest, last);
    }
    public async Task<int> GetPointsForDateAsync(DateOnly date)
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Entries.Where(e => e.EntryDate == date).SumAsync(e => e.PointsEarned);
    }
    public async Task<int> GetTotalPointsAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Entries.SumAsync(e => e.PointsEarned);
    }
}