using Memoseum.Models;

namespace Memoseum.Data.Services;

public record AnswerDraft(Guid? TemplateFieldId, string Prompt, int SortOrder, string RichText, string PlainText);

public class ScoringService
{
    public Entry Build(string title, Template? template, List<AnswerDraft> drafts, UserSettings settings, DateOnly entryDate)
    {
        var fields = template?.Fields.ToDictionary(f => f.Id) ?? new Dictionary<Guid, TemplateField>();
        var entryId = Guid.NewGuid();
        var answers = new List<EntryAnswer>();
        int totalWords = 0;
        int sectionPoints = 0;

        foreach (var d in drafts)
        {
            int words = CountWords(d.PlainText);
            totalWords += words;

            TemplateField? field = null;
            if (d.TemplateFieldId is Guid fid)
            {
                fields.TryGetValue(fid, out field);
            }

            bool filled = field is not null && words > 0 && words >= field.MinWordCount;
            int awarded = filled ? field!.PointsForCompletion : 0;
            sectionPoints += awarded;

            answers.Add(new EntryAnswer
            {
                EntryId = entryId,
                TemplateFieldId = d.TemplateFieldId,
                Prompt = d.Prompt,
                SortOrder = d.SortOrder,
                RichText = d.RichText,
                PlainText = d.PlainText,
                WordCount = words,
                IsFilled = filled,
                PointsAwarded = awarded
            });
        }

        int wordPoints = (int)Math.Round(totalWords * settings.PointsPerWord);

        return new Entry
        {
            Id = entryId,
            Title = title,
            TemplateId = template?.Id,
            EntryDate = entryDate,
            WordCount = totalWords,
            PointsEarned = wordPoints + sectionPoints,
            Answers = answers
        };
    }

    public static int CountWords(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return 0;
        }
        return text.Split((char[]?) null, StringSplitOptions.RemoveEmptyEntries).Length;
    }
}
