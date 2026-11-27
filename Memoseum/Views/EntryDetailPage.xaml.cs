using Memoseum.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace Memoseum.Views;

public sealed partial class EntryDetailPage : Page
{
    public EntryDetailViewModel ViewModel { get; }

    public EntryDetailPage()
    {
        ViewModel = App.Services.GetRequiredService<EntryDetailViewModel>();
        this.InitializeComponent();
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        if (e.Parameter is Guid entryId)
        {
            await ViewModel.LoadCommand.ExecuteAsync(entryId);
        }
    }
}