using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Memoseum.Models;
using Memoseum.Services;
using System.Collections.ObjectModel;

namespace Memoseum.ViewModels;

public partial class EntryDetailViewModel : ObservableObject
{
    private readonly IEntryRepository _entryRepository;
    private readonly INavigationService _navigationService;

    public EntryDetailViewModel(IEntryRepository entryRepository, INavigationService navigationService)
    {
        _entryRepository = entryRepository;
        _navigationService = navigationService;
    }

    public ObservableCollection<EntryAnswer> Answers { get; } = new();
    public ObservableCollection<Tag> Tags { get; } = new();
    public ObservableCollection<Entry> Cites { get; } = new();
    public ObservableCollection<Entry> CitedBy { get; } = new();

    [ObservableProperty]
    private Entry? entry;

    [ObservableProperty]
    private DateTime createdAtLocal;


    [RelayCommand]
    private async Task LoadAsync(Guid entryId)
    {
        Entry? loaded = await _entryRepository.GetByIdAsync(entryId);

        Entry = loaded;
        Answers.Clear();
        Tags.Clear();
        Cites.Clear();
        CitedBy.Clear();

        if (loaded is null)
        {
            CreatedAtLocal = default;
            return;
        }

        CreatedAtLocal = loaded.CreatedAtUtc.ToLocalTime();

        foreach (EntryAnswer answer in loaded.Answers.OrderBy(a => a.SortOrder))
        {
            Answers.Add(answer);
        }

        foreach (Tag tag in loaded.Tags)
        {
            Tags.Add(tag);
        }

        foreach (Entry cited in loaded.Cites)
        {
            Cites.Add(cited);
        }

        foreach (Entry backlink in loaded.CitedBy)
        {
            CitedBy.Add(backlink);
        }
    }

    [RelayCommand]
    private void GoBack()
    {
        _navigationService.GoBack();
    }
}