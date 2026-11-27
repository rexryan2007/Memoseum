using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Memoseum.Data.Services;
using Memoseum.Models;
using Memoseum.Services;
using System.Collections.ObjectModel;

namespace Memoseum.ViewModels;

public partial class CreateEntryViewModel : ObservableObject
{
    private readonly IEntryRepository _entryRepository;
    private readonly ITemplateRepository _templateRepository;
    private readonly ITagRepository _tagRepository;
    private readonly IUserSettingsRepository _settingsRepository;
    private readonly ScoringService _scoring;
    private readonly INavigationService _navigationService;

    public CreateEntryViewModel(IEntryRepository entryRepository, ITemplateRepository templateRepository, ITagRepository tagRepository, IUserSettingsRepository settingsRepository, ScoringService scoring, INavigationService navigationService)
    {
        _entryRepository = entryRepository;
        _templateRepository = templateRepository;
        _tagRepository = tagRepository;
        _settingsRepository = settingsRepository;
        _scoring = scoring;
        _navigationService = navigationService;

        SelectedTags.CollectionChanged += (_, _) => AddTagToEntryCommand.NotifyCanExecuteChanged();
        SelectedCitedEntries.CollectionChanged += (_, _) => AddCitationCommand.NotifyCanExecuteChanged();
        DraftAnswers.CollectionChanged += (_, _) => CreateEntryCommand.NotifyCanExecuteChanged();
    }

    public ObservableCollection<Template> Templates { get; } = new();
    public ObservableCollection<AnswerDraftItem> DraftAnswers { get; } = new();
    public ObservableCollection<Tag> AvailableTags { get; } = new();
    public ObservableCollection<Tag> SelectedTags { get; } = new();
    public ObservableCollection<Entry> AvailableEntries { get; } = new();
    public ObservableCollection<Entry> SelectedCitedEntries { get; } = new();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CreateEntryCommand))]
    private string title = string.Empty;

    [ObservableProperty]
    private DateTimeOffset entryDate = DateTimeOffset.Now;

    [ObservableProperty]
    private Template? selectedTemplate;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddTagToEntryCommand))]
    private Tag? selectedTag;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CreateNewTagCommand))]
    private string newTagName = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddCitationCommand))]
    private Entry? selectedCitationEntry;

    partial void OnSelectedTemplateChanged(Template? value)
    {
        RebuildDraftAnswers(value);
    }

    private void RebuildDraftAnswers(Template? template)
    {
        DraftAnswers.Clear();
        if (template is null || template.Fields.Count == 0)
        {
            DraftAnswers.Add(new AnswerDraftItem("Notes", 0));
            return;
        }

        foreach (TemplateField field in template.Fields.OrderBy(f => f.SortOrder))
        {
            DraftAnswers.Add(new AnswerDraftItem(field.Prompt, field.SortOrder, field.Id, field.MinWordCount, field.PointsForCompletion));
        }
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        List<Template> templates = await _templateRepository.GetAllAsync(includeArchived: false);
        List<Tag> tags = await _tagRepository.GetAllAsync();
        List<Entry> entries = await _entryRepository.GetAllAsync();

        Templates.Clear();
        foreach (Template template in templates)
        {
            Templates.Add(template);
        }

        AvailableTags.Clear();
        foreach (Tag tag in tags)
        {
            AvailableTags.Add(tag);
        }

        AvailableEntries.Clear();
        foreach (Entry entry in entries)
        {
            AvailableEntries.Add(entry);
        }

        if (DraftAnswers.Count == 0)
        {
            RebuildDraftAnswers(SelectedTemplate);
        }
    }

    [RelayCommand]
    private void ClearTemplate()
    {
        SelectedTemplate = null;
    }

    [RelayCommand]
    private void AddCustomPrompt()
    {
        int nextOrder = DraftAnswers.Count == 0 ? 0 : DraftAnswers.Max(a => a.SortOrder) + 1;
        DraftAnswers.Add(new AnswerDraftItem($"Prompt {nextOrder + 1}", nextOrder));
    }

    private bool CanAddTagToEntry()
    {
        return SelectedTag is not null && !SelectedTags.Any(t => t.Id == SelectedTag.Id);
    }

    [RelayCommand(CanExecute = nameof(CanAddTagToEntry))]
    private void AddTagToEntry()
    {
        if (SelectedTag is null)
        {
            return;
        }
        SelectedTags.Add(SelectedTag);
        AddTagToEntryCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand]
    private void RemoveTagFromEntry(Tag? tag)
    {
        if (tag is null)
        {
            return;
        }
        Tag? match = SelectedTags.FirstOrDefault(t => t.Id == tag.Id);
        if (match is not null)
        {
            SelectedTags.Remove(match);
            AddTagToEntryCommand.NotifyCanExecuteChanged();
        }
    }

    private bool CanCreateNewTag()
    {
        return !string.IsNullOrWhiteSpace(NewTagName) && !AvailableTags.Any(t => t.Name.Equals(NewTagName.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    [RelayCommand(CanExecute = nameof(CanCreateNewTag))]
    private async Task CreateNewTagAsync()
    {
        Tag tag = await _tagRepository.GetOrAddAsync(NewTagName.Trim());
        AvailableTags.Insert(0, tag);
        if (!SelectedTags.Any(t => t.Id == tag.Id))
        {
            SelectedTags.Add(tag);
        }
        SelectedTag = tag;
        NewTagName = string.Empty;
    }

    private bool CanAddCitation()
    {
        return SelectedCitationEntry is not null && !SelectedCitedEntries.Any(e => e.Id == SelectedCitationEntry.Id);
    }

    [RelayCommand(CanExecute = nameof(CanAddCitation))]
    private void AddCitation()
    {
        if (SelectedCitationEntry is null)
        {
            return;
        }
        SelectedCitedEntries.Add(SelectedCitationEntry);
        AddCitationCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand]
    private void RemoveCitation(Entry? entry)
    {
        if (entry is null)
        {
            return;
        }
        Entry? match = SelectedCitedEntries.FirstOrDefault(e => e.Id == entry.Id);
        if (match is not null)
        {
            SelectedCitedEntries.Remove(match);
            AddCitationCommand.NotifyCanExecuteChanged();
        }
    }

    private bool CanCreateEntry()
    {
        return !string.IsNullOrWhiteSpace(Title);
    }

    [RelayCommand(CanExecute = nameof(CanCreateEntry))]
    private async Task CreateEntryAsync()
    {
        var settings = await _settingsRepository.GetAsync();

        List<AnswerDraft> drafts = DraftAnswers.Select(d => new AnswerDraft( d.TemplateFieldId, d.Prompt, d.SortOrder, d.Text, d.Text)).ToList();

        DateOnly date = DateOnly.FromDateTime(EntryDate.DateTime);
        Entry built = _scoring.Build(Title.Trim(), SelectedTemplate, drafts, settings, date);

        foreach (Entry cited in SelectedCitedEntries)
        {
            if (!built.Cites.Any(c => c.Id == cited.Id))
            {
                built.Cites.Add(cited);
            }
        }

        await _entryRepository.AddAsync(built);

        if (SelectedTags.Count > 0)
        {
            await _entryRepository.AppendTagsAsync(built.Id, SelectedTags.Select(t => t.Id).Distinct().ToList());
        }

        _navigationService.GoBack();
    }

    [RelayCommand]
    private void Cancel()
    {
        _navigationService.GoBack();
    }
}