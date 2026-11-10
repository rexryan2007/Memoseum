namespace Memoseum.Models;

public class UserSettings
{
    public int Id { get; set; } = 1;
    public double PointsPerWord { get; set; }
    public int DailyPointQuota { get; set; }
}