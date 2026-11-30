using Memoseum.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Memoseum.Views;

public sealed partial class AdvancedSearchPage : Page
{
    public AdvancedSearchViewModel ViewModel { get; }

    public AdvancedSearchPage()
    {
        ViewModel = App.Services.GetRequiredService<AdvancedSearchViewModel>();
        this.InitializeComponent();
    }

    private async void Page_Loaded(object sender, RoutedEventArgs e)
    {
        await ViewModel.LoadCommand.ExecuteAsync(null);
    }
}