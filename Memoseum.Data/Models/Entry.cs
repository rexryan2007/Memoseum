using System.Collections.ObjectModel;

namespace Memoseum.Models;
public class Entry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public ObservableCollection<Tag> Tags { get; set; } = new();
}
