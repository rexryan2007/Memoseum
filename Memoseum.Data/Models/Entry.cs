using System.Collections.ObjectModel;

namespace Memoseum.Models;
public class Entry
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Title { get; init; } = string.Empty;
    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;
    public DateOnly EntryDate { get; init; }
    public int WordCount { get; init; }
    public int PointsEarned { get; init; }

    public Guid? TemplateId { get; init; }
    public Template? Template { get; init; }

    public ObservableCollection<Tag> Tags { get; init; } = new();
    public List<EntryAnswer> Answers { get; init; } = new();
    public List<Entry> Cites { get; init; } = new();
    public List<Entry> CitedBy { get; init; } = new();
}
