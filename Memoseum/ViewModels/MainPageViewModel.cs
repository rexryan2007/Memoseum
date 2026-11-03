using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Memoseum.Models;
using System.Collections.ObjectModel;

namespace Memoseum.ViewModels;

/// <summary>
/// Sample ViewModel using CommunityToolkit.Mvvm source generators.
/// Uses <see cref="ObservableProperty"/> for change notification and
/// <see cref="RelayCommand"/> for command binding.
/// </summary>
public partial class MainPageViewModel : ObservableObject
{
    private readonly IEntryRepository _repo;
    public MainPageViewModel(IEntryRepository repo)
    {
        _repo = repo;
    }

    public ObservableCollection<Entry> Entries { get; } = new();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddCommand))]
    private string newTitle = string.Empty;

    [RelayCommand]
    private async Task LoadAsync()
    {
        List<Entry> entries = await _repo.GetAllAsync();
        Entries.Clear();
        foreach (Entry entry in entries)
        {
            Entries.Add(entry);
        }
    }

    [RelayCommand(CanExecute = nameof(CanAdd))]
    private async Task AddAsync()
    {
        Entry entry = new Entry
        {
            Title = NewTitle.Trim()
        };
        await _repo.AddAsync(entry);
        Entries.Insert(0, entry);
        NewTitle = string.Empty;
    }

    private bool CanAdd() {
        return !string.IsNullOrWhiteSpace(NewTitle);
    }
}
