using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Memoseum.Models;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace Memoseum.ViewModels;

/// <summary>
/// Sample ViewModel using CommunityToolkit.Mvvm source generators.
/// Uses <see cref="ObservableProperty"/> for change notification and
/// <see cref="RelayCommand"/> for command binding.
/// </summary>
public partial class MainPageViewModel : ObservableObject
{
    private readonly IEntryRepository _entryRepository;
    private readonly ITagRepository _tagRepository;
    public MainPageViewModel(IEntryRepository entryRepository, ITagRepository tagRepository)
    {
        _entryRepository = entryRepository;
        _tagRepository = tagRepository;
        //notifications not active on collection change by default
        //must induce manually
        ActiveFilterTags.CollectionChanged += (_, _) =>
        {
            AddFilterTagCommand.NotifyCanExecuteChanged();
            AppendTagCommand.NotifyCanExecuteChanged();
        };
    }

    public ObservableCollection<Entry> Entries { get; } = new();
    public ObservableCollection<Tag> Tags { get; } = new();
    public ObservableCollection<Tag> ActiveFilterTags { get;  } = new();

    [ObservableProperty]
    private bool matchAll = false;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddEntryCommand))]
    private string entryTitle = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddTagCommand))]
    [NotifyCanExecuteChangedFor(nameof(AppendTagCommand))]
    private string tagName = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AppendTagCommand))]
    private Entry? selectedEntry;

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
            //bindings only react if tags are an ObservableCollection
            //force it
            if (entry.Tags is not ObservableCollection<Tag>)
            {
                entry.Tags = new ObservableCollection<Tag>(entry.Tags);
            }
            Entries.Add(entry);
        }
        Tags.Clear();
        foreach (Tag tag in tags)
        {
            Tags.Add(tag);
        }
    }

    private bool CanAddEntry()
    {
        return !string.IsNullOrWhiteSpace(EntryTitle);
    }

    [RelayCommand(CanExecute = nameof(CanAddEntry))]
    private async Task AddEntryAsync()
    {
        Entry entry = new Entry
        {
            Title = EntryTitle.Trim(),
            Tags = new ObservableCollection<Tag>()
        };
        await _entryRepository.AddAsync(entry);
        Entries.Insert(0, entry);
        EntryTitle = string.Empty;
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
        return ActiveFilterTags.Any(active => !SelectedEntry.Tags.Any(existing => existing.Id == active.Id));
    }

    [RelayCommand(CanExecute = nameof(CanAppendTag))]
    private async Task AppendTagAsync()
    {
        var targetEntry = Entries.FirstOrDefault(e => e.Id == SelectedEntry.Id) ?? SelectedEntry;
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
}
