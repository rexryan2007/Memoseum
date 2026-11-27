using CommunityToolkit.Mvvm.ComponentModel;
using Memoseum.Models;

namespace Memoseum.ViewModels;

public partial class EditableAnswer : ObservableObject
{
    public Guid Id { get; }
    public Guid EntryId { get; }
    public Guid? TemplateFieldId { get; }
    public string Prompt { get; }
    public int SortOrder { get; }
    public int PointsAwarded { get; }

    [ObservableProperty]
    private string plainText = string.Empty;

    [ObservableProperty]
    private string richText = string.Empty;

    public EditableAnswer(EntryAnswer answer)
    {
        Id = answer.Id;
        EntryId = answer.EntryId;
        TemplateFieldId = answer.TemplateFieldId;
        Prompt = answer.Prompt;
        SortOrder = answer.SortOrder;
        PointsAwarded = answer.PointsAwarded;
        plainText = answer.PlainText;
        richText = answer.RichText;
    }

    public int WordCount => string.IsNullOrWhiteSpace(PlainText) ? 0 : PlainText.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Length;

    public bool IsFilled => !string.IsNullOrWhiteSpace(PlainText);

    public EntryAnswer ToEntryAnswer(Entry parentEntry)
    {
        return new EntryAnswer
        {
            Id = Id,
            EntryId = EntryId,
            Entry = parentEntry,
            TemplateFieldId = TemplateFieldId,
            Prompt = Prompt,
            SortOrder = SortOrder,
            RichText = string.IsNullOrWhiteSpace(RichText) ? PlainText : RichText,
            PlainText = PlainText,
            WordCount = WordCount,
            IsFilled = IsFilled,
            PointsAwarded = PointsAwarded
        };
    }
}