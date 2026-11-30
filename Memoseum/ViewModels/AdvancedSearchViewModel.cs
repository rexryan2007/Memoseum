using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Memoseum.Data.Services;
using Memoseum.Models;
using Memoseum.Services;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace Memoseum.ViewModels;


public partial class AdvancedSearchViewModel : ObservableObject
{
    private readonly IEntryRepository _entryRepository;
    private readonly ITagRepository _tagRepository;
    private readonly INavigationService _navigationService;

    public AdvancedSearchViewModel(IEntryRepository entryRepository, ITagRepository tagRepository, INavigationService navigationService)
    {
        _entryRepository = entryRepository;
        _tagRepository = tagRepository;
        _navigationService = navigationService;
    }

    public ObservableCollection<Tag> Tags { get; } = new();
    public ObservableCollection<EntryListItem> MatchingEntries { get; } = new();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(NavigateToEntryCommand))]
    private EntryListItem? selectedEntry;

    [ObservableProperty]
    private Tag? presentedTag;



    [RelayCommand]
    private async Task LoadAsync()
    {
        List<Tag> tags = await _tagRepository.GetAllAsync();
        List<Entry> entries = await _entryRepository.GetAllAsync();


        Tags.Clear();
        foreach (Tag tag in tags)
        {
            Tags.Add(tag);
        }

        MatchingEntries.Clear();
        foreach (Entry entry in entries)
        {
            MatchingEntries.Add(new EntryListItem(entry));
        }
        await PresentNewTag();
    }

    [RelayCommand]
    private async Task PresentNewTag()
    {
        if (Tags is null || Tags.Count == 0 || MatchingEntries.Count == 0)
        {
            return;
        }
        PresentedTag = _tagRepository.GetDivisiveTag(MatchingEntries.Select(t => t.Entry).ToList(), Tags);
    }

    [RelayCommand]
    private async Task AcceptTag()
    {
        if (PresentedTag is null)
        {
            return;
        }
        Tags.Remove(PresentedTag);
        for (int i = MatchingEntries.Count - 1; i >= 0; i--)
        {
            if (!MatchingEntries[i].Entry.Tags.Select(t => t.Id).Contains(PresentedTag.Id))
            {
                MatchingEntries.RemoveAt(i);
            }
        }
        await PresentNewTag();
    }

    [RelayCommand]
    private async Task RejectTag()
    {
        if (PresentedTag is null)
        {
            return;
        }
        Tags.Remove(PresentedTag);
        for (int i = MatchingEntries.Count - 1; i >= 0; i--)
        {
            if (MatchingEntries[i].Entry.Tags.Select(t => t.Id).Contains(PresentedTag.Id))
            {
                MatchingEntries.RemoveAt(i);
            }
        }
        await PresentNewTag();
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
    private void GoBack()
    {
        _navigationService.GoBack();
    }
}