namespace Memoseum.Models;

public class EntryAnswer
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid EntryId { get; init; }
    public Entry? Entry { get; init; }
    public Guid? TemplateFieldId { get; init; }
    public TemplateField? TemplateField { get; init; }
    public string Prompt { get; init; } = string.Empty;
    public int SortOrder { get; init; }
    public string RichText { get; init; } = string.Empty;
    public string PlainText { get; init; } = string.Empty;
    public int WordCount { get; init; }
    public bool IsFilled { get; init; }
    public int PointsAwarded { get; init; }
}