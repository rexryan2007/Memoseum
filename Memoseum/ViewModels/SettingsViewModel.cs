using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Memoseum.Data.Services;
using Memoseum.Models;
using Memoseum.Services;

namespace Memoseum.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly IUserSettingsRepository _settingsRepository;
    private readonly INavigationService _navigationService;
    private UserSettings? _currentSettings;

    public SettingsViewModel(IUserSettingsRepository settingsRepository, INavigationService navigationService)
    {
        _settingsRepository = settingsRepository;
        _navigationService = navigationService;
    }

    [ObservableProperty]
    private double pointsPerWord = 1;

    [ObservableProperty]
    private int dailyPointQuota = 100;


    [ObservableProperty]
    private string statusMessage = string.Empty;

    [RelayCommand]
    private async Task LoadAsync()
    {
        _currentSettings = await _settingsRepository.GetAsync();
        PointsPerWord = _currentSettings.PointsPerWord;
        DailyPointQuota = _currentSettings.DailyPointQuota;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        UserSettings updatedSettings = new UserSettings 
        {
            PointsPerWord = PointsPerWord,
            DailyPointQuota = DailyPointQuota
        };
        await _settingsRepository.SaveAsync(updatedSettings);
        StatusMessage = "Settings saved.";
    }

    [RelayCommand]
    private void GoBack()
    {
        _navigationService.GoBack();
    }
}