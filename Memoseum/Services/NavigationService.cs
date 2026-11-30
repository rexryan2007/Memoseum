using Memoseum.Views;
using Microsoft.UI.Xaml.Controls;
using Windows.UI.ApplicationSettings;

namespace Memoseum.Services;

public interface INavigationService
{
    bool CanGoBack { get; }
    void Initialize(object frame);
    void NavigateToEntryDetail(Guid entryId);
    void NavigateToCreateEntry();
    void NavigateToCreateTemplate();
    void NavigateToSettings();
    void NavigateToAdvancedSearch();
    void GoBack();
}

public class NavigationService : INavigationService
{
    private Frame? _frame;

    public bool CanGoBack => _frame?.CanGoBack ?? false;

    public void Initialize(object frame)
    {
        _frame = frame as Frame ?? throw new ArgumentException("Expected a frame.");
    }

    public void NavigateToEntryDetail(Guid entryId)
    {
        _frame?.Navigate(typeof(EntryDetailPage), entryId);
    }

    public void NavigateToCreateEntry()
    {
        _frame?.Navigate(typeof(CreateEntryPage));
    }

    public void NavigateToCreateTemplate()
    {
        _frame?.Navigate(typeof(CreateTemplatePage));
    }

    public void NavigateToSettings()
    {
        _frame?.Navigate(typeof(SettingsPage));
    }
    public void NavigateToAdvancedSearch()
    {
        _frame?.Navigate(typeof(AdvancedSearchPage));
    }

    public void GoBack()
    {
        if (_frame?.CanGoBack == true)
        {
            _frame.GoBack();
        }
    }
}