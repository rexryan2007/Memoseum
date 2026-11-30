using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Memoseum.Data.Services;
using Memoseum.Models;
using Memoseum.Services;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace Memoseum.ViewModels;

//had to create this class so that i can represent local time instead of utc
public class EntryListItem
{
    public Entry Entry { get; }
    public DateTime CreatedAtLocal => Entry.CreatedAtUtc.ToLocalTime();

    public EntryListItem(Entry entry)
    {
        Entry = entry;
    }
}

public partial class MainPageViewModel : ObservableObject
{
    private readonly IEntryRepository _entryRepository;
    private readonly ITagRepository _tagRepository;
    private readonly IUserSettingsRepository _settingsRepository;
    private readonly ScoringService _scoring;
    private readonly INavigationService _navigationService;

    public MainPageViewModel(IEntryRepository entryRepository, ITagRepository tagRepository, IUserSettingsRepository settingsRepository, ScoringService scoring, INavigationService navigationService)
    {
        _entryRepository = entryRepository;
        _tagRepository = tagRepository;
        _settingsRepository = settingsRepository;
        _scoring = scoring;
        _navigationService = navigationService;
        //notifications not active on collection change by default
        //must induce manually
        ActiveFilterTags.CollectionChanged += (_, _) =>
        {
            AddFilterTagCommand.NotifyCanExecuteChanged();
            AppendTagCommand.NotifyCanExecuteChanged();
        };
    }

    public ObservableCollection<EntryListItem> Entries { get; } = new();
    public ObservableCollection<Tag> Tags { get; } = new();
    public ObservableCollection<Tag> ActiveFilterTags { get; } = new();

    [ObservableProperty]
    private bool matchAll = false;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddTagCommand))]
    [NotifyCanExecuteChangedFor(nameof(AppendTagCommand))]
    private string tagName = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AppendTagCommand))]
    [NotifyCanExecuteChangedFor(nameof(NavigateToEntryCommand))]
    private EntryListItem? selectedEntry;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AppendTagCommand))]
    [NotifyCanExecuteChangedFor(nameof(AddFilterTagCommand))]
    private Tag? selectedTag;

    [RelayCommand]
    private async Task LoadAsync()
    {
        List<Guid> tagIds = ActiveFilterTags.Select(t => t.Id).Distinct().ToList();
        List<Entry> entries = await _entryRepository.GetTaggedAsync(tagIds, MatchAll);
        List<Tag> tags = await _tagRepository.GetAllAsync();
        Entries.Clear();
        foreach (Entry entry in entries)
        {
            Entries.Add(new EntryListItem(entry));
        }
        Tags.Clear();
        foreach (Tag tag in tags)
        {
            Tags.Add(tag);
        }
    }

    private bool CanAddTag()
    {
        return !string.IsNullOrWhiteSpace(TagName) && !Tags.Any(t => t.Name.Equals(TagName.Trim()));
    }

    [RelayCommand(CanExecute = nameof(CanAddTag))]
    private async Task AddTagAsync()
    {
        var tag = await _tagRepository.GetOrAddAsync(TagName.Trim());
        Tags.Insert(0, tag);
        SelectedTag = tag;
        TagName = string.Empty;
    }

    private bool CanAppendTag()
    {
        if (SelectedEntry is null || ActiveFilterTags.Count == 0)
        {
            return false;
        }
        return ActiveFilterTags.Any(active => !SelectedEntry.Entry.Tags.Any(existing => existing.Id == active.Id));
    }

    [RelayCommand(CanExecute = nameof(CanAppendTag))]
    private async Task AppendTagAsync()
    {
        if (SelectedEntry is null)
        {
            return;
        }
        var targetItem = Entries.FirstOrDefault(e => e.Entry.Id == SelectedEntry.Entry.Id) ?? SelectedEntry;
        var targetEntry = targetItem.Entry;
        List<Tag> tagsToAppend = ActiveFilterTags.Where(active => !targetEntry.Tags.Any(existing => existing.Id == active.Id)).DistinctBy(t => t.Id).ToList();
        if (tagsToAppend.Count == 0)
        {
            return;
        }
        await _entryRepository.AppendTagsAsync(targetEntry.Id, tagsToAppend.Select(t => t.Id).ToList());
        foreach (Tag tag in tagsToAppend)
        {
            targetEntry.Tags.Add(tag);
        }
        AppendTagCommand.NotifyCanExecuteChanged();
    }

    private bool CanAddFilterTag()
    {
        return SelectedTag is not null && !ActiveFilterTags.Any(t => t.Id == SelectedTag.Id);
    }

    [RelayCommand(CanExecute = nameof(CanAddFilterTag))]
    private void AddFilterTag()
    {
        if (SelectedTag is null)
        {
            return;
        }
        ActiveFilterTags.Add(SelectedTag);
        AddFilterTagCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand]
    private void RemoveFilterTag(Tag? tag)
    {
        if (tag is null)
        {
            return;
        }
        Tag? match = ActiveFilterTags.FirstOrDefault(t => t.Id == tag.Id);
        if (match is null)
        {
            return;
        }
        ActiveFilterTags.Remove(match);
        AddFilterTagCommand.NotifyCanExecuteChanged();
    }

    private bool CanNavigateToEntry(EntryListItem? item)
    {
        return (item ?? SelectedEntry) is not null;
    }

    [RelayCommand(CanExecute = nameof(CanNavigateToEntry))]
    private void NavigateToEntry(EntryListItem? item)
    {
        EntryListItem? target = item ?? SelectedEntry;
        if (target is null)
        {
            return;
        }
        _navigationService.NavigateToEntryDetail(target.Entry.Id);
    }

    [RelayCommand]
    private void NavigateToCreateEntry()
    {
        _navigationService.NavigateToCreateEntry();
    }

    [RelayCommand]
    private void NavigateToCreateTemplate()
    {
        _navigationService.NavigateToCreateTemplate();
    }

    [RelayCommand]
    private void NavigateToSettings()
    {
        _navigationService.NavigateToSettings();
    }

    [RelayCommand]
    private void NavigateToAdvancedSearch()
    {
        _navigationService.NavigateToAdvancedSearch();
    }
}