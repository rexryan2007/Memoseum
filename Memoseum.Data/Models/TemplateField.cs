namespace Memoseum.Models;

public class TemplateField
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TemplateId { get; set; }
    public Template? Template { get; set; }
    public string Prompt { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public int PointsForCompletion { get; set; }
    public int MinWordCount { get; set; }
}
