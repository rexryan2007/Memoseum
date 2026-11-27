using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Memoseum.Models;
using Memoseum.Services;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace Memoseum.ViewModels;

public partial class CreateTemplateViewModel : ObservableObject
{
    private readonly ITemplateRepository _templateRepository;
    private readonly INavigationService _navigationService;

    public CreateTemplateViewModel(ITemplateRepository templateRepository, INavigationService navigationService)
    {
        _templateRepository = templateRepository;
        _navigationService = navigationService;

        Fields.CollectionChanged += OnFieldsCollectionChanged;
        AddField();
    }

    public ObservableCollection<TemplateFieldDraftItem> Fields { get; } = new();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveTemplateCommand))]
    private string name = string.Empty;

    [ObservableProperty]
    private string description = string.Empty;

    //updates subscriptions to items
    private void OnFieldsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.OldItems is not null)
        {
            foreach (TemplateFieldDraftItem item in e.OldItems)
            {
                item.PropertyChanged -= OnFieldItemPropertyChanged;
            }
        }

        if (e.NewItems is not null)
        {
            foreach (TemplateFieldDraftItem item in e.NewItems)
            {
                item.PropertyChanged += OnFieldItemPropertyChanged;
            }
        }

        SaveTemplateCommand.NotifyCanExecuteChanged();
    }

    //notifications on prompt change
    private void OnFieldItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(TemplateFieldDraftItem.Prompt))
        {
            SaveTemplateCommand.NotifyCanExecuteChanged();
        }
    }

    [RelayCommand]
    private void AddField()
    {
        Fields.Add(new TemplateFieldDraftItem(Fields.Count));
        ReindexFields();
    }

    [RelayCommand]
    private void RemoveField(TemplateFieldDraftItem? field)
    {
        if (field is null)
        {
            return;
        }
        Fields.Remove(field);
        ReindexFields();
    }

    [RelayCommand]
    private void MoveFieldUp(TemplateFieldDraftItem? field)
    {
        if (field is null)
        {
            return;
        }
        int index = Fields.IndexOf(field);
        if (index <= 0)
        {
            return;
        }
        Fields.Move(index, index - 1);
        ReindexFields();
    }

    [RelayCommand]
    private void MoveFieldDown(TemplateFieldDraftItem? field)
    {
        if (field is null)
        {
            return;
        }
        int index = Fields.IndexOf(field);
        if (index < 0 || index >= Fields.Count - 1)
        {
            return;
        }
        Fields.Move(index, index + 1);
        ReindexFields();
    }

    private void ReindexFields()
    {
        for (int i = 0; i < Fields.Count; i++)
        {
            Fields[i].SortOrder = i;
        }
    }

    private bool CanSaveTemplate()
    {
        return !string.IsNullOrWhiteSpace(Name) && Fields.Count > 0 && Fields.All(f => !string.IsNullOrWhiteSpace(f.Prompt));
    }

    [RelayCommand(CanExecute = nameof(CanSaveTemplate))]
    private async Task SaveTemplateAsync()
    {
        ReindexFields();
        Guid templateId = Guid.NewGuid();

        Template template = new()
        {
            Id = templateId,
            Name = Name.Trim(),
            Description = string.IsNullOrWhiteSpace(Description) ? null : Description.Trim(),
            IsArchived = false,
            Fields = Fields.Select((f, index) => new TemplateField
            {
                Id = Guid.NewGuid(),
                TemplateId = templateId,
                Prompt = f.Prompt.Trim(),
                SortOrder = index,
                PointsForCompletion = Math.Max(0, (int)Math.Round(f.PointsForCompletion)),
                MinWordCount = Math.Max(0, (int)Math.Round(f.MinWordCount))
            }).ToList()
        };

        await _templateRepository.AddAsync(template);
        _navigationService.GoBack();
    }

    [RelayCommand]
    private void Cancel()
    {
        _navigationService.GoBack();
    }
}