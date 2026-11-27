using CommunityToolkit.Mvvm.ComponentModel;

namespace Memoseum.ViewModels;

public partial class AnswerDraftItem : ObservableObject
{
    public Guid? TemplateFieldId { get; }
    public int SortOrder { get; }
    public int MinWordCount { get; }
    public int PointsForCompletion { get; }

    [ObservableProperty]
    private string prompt = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(WordCount))]
    [NotifyPropertyChangedFor(nameof(MeetsMinWords))]
    private string text = string.Empty;

    public AnswerDraftItem(string prompt, int sortOrder, Guid? templateFieldId = null, int minWordCount = 0, int pointsForCompletion = 0)
    {
        this.prompt = prompt;
        SortOrder = sortOrder;
        TemplateFieldId = templateFieldId;
        MinWordCount = minWordCount;
        PointsForCompletion = pointsForCompletion;
    }

    public int WordCount => string.IsNullOrWhiteSpace(Text) ? 0 : Text.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Length;

    public bool MeetsMinWords => WordCount >= MinWordCount;
}